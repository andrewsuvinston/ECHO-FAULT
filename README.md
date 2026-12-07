# ECHO//FAULT (`echo_fault`)

A dark pixel-art 2D precision platformer and puzzle adventure built in Unity 2D.  
You control the **Wanderer**, a mysterious hooded traveler navigating **THE SYSTEM**—an artificial simulation that has begun to malfunction.

> **Current Milestone:** `EF-001` — Unity Project Initialization and Player Movement

---

## Unity Environment Detected

- **Unity Version:** `2022.3.62f2` (`7670c08855a9`)
- **Render Pipeline:** Built-in Render Pipeline
- **Input Configuration:** Legacy Input Manager (`UnityEngine.Input`, `activeInputHandler: 0`)
- **Target Platforms:** Windows (initial), Android (planned)

---

## How to Open the Project

1. Open **Unity Hub**.
2. Click **Add** -> **Add project from disk** and select `D:\Projects\ECHO-FAULT`.
3. Ensure Unity Editor **`2022.3.62f2`** is selected.
4. Click the project to open it in the Unity Editor.

---

## How to Run the Game

- **Option A (Entry Scene):** Open `Assets/Scenes/Main/Main.unity` and press **Play** (`Ctrl + P`). `MainSceneLoader` automatically loads `MovementTest`.
- **Option B (Direct Test Level):** Open `Assets/Scenes/TestLevels/MovementTest.unity` directly and press **Play**.

---

## Controls

| Action | Keyboard (Windows) | Touch (Android) |
| :--- | :--- | :--- |
| Move Left | `A` or `Left Arrow` | Hold `‹` button (bottom-left) |
| Move Right | `D` or `Right Arrow` | Hold `›` button (bottom-left) |
| Jump | `Space`, `W`, or `Up Arrow` | Tap `↑` button (bottom-right) |
| Restart Test Level | `R` | `R` (or Pause Menu `RESTART`) |
| Pause / Resume | `Escape` | Tap `Ⅱ` button (top-right) |

---

## Implemented Features (EF-001)

- **Clean Project Structure:** Organized folders under `Assets/` (`Animations`, `Audio`, `Prefabs`, `Scenes`, `Scripts`, `Sprites`, `UI`).
- **Wanderer Player Prefab (`Assets/Prefabs/Player/Wanderer.prefab`):**
  - `Rigidbody2D` (Dynamic, Freeze Z Rotation, Continuous collision detection, Interpolate, custom gravity via script).
  - `CapsuleCollider2D` and `SpriteRenderer` with placeholder pixel-art sprite (`1` Pixel Per Unit, Point filtering).
- **Precision 2D Movement (`PlayerController2D.cs`):**
  - Input collection in `Update()`, physics execution in `FixedUpdate()`.
  - Smooth horizontal acceleration (`1400 u/s²`) up to `180 u/s` and smooth deceleration/friction (`1800 u/s²`).
  - Responsive jump (`360 u/s`), custom gravity (`980 u/s²`), and capped fall speed (`600 u/s`).
  - **Coyote Time (`0.10 s`)** for forgiving ledge jumps.
  - **Jump Buffering (`0.12 s`)** for responsive pre-landed jump inputs.
  - Zero-allocation `Physics2D.OverlapBox` ground detection against the `Ground` layer.
  - Prevents unlimited air jumping.
- **2D Camera Follow (`CameraFollow2D.cs`):**
  - Smooth `LateUpdate` camera tracking via `Vector3.SmoothDamp`.
  - Includes `CameraMode` (`FollowTarget` / `FixedRoom`) for future fixed-screen puzzle rooms.
- **Test Level (`MovementTest.unity`) & Game Loop (`GameManager.cs`):**
  - Starting platform, long ground floor, and multi-height platforms on the `Ground` layer.
  - Instant scene restart (`R`) and pause/resume (`Escape`) with minimal pause overlay.
- **Android Touch Controls (`MobileControlsCanvas.prefab`):**
  - Landscape-only Liquid Glass arrow HUD: thick, rounded solid chevron silhouettes (`Left` and `Right` at `200×170` with `50px` gap, `Jump` rotated 90° CCW upward at `175×175`, and `Pause` `Ⅱ` at `76×60`) inside `SafeAreaFitter`.
  - Translucent dark blue/cyan glass fill, thin soft edge highlight, gentle inner reflection, and smooth `Time.unscaledDeltaTime` scale (`0.91`) + brightness + glow feedback.
  - Functional Liquid Glass Pause Menu (`RESUME` and `RESTART`) shared across Android and Windows.
  - Multi-touch `EventSystem` pointer handling (`HoldTouchButton`, `PressTouchButton`) that supports simultaneous movement + jump and clears state on release, exit, cancel, or focus loss.
  - Automatically hidden on Windows standalone; toggle `Force Show In Editor` on `MobileControlsUI` to test in the Editor.

---

## Known Limitations (EF-001)

- Placeholder pixel-art sprites only; animations and audio are not yet implemented.
- Desktop keyboard input and Android on-screen touch controls are implemented; `Force Show In Editor` on `MobileControlsUI` is off by default so Windows builds hide the touch overlay.
- Pause UI uses a minimal `OnGUI` overlay rather than a full UI Canvas menu.
- Future mechanics (traps, gravity manipulation, memory puzzles, secrets, procedural levels, multiple endings, adaptive difficulty) are intentionally out of scope for EF-001.

---

## Manual Testing Instructions

Open `Assets/Scenes/Main/Main.unity` (or `Assets/Scenes/TestLevels/MovementTest.unity`) and enter **Play Mode**, then verify:

1. **Spawn & Visuals:** The Wanderer spawns on `StartingPlatform` and is clearly visible against the dark background.
2. **Horizontal Movement:** Hold `A`/`Left` and `D`/`Right` to verify smooth acceleration up to full speed and smooth deceleration when released.
3. **Jumping & Landing:** Press `Space`/`W`/`Up` to jump onto `Platform_Low`, `Platform_Mid`, and `Platform_High`, and drop to `LongGroundPlatform`.
4. **No Air Jumping:** While airborne after a jump, press jump repeatedly and confirm the Wanderer cannot jump again until touching ground.
5. **Coyote Time:** Walk off a platform edge and press jump within ~`0.10 s`—the jump should still trigger.
6. **Jump Buffering:** Press jump just before (`~0.12 s`) landing on a platform—the Wanderer should jump immediately upon touching down.
7. **Camera Follow:** Move across the level and confirm `Main Camera` tracks the Wanderer smoothly without excessive lag.
8. **Pause & Resume:** Press `Escape` to freeze gameplay and display the `PAUSED` overlay; press `Escape` again to resume.
9. **Restart:** Move away from the spawn point (or pause) and press `R` to confirm `MovementTest` reloads cleanly with time unpaused.
