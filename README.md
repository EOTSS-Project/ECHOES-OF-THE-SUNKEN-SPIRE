# Echoes of the Sunken Spire

**Echoes of the Sunken Spire** is a 3D platforming and environmental puzzle game developed using Unity.

The project focuses on combining platforming mechanics, environmental interaction, puzzle solving, and light-based gameplay within a mysterious underwater structure.

## Project Overview

The game takes place inside a forgotten underwater temple and mechanical tower known as the **Sunken Spire**.

The player controls a lone character attempting to ascend through the structure. Progression requires navigating platforms, avoiding environmental hazards, solving puzzles, and discovering paths hidden throughout the environment.

A central element of the game is the interaction between **light and the environment**. The player uses a lantern and other light sources to interact with objects, reveal hidden passages, and solve environmental puzzles.

## Game Genre

- 3D Platformer
- Puzzle
- Environmental Action
- Exploration

## Core Gameplay

The gameplay is based on exploration and progression through different sections of the Sunken Spire.

The main gameplay elements include:

- **3D Platforming:** Navigating platforms and vertical sections of the environment.
- **Environmental Puzzles:** Solving puzzles by observing and interacting with surrounding objects.
- **Light-Based Interaction:** Using light sources to manipulate or reveal elements of the environment.
- **Hidden Paths:** Discovering passages and alternative routes through environmental clues.
- **Environmental Hazards:** Avoiding obstacles and dangerous areas while progressing through the level.
- **Timed Challenges:** Completing certain sections or interactions within a limited amount of time.
- **Exploration:** Investigating the environment and discovering different areas of the structure.

## Main Objective

The primary objective of the player is to reach the upper sections of the Sunken Spire.

To progress, the player must combine movement, observation, environmental interaction, and puzzle-solving skills. Each section of the structure introduces obstacles and environmental challenges that must be overcome to continue the ascent.

## Technical Implementation

The project is developed in **Unity** using C#.

The implementation includes several Unity systems and game development concepts:

- Character movement and physics
- Rigidbody and Character Controller systems
- Collision detection
- Triggers and Colliders
- Raycasting
- Environmental interaction systems
- Light-based gameplay mechanics
- Shader Graph
- Materials and lighting
- Prefab-based object organization
- Level design
- Scene management

## Project Structure

The main project content is organized under:

`Assets/_Project/`

The primary directories include:

| Directory | Description |
| --- | --- |
| `Art/` | Materials and visual assets used in the game |
| `Prefabs/` | Reusable game objects |
| `Scenes/` | Unity scenes |
| `Scripts/` | C# scripts implementing gameplay systems |

## Main Scene

The primary game scene is located at:

`Assets/_Project/Scenes/Main.unity`

## Development Environment

The project is developed using:

**Unity 6.3 LTS (6000.3.4f1)**

Using the specified Unity version is recommended when opening the project to prevent compatibility issues.

## Running the Project

To run the project:

1. Clone or download the repository.
2. Open **Unity Hub**.
3. Select **Add project from disk**.
4. Select the project directory.
5. Open the project using **Unity 6.3 LTS (6000.3.4f1)**.
6. Open `Assets/_Project/Scenes/Main.unity`.
7. Enter **Play Mode** in the Unity Editor.

## Development Status

The project is currently under development.

Gameplay systems, environmental puzzles, level design, lighting, visual effects, and other game elements may change as development progresses.

## Team

Developed as a university game development project by the **EOTSS Project Team**.

## Week 6 – Balance and Gameplay Testing

**Implemented by: Tuğçe Naz Eser**

### Cargo Balance Values

| Cargo Type | Points | Weight |
| --- | --- | --- |
| CT_Light | 1 | 0 |
| CT_Heavy | 3 | 1 |

The initial ScriptableObject values were checked in the Unity Inspector and matched the assigned configuration.

### Gameplay Test Results

- The game successfully started in Play Mode.
- Cargo spawning was observed in the scene.
- Light cargo was successfully collected and carried by the player.
- The Console confirmed the light cargo values: 1 point, 0 additional weight, and player mass of 1.
- The player was able to move between platforms while carrying a crystal.
- The crystal counter reached 3/5 during gameplay.
- The level was difficult to navigate, particularly in sections involving platform jumps and rising water.

### Issues Observed

During testing, a large turquoise platform obstructed the camera view and made it difficult to see the player and nearby platforms. The platform named S3_Echo_B was identified as a possible source of obstruction, but the exact cause has not been confirmed.

### Balance Evaluation

The light cargo was successfully tested. The heavy cargo configuration was verified in the Inspector, but its movement and jumping effects were not fully tested.

The current score and weight values were retained because there was insufficient comparative gameplay evidence to justify changing them.

### Recommendations

- Review camera obstruction around the turquoise platforms.
- Evaluate platform visibility and jumping difficulty.
- Compare light and heavy cargo movement in a controlled test before adjusting the balance values.

**Test Status:** Partially completed. Further heavy cargo testing is recommended.


## Week 7 – Glance Test

**Implemented by: Tuğçe Naz Eser**

### Gameplay Test Results

- Score and remaining time are clearly visible during gameplay.
- The Play Again button is easy to locate and successfully restarts the game.
- The 120-second round duration provides a challenging gameplay experience.
- The game-over panel correctly displays the current score and best score.

### Integration Checklist

- HUD and round timer are working correctly.
- Round Length is set to 120 seconds.
- GameOverPanel is inactive at startup.
- Main scene is included in the Scene List.
- TextMesh Pro resources are available locally.
- HUD texts are displayed correctly in 4:3 aspect ratio.
- No red Console errors were detected.

### Final Evaluation

The HUD, timer, game-over panel, and restart functionality were successfully verified during individual gameplay testing. The integration works as expected in the tested scenarios.

**Test Status:** Individual integration testing completed. Independent player testing is pending. 

## Week 9 – Feel Notes

**Implemented by: Ahmet Yağız Demirci**

### What Each Animation Tells the Player

| Clip | Setup | What the player reads from it |
| --- | --- | --- |
| Courier_Idle | Scale.y 1 → 1.05 → 1, 1 s loop | The courier is alive and waiting; the game is not frozen. |
| Courier_Walk | Rotation.z ±6°, state speed 2 | The courier is moving under its own power. |
| Courier_Jump | Stretch (0.8, 1.25, 0.8) → squash (1.15, 0.85, 1.15), state speed 3, no loop | The jump input was accepted on that exact frame. |
| Courier_HeavyPickup | 0.35 s, plays once | This crystal is heavy: expect slower movement and lower jumps. |
| GameOver_Show | Alpha 0 → 1, Scale 0.8 → 1, Unscaled Time | The round is over; the panel arrives smoothly even though the game is stopped. |

### Observations

- **Walking with a heavy crystal:** Max speed is 5 and CT_Heavy halves it to 2.5, still far above the MoveSpeed 0.5 threshold, so the walk clip keeps playing correctly. However, the sway runs at the same rate as when empty (state speed is fixed at 2). The body does not "look" heavier while walking; only the pickup clip shows the weight.
- **Jumping with a heavy crystal:** The jump impulse is halved with CT_Heavy, but Courier_Jump plays the same strong stretch. The stretch suggests a full jump, then the courier rises only half as high. A smaller stretch for heavy loads would match better.
- **Sliding on slopes:** MoveSpeed is taken from the horizontal Rigidbody velocity. If the courier slides down a slope without input, the walk clip also plays, so sliding looks like walking.
- **Falling:** Vertical speed is ignored (v.y = 0), so falling and rising water do not trigger the walk clip. This works as intended.
- **Landing:** Courier_Jump returns to Idle only after the clip ends (Has Exit Time, 0.25 s blend). If the player starts walking right after landing, the walk clip starts a moment later.
- **Physics stays on the root:** The clips only change Scale and Rotation of Visual and Apply Root Motion is off, so animation never moves the collider.

### Checklist

- Round Length is 120 seconds (the value chosen in Week 7, unchanged).
- GameOverPanel is inactive at startup.
- Apply Root Motion is off on Visual.
- GameOverPanel Animator Update Mode is Unscaled Time.
- Main scene is in the Scene List.

### Suggestions for Next Week

- Drive the Courier_Walk state speed from MoveSpeed, so a loaded courier sways more slowly.
- Use a softer jump stretch when carrying a heavy crystal.
- Use a separate "slide" state, or a minimum input check, so sliding does not play the walk clip.

## Week 9 - Freeze-Frame Test

**Implemented by: Mehmet Kaan Göztaş**

The game was paused at random moments during idle, walking,
and jumping animations to evaluate character readability.

| Animation | Observation | Result |
|-----------|-------------|--------|
| Idle | Standing still with a subtle breathing motion. | Passed |
| Walk | Moving with a clear side-to-side body tilt. | Passed |
| Jump | Jumping with a noticeable vertical stretch. | Passed |

**Conclusion:** All three actions were clearly distinguishable
from frozen frames during individual testing. The animations
successfully communicated the character's current action.

## Enemy Rules

### Enemy Behavior
- Enemies patrol randomly between predefined patrol points using Unity NavMesh.
- Enemies detect and chase the player when the player is carrying cargo and enters their detection range.
- Enemies continue chasing the player while the cargo is being carried.
- When an enemy touches the player, the carried cargo drops to the ground.
- After the cargo is dropped, the enemy stops chasing and returns to its normal patrol behavior.

### Enemy Placement
- Patrol points define the enemy's patrol destinations.
- Patrol points should be placed on reachable NavMesh areas.
- Elevated crates and inaccessible platforms may cause navigation issues.

### Rising Water Interaction
- The arena contains a rising water system.
- When the water level rises, enemies can become submerged and disappear from the player's view.

### Enemy Behavior Testing
- Enemy behavior was tested with the rising water object temporarily disabled.
- Random patrol, player detection, chasing, cargo dropping and returning to patrol were successfully observed.
- No behavioral problems were observed during this test with the water disabled.
- The rising water system should be considered when evaluating enemy visibility and placement.

## Difficulty Notes

### Wave System
The game is designed to use a three-wave enemy spawning system.
Each wave is intended to increase difficulty through additional enemies and increased movement speed.

### Current Testing Status
- The first enemy spawn was observed during testing.
- The second and third waves have not yet been successfully verified.
- Further testing and WaveSpawner configuration checks are required to confirm the complete wave progression.

### Enemy Difficulty Evaluation
Enemy behavior was tested separately with the rising water temporarily disabled.
The enemy successfully detected and chased the player carrying cargo, dropped the cargo upon contact, and returned to patrol afterward.

## Credits

All sounds are in `Assets/_Project/Audio/W10_Sounds/`.

- `pickup`, `deliver`, `jump`, `hit`, `round_over`, `music_loop`: Week 10 sound pack, synthesised for the Game Design course, free to use
- `game_start`: "game start" by mokasza, https://freesound.org/people/mokasza/sounds/810178/, licensed under CC BY 4.0 (https://creativecommons.org/licenses/by/4.0/)
- `light_drop`: "snd_small_object_hit.wav" by gristi, https://freesound.org/people/gristi/sounds/562199/, CC0
- `heavy_drop`: "Heavy Boulder Thud" by DRAGON-STUDIO, https://pixabay.com/sound-effects/film-special-effects-heavy-boulder-thud-515257/, Pixabay Content License
- `drown_splash`: "Water Splash" by Universfield, https://pixabay.com/sound-effects/film-special-effects-water-splash-229315/, Pixabay Content License
- `music_guitar_loop`: "Relaxing Guitar Loop V5" by IdoBerg, https://pixabay.com/sound-effects/musical-relaxing-guitar-loop-v5-245859/, Pixabay Content License
