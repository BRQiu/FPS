using UnityEngine;

namespace SixTargets
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class TargetOrb : MonoBehaviour
    {
        public int Id { get; private set; }
        public float Radius { get; private set; }
        public float Born { get; private set; }
        public float FirstMoveAt { get; private set; }
        public bool HasFirstMove { get; private set; }

        public void MarkFirstMove(float time)
        {
            if (HasFirstMove) return;
            FirstMoveAt = time;
            HasFirstMove = true;
        }

        public Vector2 PlanePosition
        {
            get
            {
                var p = transform.position;
                return new Vector2(p.x, p.y);
            }
        }

        public void MarkBorn(float time)
        {
            Born = time;
            HasFirstMove = false;
            FirstMoveAt = 0f;
        }



        public void Initialize(Vector2 position, float radius, float born, int id)
        {
            Radius = radius;
            Born = born;
            Id = id;

            transform.position = new Vector3(position.x, position.y, SixTargetsGame.TargetZ);
            // Unity's default sprite faces -Z, which is toward the camera at z=0.
            transform.rotation = Quaternion.identity;

            var renderer = GetComponent<SpriteRenderer>();
            renderer.sprite = OrbSprite.Get();
            renderer.color = Color.white;
            renderer.sortingOrder = 10;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            // The generated texture has a halo margin: the visible ball occupies
            // 100/128 of the sprite's half size.
            var spriteDiameter = radius * 2f * (OrbSprite.HalfSize / OrbSprite.BallPixels);
            transform.localScale = Vector3.one * spriteDiameter;

            gameObject.name = "TargetOrb";
        }
    }
}
