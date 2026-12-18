using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        [Test]
        public void HorizontalInputSetsMovementWithoutChangingVerticalVelocity()
        {
            Vector2 result = Player.CalculateVelocity(
                new Vector2(0f, -2f),
                1f,
                false,
                false);

            Assert.That(result.x, Is.EqualTo(Tuning.MoveSpeed));
            Assert.That(result.y, Is.EqualTo(-2f));
        }

        [Test]
        public void HorizontalInputCanReverseDirection()
        {
            Vector2 result = Player.CalculateVelocity(
                new Vector2(Tuning.MoveSpeed, 0f),
                -1f,
                false,
                false);

            Assert.That(result.x, Is.EqualTo(-Tuning.MoveSpeed));
        }

        [Test]
        public void JumpChangesVerticalVelocityOnlyWhenGrounded()
        {
            Vector2 falling = Player.CalculateVelocity(
                new Vector2(0f, -1f),
                0f,
                true,
                false);
            Vector2 jumping = Player.CalculateVelocity(
                Vector2.zero,
                0f,
                true,
                true);

            Assert.That(falling.y, Is.EqualTo(-1f));
            Assert.That(jumping.y, Is.EqualTo(Tuning.JumpSpeed));
        }

        [Test]
        public void RestartPositionUsesTuningStartCoordinates()
        {
            Assert.That(
                Player.StartPosition,
                Is.EqualTo(new Vector2(Tuning.PlayerStartX, Tuning.PlayerStartY)));
        }

        [Test]
        public void GuardContactIsDetectedIndependentlyOfPhysics()
        {
            Assert.That(GameState.IsGuardContact(Vector2.zero, Vector2.zero), Is.True);
            Assert.That(
                GameState.IsGuardContact(Vector2.zero, new Vector2(Tuning.LoseDistance, 0f)),
                Is.True);
            Assert.That(
                GameState.IsGuardContact(
                    Vector2.zero,
                    new Vector2(Tuning.LoseDistance + Tuning.PlayerWidth, 0f)),
                Is.False);
        }

        [Test]
        public void FallingBelowLoseHeightIsALoss()
        {
            Assert.That(GameState.IsFallLoss(Tuning.LoseFallHeight), Is.False);
            Assert.That(GameState.IsFallLoss(Tuning.LoseFallHeight - 0.1f), Is.True);
        }

        [Test]
        public void SpriteVisibleBoundsExcludeTransparentPadding()
        {
            const int textureSize = 64;
            Texture2D texture = new Texture2D(
                textureSize,
                textureSize,
                TextureFormat.RGBA32,
                false);
            Color32[] pixels = new Color32[textureSize * textureSize];
            for (int y = 16; y < 48; y++)
            {
                for (int x = 20; x < 44; x++)
                {
                    pixels[y * textureSize + x] = new Color32(255, 255, 255, 255);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, textureSize, textureSize),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.Tight);

            try
            {
                Bounds visibleBounds = SpriteGeometry.GetVisibleBounds(sprite);
                Assert.That(visibleBounds.size.x, Is.LessThan(sprite.bounds.size.x));
                Assert.That(visibleBounds.size.y, Is.LessThan(sprite.bounds.size.y));
            }
            finally
            {
                Object.DestroyImmediate(sprite);
                Object.DestroyImmediate(texture);
            }
        }
    }
}
