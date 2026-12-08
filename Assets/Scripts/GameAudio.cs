using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Small procedural sound bank. Keeps the Unity version self-contained
    /// without importing external audio assets.
    /// </summary>
    public sealed class GameAudio : MonoBehaviour
    {
        private AudioSource _source;
        private AudioClip _shot;
        private AudioClip _hit;
        private AudioClip _miss;
        private AudioClip _go;
        private AudioClip _finish;

        public bool Muted { get; private set; }

        public void Initialize()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = false;
            _source.spatialBlend = 0f;
            _source.volume = 0.38f;

            _shot = Synth("Shot", 1500f, 520f, 0.055f, 0.55f, 0.5f);
            _hit = Synth("Hit", 820f, 1450f, 0.085f, 0.55f, 0.05f);
            _miss = Synth("Miss", 240f, 110f, 0.10f, 0.45f, 0.22f);
            _go = Synth("Go", 480f, 900f, 0.16f, 0.4f, 0.02f);
            _finish = Synth("Finish", 760f, 260f, 0.30f, 0.45f, 0.04f);
        }

        public void ToggleMute()
        {
            Muted = !Muted;
            if (_source != null)
            {
                _source.mute = Muted;
            }
        }

        public void PlayShot()
        {
            if (!Muted && _source != null) _source.PlayOneShot(_shot, 0.55f);
        }

        public void PlayHit()
        {
            if (!Muted && _source != null) _source.PlayOneShot(_hit, 0.7f);
        }

        public void PlayMiss()
        {
            if (!Muted && _source != null) _source.PlayOneShot(_miss, 0.5f);
        }

        public void PlayGo()
        {
            if (!Muted && _source != null) _source.PlayOneShot(_go, 0.6f);
        }

        public void PlayFinish()
        {
            if (!Muted && _source != null) _source.PlayOneShot(_finish, 0.7f);
        }

        private static AudioClip Synth(
            string name,
            float startFrequency,
            float endFrequency,
            float duration,
            float amplitude,
            float noiseAmount)
        {
            const int sampleRate = 44100;
            var sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            var samples = new float[sampleCount];
            var random = new System.Random(name.GetHashCode());
            var phase = 0f;

            for (var i = 0; i < sampleCount; i++)
            {
                var t = (float)i / sampleCount;
                var envelope = Mathf.Pow(1f - t, 2.2f);
                var frequency = Mathf.Lerp(startFrequency, endFrequency, t);
                phase += 2f * Mathf.PI * frequency / sampleRate;
                var value = Mathf.Sin(phase) * amplitude * envelope;
                if (noiseAmount > 0f)
                {
                    value += ((float)random.NextDouble() * 2f - 1f) * noiseAmount * envelope * 0.55f;
                }

                samples[i] = Mathf.Clamp(value, -1f, 1f);
            }

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
