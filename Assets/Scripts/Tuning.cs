namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 2.2f;   // units per second
        public const float Gravity = 18f;      // units per second, per second
        public const float CharacterGravityScale = 3f;
        public const float JumpSpeed = 5.88f;  // units per second, upwards
        public const float PlayerWidth = 0.7f;
        public const float PlayerHeight = 0.9f;
        public const float GroundCheckRadius = 0.12f;
        public const float GroundCheckOffset = 0.03f;
        public const float CameraSize = 5f;
        public const float CameraFollowSpeed = 5f;
        public const float CameraLookAhead = 1.2f;
        public const float LanternRadius = 0.22f;
        public const float GoalSize = 0.8f;
        public const float WorldFloorY = -3f;
        public const float PlayerStartX = 0f;
        public const float PlayerStartY = 0f;
        public const float GroundPositionX = 0f;
        public const float FloorWidth = 18f;
        public const float FloorHeight = 0.5f;
        public const float PlatformWidth = 1.6f;
        public const float PlatformHeight = 0.2f;
        public const float Platform1PositionX = -3.8f;
        public const float Platform1PositionY = -2.25f;
        public const float Platform2PositionX = -1.7f;
        public const float Platform2PositionY = -1.65f;
        public const float Platform3PositionX = 0.4f;
        public const float Platform3PositionY = -1.05f;
        public const float GoalFlagPositionX = 3.5f;
        public const float GoalFlagPositionY = 0f;
        public const float GoalFlagWidth = 0.7f;
        public const float GoalFlagHeight = 1.2f;
        public const float GuardPositionX = -2f;
        public const float GuardPositionY = 0f;
        public const float GuardWidth = 0.8f;
        public const float GuardHeight = 0.8f;
        public const float GuardMinX = -3f;
        public const float GuardMaxX = 1.5f;
        public const float GuardSpeed = 3f;
        public const float LoseDistance = 1.15f;
        public const float LoseFallHeight = -5f;
        public const float ScreenCenterFraction = 0.5f;
        public const float GameMessageWidth = 480f;
        public const float GameMessageHeight = 120f;
        public const int GameMessageFontSize = 32;
    }
}
