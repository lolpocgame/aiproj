using UnityEngine;

namespace LanternHollow
{
    public class Guard : MonoBehaviour
    {
        public struct PatrolStep
        {
            public readonly float HorizontalVelocity;
            public readonly int Direction;

            public PatrolStep(float horizontalVelocity, int direction)
            {
                HorizontalVelocity = horizontalVelocity;
                Direction = direction;
            }
        }

        private static Sprite _fallbackSprite;
        private int _direction = 1;

        [SerializeField] private Sprite _sprite;

        private Rigidbody2D _body;
        private BoxCollider2D _collider;

        private void Awake()
        {
            float startX = Mathf.Clamp(
                Tuning.GuardPositionX,
                Tuning.GuardMinX,
                Tuning.GuardMaxX);
            float startY = Tuning.WorldFloorY +
                           (Tuning.FloorHeight + Tuning.GuardHeight) * 0.5f;

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = _sprite != null ? _sprite : GetFallbackSprite();
            spriteRenderer.color = _sprite != null ? Color.white : Color.red;

            if (_sprite != null)
            {
                Vector2 visibleSize = SpriteGeometry.GetVisibleBounds(_sprite).size;
                transform.localScale = new Vector3(
                    Tuning.GuardWidth / visibleSize.x,
                    Tuning.GuardHeight / visibleSize.y,
                    1f);
                _collider = GetComponent<BoxCollider2D>();
                if (_collider == null)
                {
                    _collider = gameObject.AddComponent<BoxCollider2D>();
                }
                _collider.size = visibleSize;
            }
            else
            {
                transform.localScale = new Vector3(
                    Tuning.GuardWidth,
                    Tuning.GuardHeight,
                    1f);
                _collider = GetComponent<BoxCollider2D>();
                if (_collider == null)
                {
                    _collider = gameObject.AddComponent<BoxCollider2D>();
                }
                _collider.size = Vector2.one;
            }

            _collider.offset = Vector2.zero;
            _collider.isTrigger = false;
            _collider.sharedMaterial = PhysicsMaterials.Frictionless;

            _body = GetComponent<Rigidbody2D>();
            if (_body == null)
            {
                _body = gameObject.AddComponent<Rigidbody2D>();
            }
            Physics2D.gravity = new Vector2(
                0f,
                -Tuning.Gravity / Tuning.CharacterGravityScale);
            _body.bodyType = RigidbodyType2D.Dynamic;
            _body.gravityScale = Tuning.CharacterGravityScale;
            _body.constraints = RigidbodyConstraints2D.FreezeRotation;
            _body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _body.position = new Vector2(startX, startY);
            Physics2D.SyncTransforms();
            IgnorePlayerCollision();
        }

        private void Start()
        {
            IgnorePlayerCollision();

            Platform[] platforms = FindObjectsByType<Platform>(FindObjectsSortMode.None);
            for (int i = 0; i < platforms.Length; i++)
            {
                if (!ShouldIgnorePlatformCollision(platforms[i].Layout))
                {
                    continue;
                }

                Collider2D platformCollider = platforms[i].GetComponent<Collider2D>();
                if (platformCollider != null)
                {
                    Physics2D.IgnoreCollision(_collider, platformCollider, true);
                }
            }
        }

        private void IgnorePlayerCollision()
        {
            Player player = FindFirstObjectByType<Player>();
            if (player == null)
            {
                return;
            }

            Collider2D playerCollider = player.GetComponent<Collider2D>();
            if (playerCollider != null)
            {
                Physics2D.IgnoreCollision(_collider, playerCollider, true);
            }
        }

        private void FixedUpdate()
        {
            Step(Time.fixedDeltaTime);
        }

        public void Step(float deltaTime)
        {
            PatrolStep step = CalculatePatrolStep(
                _body.position.x,
                _direction,
                deltaTime);
            _direction = step.Direction;
            Vector2 velocity = _body.linearVelocity;
            velocity.x = step.HorizontalVelocity;
            _body.linearVelocity = velocity;
        }

        public static PatrolStep CalculatePatrolStep(
            float currentX,
            int direction,
            float deltaTime)
        {
            return CalculatePatrolStep(
                currentX,
                direction,
                deltaTime,
                Tuning.GuardSpeed);
        }

        public static PatrolStep CalculatePatrolStep(
            float currentX,
            int direction,
            float deltaTime,
            float speed)
        {
            if (deltaTime <= 0f ||
                speed <= 0f ||
                Tuning.GuardMinX >= Tuning.GuardMaxX)
            {
                return new PatrolStep(0f, direction);
            }

            float distanceToBound = direction > 0
                ? Tuning.GuardMaxX - currentX
                : currentX - Tuning.GuardMinX;
            float moveDistance = speed * deltaTime;
            float horizontalVelocity = direction * speed;
            int nextDirection = direction;

            if (moveDistance >= distanceToBound)
            {
                float bound = direction > 0 ? Tuning.GuardMaxX : Tuning.GuardMinX;
                horizontalVelocity = (bound - currentX) / deltaTime;
                nextDirection = -direction;
            }

            return new PatrolStep(horizontalVelocity, nextDirection);
        }

        public static bool ShouldIgnorePlatformCollision(PlatformLayout layout)
        {
            return layout != PlatformLayout.Ground;
        }

        private static Sprite GetFallbackSprite()
        {
            if (_fallbackSprite == null)
            {
                Texture2D texture = Texture2D.whiteTexture;
                _fallbackSprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    texture.width);
            }

            return _fallbackSprite;
        }

    }
}
