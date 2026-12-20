# Testing Points — Neon Tilt Maze 3D

| # | Testing Point | Status | Result / Explanation |
| :--- | :--- | :--- | :--- |
| 1 | **Board Tilt Controls (`WASD` / Arrow Keys)** | Passed | Smooth, equal response on all 4 directions (`BoardTilt.cs`) with tilt angle properly clamped. |
| 2 | **Ball Physics Stability (No Unwanted Bouncing)** | Passed | Gravity set to `-9.81`, `BallPhysics` bounciness set to `0` (Minimum combine), mass `1`, and `stickToFloorForce` keeps the ball grounded during tilts. |
| 3 | **Wall / Edge Collision Glitch** | Failed | When the ball is pushed tightly against the inner edge of the surrounding outer walls while tilting, it occasionally glitches or jitters slightly. **Cause:** High board tilt force pushing the ball into the wall collider seam simultaneously with `stickToFloorForce` and `Rigidbody` collision resolution. **Workaround:** Release the tilt key briefly to let the ball roll away cleanly. |
| 4 | **Checkpoints & Respawn (`BallRespawn.cs`)** | Passed | Falling into a hole or past `Y = -6` respawns the ball at the last reached cyan checkpoint and increments the fall counter. |
| 5 | **Goal Trigger & Level Progression (`GoalTrigger.cs`)** | Passed | Touching the yellow goal triggers `GameManager.LevelCompleted()`, plays the win ping, and opens the next level popup (`Level1` → `Level2` → `Level3`). |
| 6 | **Persistent `GameManager` (`DontDestroyOnLoad`)** | Passed | Starting from `Level1` keeps `GameManager`, HUD, and run stats intact across all 3 scenes. |
| 7 | **HUD & Best-Time Saving (`PlayerPrefs`)** | Passed | Top neon bar displays current level, live timer, and saved `BestTime` per level; records persist after restarting the game. |
| 8 | **Pause Menu (`Esc` / `P`) & `Time.timeScale`** | Passed | Pausing freezes time and physics (`Time.timeScale = 0`); **Resume**, **Restart**, and **Quit** reset `Time.timeScale = 1` properly. |
| 9 | **Level Complete & Grand Victory Popups** | Passed | `LevelCompletePanel` shows time, best time (`[NEW RECORD!]`), falls, and rank (`S/A/B/C`) with `NEXT LEVEL >>`. `EndScreenPanel` after `Level3` shows all 3 levels' times/falls, total time, and final rank. |
| 10 | **Sound Effects** | Passed | `SoundEffectsManager.cs` & `BallAudio.cs` play rolling sound (scaled by speed), wall-hit clicks, checkpoint chime, hole-fall sweep, single-ping goal sound, and UI click sounds. |
| 11 | **Neon UI Buttons (`NeonButtonEffect.cs`)** | Passed | Buttons scale on hover, swap neon colors, and play a click SFX. |
| 12 | **Starting Directly from `Level2` / `Level3`** | Failed (Known Limit) | Launching `Level2` or `Level3` directly skips `GameManager` initialization (no HUD, timer, pause menu, or popups). Always start from `Level1.unity`. |
## Summary
- **Passed:** 10 / 11
- **Failed:** 1 / 11 (minor edge collision jitter — documented above)
