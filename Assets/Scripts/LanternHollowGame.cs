using UnityEngine;

namespace LanternHollow
{
    public class LanternHollowGame : MonoBehaviour
    {
        private static Sprite _squareSprite;
        private static Sprite _circleSprite;
        private readonly System.Collections.Generic.List<GameObject> _lanterns =
            new System.Collections.Generic.List<GameObject>();
        private Rigidbody2D _playerBody;
        private Transform _player;
        private Transform _cameraTransform;
        private TextMesh _statusText;
        private bool _won;
        private int _lanternCount;

        private void Awake()
        {
            EnsureSprites();
            Physics2D.gravity = new Vector2(0f, -Tuning.Gravity);
            CreateCamera();
            CreatePlayer();
            CreateWorld();
            CreateLanterns();
            CreateGoal();
            CreateStatusText();
        }

        private void Update()
        {
            if (_won)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(0);
                }
                return;
            }

            float horizontal = Input.GetAxisRaw("Horizontal");
            Vector2 velocity = _playerBody.linearVelocity;
            velocity.x = horizontal * Tuning.MoveSpeed;
            _playerBody.linearVelocity = velocity;

            if (Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.W) ||
                Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (IsGrounded())
                {
                    velocity.y = Tuning.JumpSpeed;
                    _playerBody.linearVelocity = velocity;
                }
            }

            UpdateStatus();
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null || _player == null)
            {
                return;
            }

            Vector3 target = new Vector3(
                _player.position.x + Mathf.Clamp(_playerBody.linearVelocity.x * 0.25f,
                    -Tuning.CameraLookAhead,
                    Tuning.CameraLookAhead),
                0f,
                -10f);
            _cameraTransform.position = Vector3.Lerp(
                _cameraTransform.position,
                target,
                1f - Mathf.Exp(-Tuning.CameraFollowSpeed * Time.unscaledDeltaTime));

            if (_statusText != null && !_won)
            {
                _statusText.transform.position =
                    new Vector3(_cameraTransform.position.x - 7.7f, 3.8f, 0f);
            }
        }

        private void EnsureSprites()
        {
            if (_squareSprite != null)
            {
                return;
            }

            Texture2D squareTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            squareTexture.SetPixel(0, 0, Color.white);
            squareTexture.Apply();
            _squareSprite = Sprite.Create(
                squareTexture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                1f);

            Texture2D circleTexture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(15.5f, 15.5f);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    circleTexture.SetPixel(x, y,
                        distance <= 15f ? Color.white : new Color(1f, 1f, 1f, 0f));
                }
            }
            circleTexture.Apply();
            _circleSprite = Sprite.Create(
                circleTexture,
                new Rect(0f, 0f, 32f, 32f),
                new Vector2(0.5f, 0.5f),
                32f);
        }

        private void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = Tuning.CameraSize;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.07f, 0.13f);
            _cameraTransform = cameraObject.transform;
            cameraObject.AddComponent<AudioListener>();
        }

        private void CreatePlayer()
        {
            GameObject playerObject = new GameObject("Player");
            playerObject.transform.position = new Vector3(-7f, Tuning.WorldFloorY + 1f, 0f);

            SpriteRenderer renderer = playerObject.AddComponent<SpriteRenderer>();
            renderer.sprite = _squareSprite;
            renderer.color = new Color(0.2f, 0.85f, 1f);
            renderer.sortingOrder = 10;
            playerObject.transform.localScale =
                new Vector3(Tuning.PlayerWidth, Tuning.PlayerHeight, 1f);

            BoxCollider2D collider = playerObject.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;

            _playerBody = playerObject.AddComponent<Rigidbody2D>();
            _playerBody.gravityScale = 1f;
            _playerBody.freezeRotation = true;
            _playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            _player = playerObject.transform;
        }

        private void CreateWorld()
        {
            CreatePlatform(new Vector2(0f, Tuning.WorldFloorY),
                new Vector2(18f, 1f),
                new Color(0.18f, 0.15f, 0.24f));
            CreatePlatform(new Vector2(-3.5f, -1.2f),
                new Vector2(3f, 0.35f),
                new Color(0.25f, 0.21f, 0.32f));
            CreatePlatform(new Vector2(1f, 0.1f),
                new Vector2(2.8f, 0.35f),
                new Color(0.25f, 0.21f, 0.32f));
            CreatePlatform(new Vector2(4.8f, 1.25f),
                new Vector2(3f, 0.35f),
                new Color(0.25f, 0.21f, 0.32f));
        }

        private void CreatePlatform(Vector2 position, Vector2 size, Color color)
        {
            GameObject platform = new GameObject("Platform");
            platform.transform.position = position;
            platform.transform.localScale = new Vector3(size.x, size.y, 1f);

            SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
            renderer.sprite = _squareSprite;
            renderer.color = color;
            renderer.sortingOrder = 1;

            BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
        }

        private void CreateLanterns()
        {
            Vector2[] positions =
            {
                new Vector2(-3.5f, -0.55f),
                new Vector2(1f, 0.75f),
                new Vector2(4.8f, 1.9f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject lantern = new GameObject("Lantern " + (i + 1));
                lantern.transform.position = positions[i];
                lantern.transform.localScale =
                    Vector3.one * Tuning.LanternRadius * 2f;

                SpriteRenderer renderer = lantern.AddComponent<SpriteRenderer>();
                renderer.sprite = _circleSprite;
                renderer.color = new Color(1f, 0.78f, 0.25f);
                renderer.sortingOrder = 5;

                CircleCollider2D collider = lantern.AddComponent<CircleCollider2D>();
                collider.radius = 0.5f;
                collider.isTrigger = true;

                lantern.AddComponent<LanternPickup>().Initialize(this);
                _lanterns.Add(lantern);
            }

            _lanternCount = _lanterns.Count;
            UpdateStatus();
        }

        private void CreateGoal()
        {
            GameObject goal = new GameObject("Goal");
            goal.transform.position = new Vector3(7.2f, Tuning.WorldFloorY + Tuning.GoalSize * 0.5f, 0f);
            goal.transform.localScale =
                new Vector3(Tuning.GoalSize, Tuning.GoalSize, 1f);

            SpriteRenderer renderer = goal.AddComponent<SpriteRenderer>();
            renderer.sprite = _squareSprite;
            renderer.color = new Color(0.35f, 0.9f, 0.55f, 0.8f);
            renderer.sortingOrder = 4;

            BoxCollider2D collider = goal.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            collider.isTrigger = true;
            goal.AddComponent<GoalTrigger>().Initialize(this);
        }

        private void CreateStatusText()
        {
            GameObject textObject = new GameObject("Status");
            textObject.transform.position =
                new Vector3(_cameraTransform.position.x - 7.7f, 3.8f, 0f);

            _statusText = textObject.AddComponent<TextMesh>();
            _statusText.fontSize = 42;
            _statusText.characterSize = 0.06f;
            _statusText.anchor = TextAnchor.UpperLeft;
            _statusText.color = Color.white;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (_statusText != null)
            {
                _statusText.text = "Lanterns: " + (_lanternCount - _lanterns.Count) +
                                   "/" + _lanternCount;
            }
        }

        private bool IsGrounded()
        {
            Vector2 checkPosition =
                new Vector2(_player.position.x,
                    _player.position.y - Tuning.PlayerHeight * 0.5f - 0.03f);
            Collider2D hit = Physics2D.OverlapCircle(
                checkPosition,
                Tuning.GroundCheckRadius);
            return hit != null && hit.gameObject != _player.gameObject;
        }

        public void CollectLantern(GameObject lantern)
        {
            if (_lanterns.Remove(lantern))
            {
                Destroy(lantern);
                UpdateStatus();
            }
        }

        public void ReachGoal()
        {
            if (_lanterns.Count == 0)
            {
                _won = true;
                _playerBody.linearVelocity = Vector2.zero;
                _statusText.text = "You found every lantern!\nPress R to play again";
                _statusText.anchor = TextAnchor.MiddleCenter;
                _statusText.transform.localPosition =
                    new Vector3(0f, 0f, 2f);
                return;
            }

            _statusText.text = "Need " + _lanterns.Count + " more lantern(s)";
        }
    }

    public class LanternPickup : MonoBehaviour
    {
        private LanternHollowGame _game;

        public void Initialize(LanternHollowGame game)
        {
            _game = game;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Rigidbody2D>() != null)
            {
                _game.CollectLantern(gameObject);
            }
        }
    }

    public class GoalTrigger : MonoBehaviour
    {
        private LanternHollowGame _game;

        public void Initialize(LanternHollowGame game)
        {
            _game = game;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Rigidbody2D>() != null)
            {
                _game.ReachGoal();
            }
        }
    }
}
