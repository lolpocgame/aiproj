using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class GuardTests
    {
        [Test]
        public void GuardPatrolMovesAndTurnsWithinBothBounds()
        {
            float deltaTime = Time.fixedDeltaTime;
            float currentX = Tuning.GuardPositionX;
            int direction = 1;
            bool movedRight = false;
            bool movedLeft = false;
            bool reachedMinimum = false;
            bool reachedMaximum = false;
            bool turnedAtMinimum = false;
            bool turnedAtMaximum = false;

            for (int frame = 0; frame < 150; frame++)
            {
                Guard.PatrolStep step = Guard.CalculatePatrolStep(
                    currentX,
                    direction,
                    deltaTime);
                float nextX = currentX + step.HorizontalVelocity * deltaTime;

                movedRight |= nextX > currentX;
                movedLeft |= nextX < currentX;
                if (step.Direction != direction)
                {
                    turnedAtMinimum |= direction < 0 &&
                        Mathf.Abs(nextX - Tuning.GuardMinX) < 0.01f;
                    turnedAtMaximum |= direction > 0 &&
                        Mathf.Abs(nextX - Tuning.GuardMaxX) < 0.01f;
                }

                currentX = nextX;
                direction = step.Direction;
                reachedMinimum |= Mathf.Abs(currentX - Tuning.GuardMinX) < 0.01f;
                reachedMaximum |= Mathf.Abs(currentX - Tuning.GuardMaxX) < 0.01f;

                Assert.That(
                    currentX,
                    Is.InRange(Tuning.GuardMinX - 0.001f, Tuning.GuardMaxX + 0.001f));
            }

            Assert.That(Tuning.GuardMinX, Is.LessThan(Tuning.GuardMaxX));
            Assert.That(Tuning.GuardSpeed, Is.GreaterThan(0f));
            Assert.That(movedRight, Is.True);
            Assert.That(movedLeft, Is.True);
            Assert.That(reachedMinimum, Is.True);
            Assert.That(reachedMaximum, Is.True);
            Assert.That(turnedAtMinimum, Is.True);
            Assert.That(turnedAtMaximum, Is.True);
        }

        [Test]
        public void GuardStopsWhenPatrolSpeedIsZero()
        {
            Guard.PatrolStep step = Guard.CalculatePatrolStep(
                Tuning.GuardPositionX,
                1,
                Time.fixedDeltaTime,
                0f);

            Assert.That(step.HorizontalVelocity, Is.Zero);
            Assert.That(step.Direction, Is.EqualTo(1));
        }

        [Test]
        public void GuardIgnoresUpperPlatformsButKeepsGroundCollision()
        {
            Assert.That(
                Guard.ShouldIgnorePlatformCollision(PlatformLayout.Ground),
                Is.False);
            Assert.That(
                Guard.ShouldIgnorePlatformCollision(PlatformLayout.First),
                Is.True);
            Assert.That(
                Guard.ShouldIgnorePlatformCollision(PlatformLayout.Second),
                Is.True);
            Assert.That(
                Guard.ShouldIgnorePlatformCollision(PlatformLayout.Third),
                Is.True);
        }
    }
}
