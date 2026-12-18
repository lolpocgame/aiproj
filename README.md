# Lantern Hollow — W14 Vertical Slice

2D platformer vertical slice in Unity 6 (6000.6), built with an AI coding agent (Cline/Coplay).

## How to run
1. Open the project folder in Unity Hub with Unity 6000.6.10f1.
2. Wait for import to finish; Console must show 0 errors.
3. Open `Assets/Scenes/Main.unity` and press **Play**.
Controls:
- Arrows / WASD — move Pip
- Space — jump
- R — restart after win or lose

Goal: touch the yellow flag to win. Touch the guard or fall below `FallLoseY` to lose.

## Starting point
Option 2: class mechanics (Pip, platforms, guard) with my own theme and AI-made art
(Lantern Hollow — misty lantern-lit cave, teal and warm yellow pixel art).

## System built with the coding agent
`Guard.cs` — **reflex agent**. It reads its own X position every frame and reverses
direction at `GuardMinX` / `GuardMaxX`. Chosen because it is the smallest behaviour
that satisfies the patrol spec and is easy to test.

## Test that can fail
`GuardTests.cs` drives the real Guard object and checks that it moves and turns
around at both ends. Setting `GuardSpeed = 0` in `Assets/Scripts/Tuning.cs` makes
the test fail; restoring it makes it pass.

## Placeholders
- Goal flag is a colored rectangle placeholder (unless replaced by final art)
- No menus; win/lose are plain text messages
- No animation (static sprites)
- No sound
- Background is one static image
- Default engine UI font

## Project files
- `Assets/Scripts/Tuning.cs` — all game numbers
- `Assets/Scripts/` — Player, Guard, Platform, GoalFlag, GameState, Background
- `Assets/Tests/EditMode/` — NUnit tests
- `Assets/Scenes/Main.unity` — playable level
- `AGENTS.md` — rules for the coding agent
- `Assets_generated/` — all AI images, rejected included
- `Image_log.pdf`, `Vibe_coding_log.pdf`, `AI_chat_log.pdf`, `Video.mp4`