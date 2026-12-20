# Neon Tilt Maze 3D (Unity / C#)
## This Project is made from zero (no ready Github) but i use AI  to establish it completely , and i don't understand all the things given by him.
A 3-level 3D tilt-maze game built in Unity with stabilized ball physics, procedural sound effects, checkpoint respawning, persistent best-time tracking, and a neon cyan/gold UI.

## Features
- **3 Progressive Levels** (`Level1` → `Level2` → `Level3`) with increasing difficulty.
- **Balanced Tilt Physics** (`BoardTilt.cs`) with perpendicular floor-anchoring force (`stickToFloorForce`) and zero-bounce `BallPhysics` material.
- **Checkpoints & Respawn** (`BallRespawn.cs`) with fall tracking.
- **Persistent Records** (`GameManager.cs`) using `DontDestroyOnLoad` and `PlayerPrefs`.
- **Procedural Sound Effects** (`SoundEffectsManager.cs` & `BallAudio.cs`) — no external audio files needed.
- **Neon UI & Stats Popups** (`NeonButtonEffect.cs`) — Pause menu, Level Complete stats popup, and Grand Victory summary with rank (`S` / `A` / `B` / `C`).

## Controls
- **WASD / Arrow Keys:** Tilt the board
- **Esc / P:** Pause / Resume

## How to Run
1. Clone this repository.
2. Open the folder in **Unity Hub** (Unity 6.x).
3. Open `Assets/Scenes/Level1.unity` and press **Play**.
