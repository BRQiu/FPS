import json, math, statistics, collections, csv, os
from pathlib import Path
import numpy as np
from openpyxl import load_workbook
from scipy.stats import chi2_contingency

DATA = Path(os.environ.get("AIM_DATA", "data"))
OUT = Path(os.environ.get("AIM_OUT", "analysis_output"))
Q = {"Q0_right_up":"右上","Q1_left_up":"左上","Q2_left_down":"左下","Q3_right_down":"右下"}

def sheet(ws):
    rows=list(ws.iter_rows(values_only=True))
    if not rows:return []
    h=rows[0]
    return [dict(zip(h,r)) for r in rows[1:]]
def mean(v):return sum(v)/len(v) if v else 0.0
def med(v):return statistics.median(v) if v else 0.0
def sd(v):return statistics.pstdev(v) if len(v)>1 else 0.0
def wilson(k,n):
    if not n:return (0,0)
    p=k/n; z=1.96; den=1+z*z/n; c=(p+z*z/(2*n))/den
    h=z*math.sqrt((p*(1-p)+z*z/(4*n))/n)/den
    return max(0,c-h),min(1,c+h)

def smooth(v, k=5):
    if len(v)<k:return list(v)
    out=[]
    for i in range(len(v)):
        lo=max(0,i-k//2); hi=min(len(v),i+k//2+1)
        out.append(sum(v[lo:hi])/(hi-lo))
    return out

def ldlj(t, v):
    # Dimensionless jerk on normalized time/velocity, then log.
    if len(v)<8:return None
    t=np.asarray(t,dtype=float); v=np.asarray(v,dtype=float)
    keep=np.concatenate(([True],np.diff(t)>1e-6))
    t=t[keep]; v=v[keep]
    if len(t)<8:return None
    dt=np.diff(t)
    if np.any(dt<=0):return None
    T=t[-1]-t[0]; peak=max(1e-6,float(np.max(np.abs(v))))
    tau=(t-t[0])/max(T,1e-6)
    u=v/peak
    a=np.gradient(u,tau)
    j=np.gradient(a,tau)
    integral=np.trapezoid(j*j,tau)
    dlj=max(integral,1e-12)
    return -math.log(dlj)

def sparc(t, v):
    if len(v)<8:return None
    t=np.asarray(t,float); v=np.asarray(v,float)
    keep=np.concatenate(([True],np.diff(t)>1e-6))
    t=t[keep]; v=v[keep]
    if len(t)<8:return None
    dt=float(np.mean(np.diff(t)))
    if dt<=0:return None
    x=v-np.mean(v)
    mag=np.abs(np.fft.rfft(x))
    peak=float(np.max(mag))
    if peak<=0:return None
    mag=mag/peak
    freq=np.fft.rfftfreq(len(x),dt)
    keep=freq<=20.0
    mag=mag[keep]
    if len(mag)<2:return None
    # normalized frequency in [0,1]; arc length of the magnitude curve
    omega=freq[keep]/20.0
    arc=float(np.sum(np.sqrt(np.diff(omega)**2 + np.diff(mag)**2)))
    return -arc

rows=[]
for f in sorted(DATA.glob("*.xlsx")):
    wb=load_workbook(f,read_only=True,data_only=True)
    meta=sheet(wb["Session"])[0]; shots=sheet(wb["Shots"]); samples=sheet(wb["Samples"]); corridors=sheet(wb["Corridors"]); wb.close()
    radius=float(meta.get("targetRadius") or .053)
    corr={int(c["toShotIndex"]):c for c in corridors}
    prev_click=0.0; prev_target=None
    for s in shots:
        i=int(s["index"]); t3=float(s["time"]); q=Q.get(s.get("movementQuadrant") or "","未分类")
        # t5: first movement sample after previous click
        t5=None
        if prev_click>0:
            for sm in samples:
                st=float(sm.get("time") or 0)
                if st<=prev_click+0.005:continue
                if abs(float(sm.get("mouseDX") or 0))+abs(float(sm.get("mouseDY") or 0))>0.01:
                    t5=st;break
        reaction=(t5-prev_click)*1000 if t5 is not None else None
        c=corr.get(i); phase={}
        ld=None; sp=None; peaks=None; curv=None; over=None; enter=None; dwell=None; primary=None; correction=None
        if c:
            lo=max(0,int(c.get("sampleStart") or 0)); hi=min(len(samples)-1,int(c.get("sampleEnd") or 0))
            ss=samples[lo:hi+1]
            t=[float(x.get("time") or 0) for x in ss]
            v=[float(x.get("speedDegPerSec") or 0) for x in ss]
            pos=[(float(x.get("aimX") or 0),float(x.get("aimY") or 0)) for x in ss]
            if len(v)>=4:
                ld=ldlj(t,v); sp=sparc(t,v)
                vv=np.asarray(smooth(v,5),float)
                last_peak=-999
                threshold=max(0.15*np.max(vv), np.mean(vv)+0.5*np.std(vv))
                peaks=0
                for j in range(1,len(vv)-1):
                    if vv[j]>vv[j-1] and vv[j]>=vv[j+1] and vv[j]>=threshold:
                        if peaks==0 or j-last_peak>=3:
                            peaks+=1; last_peak=j
            in_zone=[bool(sm.get("inHitZone")) for sm in ss]
            end_idx=len(in_zone)-1
            while end_idx>=0 and not in_zone[end_idx]: end_idx-=1
            if end_idx>=0:
                start_idx=end_idx
                while start_idx>0 and in_zone[start_idx-1]: start_idx-=1
                enter=float(ss[start_idx].get("time") or 0)
            if enter is not None:dwell=(t3-enter)*1000
            # primary end: after peak, below 10%
            if v:
                p=max(v); pi=v.index(p); end=None
                for j in range(pi+1,len(v)):
                    if v[j]<0.1*p:end=t[j];break
                if end is not None:
                    onset=None
                    for j in range(len(v)):
                        if v[j]>0.5:onset=t[j];break
                    if onset is not None:
                        primary=(end-onset)*1000
                        if enter is not None:correction=max(0.0,(enter-end)*1000)
            # curvature
            if len(pos)>2:
                turns=[];
                for j in range(1,len(pos)-1):
                    ax,ay=pos[j-1];bx,by=pos[j];cx,cy=pos[j+1]
                    u=(bx-ax,by-ay);w=(cx-bx,cy-by)
                    lu=math.hypot(*u);lw=math.hypot(*w)
                    if lu>1e-6 and lw>1e-6:
                        dot=max(-1,min(1,(u[0]*w[0]+u[1]*w[1])/(lu*lw)))
                        turns.append(math.acos(dot))
                if turns:curv=mean(turns)
            target=(float(s.get("targetX") or 0),float(s.get("targetY") or 0))
            if prev_target and math.dist(prev_target,target)>1e-6 and pos:
                ax,ay=prev_target;bx,by=target;ux,uy=bx-ax,by-ay;L=math.hypot(ux,uy)
                proj=[((x-ax)*ux+(y-ay)*uy)/L for x,y in pos]
                over=max(0,max(proj)-L)/radius
        rows.append({"file":f.name,"session":meta.get("sessionId"),"dpi":meta.get("dpi"),
                     "index":i,"quadrant":q,"hit":bool(s.get("hit")),"error":float(s.get("offsetNormalized") or 0),
                     "reaction":reaction,"primary":primary,"correction":correction,"dwell":dwell,
                     "ldlj":ld,"sparc":sp,"peaks":peaks,"curvature":curv,"overshoot":over})
        prev_click=t3;prev_target=(float(s.get("targetX") or 0),float(s.get("targetY") or 0))

def agg(rr):
    def vals(k):return [r[k] for r in rr if r.get(k) is not None]
    n=len(rr);h=sum(r["hit"] for r in rr);lo,hi=wilson(h,n)
    return {"n":n,"hits":h,"hit":h/n if n else 0,"ci":[lo,hi],"error":mean(vals("error")),
            "reaction":mean(vals("reaction")),"primary":mean(vals("primary")),
            "correction":mean(vals("correction")),"dwell":mean(vals("dwell")),
            "ldlj":mean(vals("ldlj")),"sparc":mean(vals("sparc")),"peaks":mean(vals("peaks")),
            "curvature":mean(vals("curvature")),"overshoot":mean(vals("overshoot"))}
quads={q:agg([r for r in rows if r["quadrant"]==q]) for q in ["右上","左上","左下","右下"]}
table=[[quads[q]["hits"],quads[q]["n"]-quads[q]["hits"]] for q in ["右上","左上","左下","右下"]]
chi,p,_,_=chi2_contingency(table,correction=False)
# session cluster bootstrap for max-min hit rate
sessions=sorted(set(r["session"] for r in rows))
obs=max(v["hit"] for v in quads.values())-min(v["hit"] for v in quads.values())
boot=[]
for _ in range(1000):
    pick=np.random.choice(sessions,len(sessions),replace=True)
    rr=[]
    for sid in pick:rr += [r for r in rows if r["session"]==sid]
    rates=[]
    for q in ["右上","左上","左下","右下"]:
        a=[r for r in rr if r["quadrant"]==q]
        rates.append(sum(x["hit"] for x in a)/len(a) if a else 0)
    boot.append(max(rates)-min(rates))
p_boot=float(np.mean(np.array(boot)>=obs))
payload={"rows":len(rows),"quadrants":quads,"chi2":chi,"p":p,"max_diff":obs,"p_cluster_bootstrap":p_boot}
(OUT/"authoritative_result.json").write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding="utf-8")
fields=["file","session","dpi","index","quadrant","hit","error","reaction","primary","correction","dwell","ldlj","sparc","peaks","curvature","overshoot"]
with (OUT/"authoritative_shots.csv").open("w",newline="",encoding="utf-8-sig") as fh:
    w=csv.DictWriter(fh,fieldnames=fields);w.writeheader();w.writerows(rows)

L=["# 权威指标对照与重算\n","## 指标来源\n",
"| 指标 | 来源 | 本报告用途 |","|---|---|---|",
"| 命中率 / 误差 / 移动时间 | ISO/TS 9241-411; Fitts; Soukoreff & MacKenzie | 性能描述；不称 throughput |",
"| reaction / primary / correction / click dwell | Warburton et al., PNAS Nexus 2023 | 阶段拆分 |",
"| LDLJ / SPARC | Balasubramanian et al., JNER 2015 | 替代 RMS jerk |",
"| overshoot / submovement | Meyer et al., Psychological Review 1988 | 过冲/修正 |",
"| direction effect | Exp Brain Res 2000, DOI 10.1007/s002210000416 | 四方向差异 |",
"\n## 数据质量\n",f"- 逐发记录：{len(rows)}",
f"- reaction 非空：{sum(1 for r in rows if r['reaction'] is not None)}",
f"- LDLJ 非空：{sum(1 for r in rows if r['ldlj'] is not None)}",
"\n## 四方向\n","| 方向 | n | 命中率 | 95%CI | 反应 | 主运动 | 修正 | 停留 | LDLJ | SPARC | 峰数 | 曲率 | 过冲 |",
"|---|---:|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|"]
for q,v in quads.items():
    L.append(f"| {q} | {v['n']} | {v['hit']*100:.1f}% | [{v['ci'][0]*100:.1f},{v['ci'][1]*100:.1f}] | {v['reaction']:.0f}ms | {v['primary']:.0f}ms | {v['correction']:.0f}ms | {v['dwell']:.0f}ms | {v['ldlj']:.2f} | {v['sparc']:.1f} | {v['peaks']:.1f} | {v['curvature']:.3f} | {v['overshoot']:.2f}R |")
L += [f"\n- 四方向卡方：chi2={chi:.2f}, p={p:.4g}",
      f"- 最大方向差：{obs*100:.1f}pp；session 聚类 bootstrap p={p_boot:.3f}",
      "\n## 说明\n","- 阶段指标为采样近似值；reaction=t5-t3，获取时间不采用。",
      "- LDLJ/SPARC 由速度曲线计算；SPARC 为 20Hz 截止的近似实现。",
      "- 四方向卡方未做多重比较；bootstrap 仅按 3 个 session 重采样，仍属探索性。",
      "- ISO throughput 不适用：当前不是受控 A/W 的 Fitts 任务。"]
(OUT/"authoritative_report.md").write_text("\n".join(L),encoding="utf-8")
print("\n".join(L))
