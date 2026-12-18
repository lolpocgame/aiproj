using UnityEngine;

namespace LanternHollow
{
    public enum PlatformLayout
    {
        Ground,
        First,
        Second,
        Third
    }

    public class Platform : MonoBehaviour
    {
        public PlatformLayout Layout;
        public bool IsSolid = true;

        [SerializeField] private Sprite _platformSprite;

        private void Awake()
        {
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Static;
                body.simulated = true;
            }

            BoxCollider2D platformCollider = GetComponent<BoxCollider2D>();
            if (platformCollider == null)
            {
                platformCollider = gameObject.AddComponent<BoxCollider2D>();
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            spriteRenderer.sprite = _platformSprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.sortingOrder = -1;

            ApplyTuningLayout();
            platformCollider.size = GetSpriteSize();
            platformCollider.offset = Vector2.zero;
            platformCollider.isTrigger = false;
            platformCollider.sharedMaterial = PhysicsMaterials.Frictionless;
            platformCollider.enabled = IsSolid;
        }

        private void OnValidate()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = _platformSprite;
            }

            ApplyTuningLayout();

            BoxCollider2D platformCollider = GetComponent<BoxCollider2D>();
            if (platformCollider != null)
            {
                platformCollider.size = GetSpriteSize();
                platformCollider.offset = Vector2.zero;
                platformCollider.enabled = IsSolid;
                platformCollider.isTrigger = false;
                platformCollider.sharedMaterial = PhysicsMaterials.Frictionless;
            }

            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Static;
                body.simulated = true;
            }
        }

        private void ApplyTuningLayout()
        {
            Vector2 position;
            Vector2 size;

            switch (Layout)
            {
                case PlatformLayout.Ground:
                    position = new Vector2(Tuning.GroundPositionX, Tuning.WorldFloorY);
                    size = new Vector2(Tuning.FloorWidth, Tuning.FloorHeight);
                    break;
                case PlatformLayout.First:
                    position = new Vector2(Tuning.Platform1PositionX, Tuning.Platform1PositionY);
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    break;
                case PlatformLayout.Second:
                    position = new Vector2(Tuning.Platform2PositionX, Tuning.Platform2PositionY);
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    break;
                case PlatformLayout.Third:
                    position = new Vector2(Tuning.Platform3PositionX, Tuning.Platform3PositionY);
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    break;
                default:
                    Debug.LogError("Unsupported platform layout: " + Layout, this);
                    return;
            }

            transform.position = new Vector3(position.x, position.y, 0f);
            if (_platformSprite != null)
            {
                Vector2 spriteSize = GetSpriteSize();
                transform.localScale = new Vector3(
                    size.x / spriteSize.x,
                    size.y / spriteSize.y,
                    1f);
            }
            else
            {
                transform.localScale = new Vector3(size.x, size.y, 1f);
            }
        }

        private Vector2 GetSpriteSize()
        {
            if (_platformSprite == null)
            {
                return Vector2.one;
            }

            return SpriteGeometry.GetVisibleBounds(_platformSprite).size;
        }
    }

    public static class SpriteGeometry
    {
        public static Bounds GetVisibleBounds(Sprite sprite)
        {
            if (sprite == null)
            {
                return new Bounds(Vector3.zero, Vector3.one);
            }

            Vector2[] vertices = sprite.vertices;
            if (vertices == null || vertices.Length == 0)
            {
                return sprite.bounds;
            }

            Vector2 minimum = vertices[0];
            Vector2 maximum = vertices[0];
            for (int i = 1; i < vertices.Length; i++)
            {
                minimum = Vector2.Min(minimum, vertices[i]);
                maximum = Vector2.Max(maximum, vertices[i]);
            }

            return new Bounds(
                (minimum + maximum) * 0.5f,
                maximum - minimum);
        }
    }

    internal static class PhysicsMaterials
    {
        private static PhysicsMaterial2D _frictionless;

        public static PhysicsMaterial2D Frictionless
        {
            get
            {
                if (_frictionless == null)
                {
                    _frictionless = new PhysicsMaterial2D("Frictionless");
                    _frictionless.friction = 0f;
                    _frictionless.bounciness = 0f;
                    _frictionless.frictionCombine = PhysicsMaterialCombine2D.Minimum;
                    _frictionless.bounceCombine = PhysicsMaterialCombine2D.Minimum;
                }

                return _frictionless;
            }
        }
    }
}
