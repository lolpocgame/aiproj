using UnityEngine;
using UnityEngine.InputSystem;

namespace LanternHollow
{
    public enum GameOutcome
    {
        Playing,
        Won,
        Lost
    }

    public class GameState : MonoBehaviour
    {
        private Player _player;
        private GoalFlag _goalFlag;
        private Guard _guard;

        [SerializeField] private Sprite _uiBanner;

        public GameOutcome Outcome { get; private set; }

        private void Awake()
        {
            _player = GetComponent<Player>();
            if (_player == null)
            {
                _player = FindFirstObjectByType<Player>();
            }

            _goalFlag = FindFirstObjectByType<GoalFlag>();
            _guard = FindFirstObjectByType<Guard>();
            Outcome = GameOutcome.Playing;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                Restart();
                return;
            }

            if (Outcome != GameOutcome.Playing || _player == null)
            {
                return;
            }

            Vector3 playerPosition = _player.transform.position;
            if (IsFallLoss(playerPosition.y))
            {
                Finish(GameOutcome.Lost);
                return;
            }

            Vector2 playerSize = new Vector2(Tuning.PlayerWidth, Tuning.PlayerHeight);
            if (_guard != null &&
                IsGuardContact(playerPosition, _guard.transform.position))
            {
                Finish(GameOutcome.Lost);
                return;
            }

            if (_goalFlag != null &&
                Overlaps(playerPosition, playerSize, _goalFlag.transform.position,
                    new Vector2(Tuning.GoalFlagWidth, Tuning.GoalFlagHeight)))
            {
                Finish(GameOutcome.Won);
            }
        }

        public void Restart()
        {
            if (_player == null)
            {
                _player = GetComponent<Player>();
                if (_player == null)
                {
                    _player = FindFirstObjectByType<Player>();
                }
            }

            if (_player != null)
            {
                _player.ResetToStart();
                _player.enabled = true;
            }

            Outcome = GameOutcome.Playing;
        }

        public static bool IsFallLoss(float playerY)
        {
            return playerY < Tuning.LoseFallHeight;
        }

        public static bool IsGuardContact(Vector2 playerPosition, Vector2 guardPosition)
        {
            return Vector2.Distance(playerPosition, guardPosition) <= Tuning.LoseDistance ||
                   Overlaps(
                       playerPosition,
                       new Vector2(Tuning.PlayerWidth, Tuning.PlayerHeight),
                       guardPosition,
                       new Vector2(Tuning.GuardWidth, Tuning.GuardHeight));
        }

        private void Finish(GameOutcome outcome)
        {
            Outcome = outcome;
            _player.enabled = false;
            _player.SetPhysicsActive(false);
        }

        private static bool Overlaps(
            Vector2 firstPosition,
            Vector2 firstSize,
            Vector2 secondPosition,
            Vector2 secondSize)
        {
            return Mathf.Abs(firstPosition.x - secondPosition.x) <=
                       (firstSize.x + secondSize.x) * Tuning.ScreenCenterFraction &&
                   Mathf.Abs(firstPosition.y - secondPosition.y) <=
                       (firstSize.y + secondSize.y) * Tuning.ScreenCenterFraction;
        }

        private void OnGUI()
        {
            if (Outcome == GameOutcome.Playing)
            {
                return;
            }

            string message = Outcome == GameOutcome.Won
                ? "You win! Press R to restart."
                : "You lose! Press R to restart.";
            GUIStyle style = new GUIStyle(
                _uiBanner != null ? GUI.skin.label : GUI.skin.box);
            style.fontSize = Tuning.GameMessageFontSize;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;

            float left = Screen.width * Tuning.ScreenCenterFraction -
                         Tuning.GameMessageWidth * Tuning.ScreenCenterFraction;
            float top = Screen.height * Tuning.ScreenCenterFraction -
                        Tuning.GameMessageHeight * Tuning.ScreenCenterFraction;
            Rect bannerRect = new Rect(
                left,
                top,
                Tuning.GameMessageWidth,
                Tuning.GameMessageHeight);

            if (_uiBanner != null)
            {
                GUI.DrawTexture(bannerRect, _uiBanner.texture, ScaleMode.StretchToFill, true);
                GUI.Label(bannerRect, message, style);
            }
            else
            {
                GUI.Box(bannerRect, message, style);
            }
        }
    }
}
