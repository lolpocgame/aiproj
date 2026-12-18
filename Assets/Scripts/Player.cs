using UnityEngine;
using UnityEngine.InputSystem;

namespace LanternHollow
{
    public class Player : MonoBehaviour
    {
        private static Sprite _placeholderSprite;

        [SerializeField] private Sprite _playerSprite;

        private Rigidbody2D _body;
        private BoxCollider2D _collider;

        private void Awake()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            spriteRenderer.sprite = _playerSprite != null
                ? _playerSprite
                : GetPlaceholderSprite();
            spriteRenderer.color = _playerSprite != null ? Color.white : Color.cyan;

            if (_playerSprite != null)
            {
                Vector2 visibleSize = SpriteGeometry.GetVisibleBounds(_playerSprite).size;
                transform.localScale = new Vector3(
                    Tuning.PlayerWidth / visibleSize.x,
                    Tuning.PlayerHeight / visibleSize.y,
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
                    Tuning.PlayerWidth,
                    Tuning.PlayerHeight,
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
            _body.position = new Vector2(Tuning.PlayerStartX, Tuning.PlayerStartY);
            Physics2D.SyncTransforms();

            Guard guard = FindFirstObjectByType<Guard>();
            if (guard != null)
            {
                Collider2D guardCollider = guard.GetComponent<Collider2D>();
                if (guardCollider != null)
                {
                    Physics2D.IgnoreCollision(_collider, guardCollider, true);
                }
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                Move(0f);
                return;
            }

            float horizontal = (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed ? -1f : 0f) +
                               (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed ? 1f : 0f);
            bool jumpPressed = keyboard.spaceKey.wasPressedThisFrame ||
                               keyboard.upArrowKey.wasPressedThisFrame ||
                               keyboard.wKey.wasPressedThisFrame;
            Move(horizontal, jumpPressed ? 1f : 0f);
        }

        public void Move(float horizontal, float vertical = 0f)
        {
            bool jumpRequested = vertical > 0f;
            _body.linearVelocity = CalculateVelocity(
                _body.linearVelocity,
                horizontal,
                jumpRequested,
                jumpRequested && IsGrounded());
        }

        public static Vector2 CalculateVelocity(
            Vector2 currentVelocity,
            float horizontal,
            bool jumpRequested,
            bool grounded)
        {
            currentVelocity.x = Mathf.Clamp(horizontal, -1f, 1f) * Tuning.MoveSpeed;
            if (jumpRequested && grounded)
            {
                currentVelocity.y = Tuning.JumpSpeed;
            }

            return currentVelocity;
        }

        public static Vector2 StartPosition
        {
            get { return new Vector2(Tuning.PlayerStartX, Tuning.PlayerStartY); }
        }

        public void ResetToStart()
        {
            _body.simulated = true;
            _body.position = StartPosition;
            _body.linearVelocity = Vector2.zero;
        }

        public void SetPhysicsActive(bool active)
        {
            if (!active)
            {
                _body.linearVelocity = Vector2.zero;
            }

            _body.simulated = active;
        }

        private bool IsGrounded()
        {
            Vector2 checkPosition = _body.position + Vector2.down *
                (Tuning.PlayerHeight * 0.5f + Tuning.GroundCheckOffset);
            Collider2D[] hits = Physics2D.OverlapCircleAll(
                checkPosition,
                Tuning.GroundCheckRadius);

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != _collider && !hits[i].isTrigger)
                {
                    return true;
                }
            }

            return false;
        }

        private static Sprite GetPlaceholderSprite()
        {
            if (_placeholderSprite == null)
            {
                Texture2D texture = Texture2D.whiteTexture;
                _placeholderSprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    texture.width);
            }

            return _placeholderSprite;
        }
    }
}
