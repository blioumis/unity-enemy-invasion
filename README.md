# Enemy Invasion — Unity 3D Shooting Game

A 3D shooting game developed using Unity and C# as part of the **Computer Graphics and Interaction Systems** course at the Department of Computer Science and Engineering, University of Ioannina.

The player controls a cone-shaped character called the Shooter, defending against five descending enemies that move in synchronized patterns and fire projectiles toward the ground.

The project demonstrates fundamental game development concepts, including 3D scene construction, object movement, prefab instantiation, projectile mechanics, collision detection, camera controls, and game state management.

## Technologies

- Unity 6.0 (6000.0.63f1) LTS
- C#
- Unity 3D Built-In Render Pipeline
- Blender
- Wavefront OBJ 3D Models
- Unity Materials and Textures
- Unity Prefabs
- Visual Studio
- Windows 11

## Gameplay

The objective is to eliminate all five enemies before they reach the Shooter or the ground.

The enemies move horizontally in a synchronized pattern, periodically descend, and fire projectiles at random intervals.

The Shooter moves along the X-axis and fires upward to destroy the enemies.

The player wins by destroying all enemies. The game ends in defeat if an enemy or an enemy projectile hits the Shooter, or if an enemy reaches the ground.

### Features

- Interactive 3D game scene with a textured ground.
- Custom cone-shaped Shooter model created in Blender.
- Five enemy models positioned in a horizontal formation.
- Synchronized horizontal and vertical enemy movement.
- Randomized enemy projectile firing.
- Player movement along the X-axis.
- Projectile generation using Unity prefabs.
- Player and enemy projectile movement.
- Projectile–enemy collision detection.
- Enemy–player and projectile–player collision detection.
- Win and Game Over conditions.
- Interactive camera movement and rotation.
- Frame-time-based movement using `Time.deltaTime`.
- Game resolution of 1024 × 768.

## Controls

| Key | Action |
|---|---|
| `J` | Move Shooter left |
| `L` | Move Shooter right |
| `Space` | Fire projectile |
| `Left Arrow` / `Right Arrow` | Move camera along the X-axis |
| `Up Arrow` / `Down Arrow` | Move camera along the Z-axis |
| `+` / `-` | Adjust camera height |
| `R` | Rotate camera around its Y-axis |

## Implementation

### 3D Scene and Models

The game environment consists of a large ground plane, a player-controlled Shooter, and five enemy objects.

The ground uses a rocky texture applied through a Unity material.

The Shooter was modeled as a cone in Blender, exported in Wavefront OBJ format, and imported into Unity. A red material was applied to distinguish it from the enemies.

The five enemies use the provided 3D model, arranged symmetrically around the center of the scene and rendered with a green material.

### Enemy Movement

Enemy movement is implemented in `EnemyMovement.cs`.

Each enemy follows a repeating horizontal movement pattern:

1. Move to the right.
2. Return to the starting horizontal position.
3. Move to the left.
4. Return to the starting horizontal position.
5. Descend vertically and repeat the sequence.

Movement uses `Vector3.MoveTowards` and is updated every frame.

The enemies follow the same movement pattern and descend by a fixed vertical step after completing each cycle.

### Enemy Projectiles

Enemy shooting behavior is implemented through two scripts:

- `EnemyFire.cs` schedules projectile creation using randomized time intervals.
- `EnemyBulletBeh.cs` controls downward projectile movement, ground detection, and player collision detection.

Enemy projectiles are created dynamically using `Instantiate()` and a reusable Unity prefab.

### Shooter Movement and Firing

Player movement and projectile generation are implemented in `ShooterController.cs`.

The Shooter moves horizontally using the `J` and `L` keys, with restrictions on its movement boundaries.

Pressing `Space` creates a new projectile at the Shooter's current position.

The `ShooterBulletBeh.cs` script controls upward projectile movement and detects collisions with enemies.

When a projectile hits an enemy, both objects are destroyed.

### Collision Detection and Game States

Collision detection is implemented through distance calculations using `Vector3.Distance`.

The game supports two outcomes:

**Victory:** All five enemies have been destroyed.

**Defeat:** An enemy or enemy projectile collides with the Shooter, or an enemy reaches the ground.

The game displays the corresponding message in the Unity Console and stops gameplay using `Time.timeScale = 0`.

### Interactive Camera

Camera controls are implemented in `CamController.cs`.

The player can move the camera along the X and Z axes, adjust its height along the Y-axis, and rotate it around its own vertical axis.

Camera movement is calculated using frame-time-based transformations.

## Main Scripts

| Script | Responsibility |
|---|---|
| `ShooterController.cs` | Player movement and projectile firing |
| `ShooterBulletBeh.cs` | Player projectile movement and enemy collisions |
| `EnemyMovement.cs` | Enemy movement patterns and player collision detection |
| `EnemyFire.cs` | Randomized enemy projectile generation |
| `EnemyBulletBeh.cs` | Enemy projectile movement and player collisions |
| `CamController.cs` | Camera movement, height adjustment, and rotation |

## Repository Structure

    unity-enemy-invasion/
    ├── Assets/
    │   ├── Materials/
    │   ├── Models/
    │   ├── Prefabs/
    │   ├── Scenes/
    │   ├── Scripts/
    │   │   ├── CamController.cs
    │   │   ├── EnemyBulletBeh.cs
    │   │   ├── EnemyFire.cs
    │   │   ├── EnemyMovement.cs
    │   │   ├── ShooterBulletBeh.cs
    │   │   └── ShooterController.cs
    │   └── Textures/
    ├── Packages/
    ├── ProjectSettings/
    ├── demo.mp4
    ├── .gitignore
    └── README.md

Unity `.meta` files are retained to preserve asset references and project configuration.

Generated Unity cache files, local IDE settings, and build outputs are excluded through `.gitignore`.

## Getting Started

### Prerequisites

- Unity Hub
- Unity Editor 6.0 (6000.0.63f1) LTS
- A compatible Windows development environment

### Opening the Project

1. Clone or download the repository.
2. Open Unity Hub.
3. Select **Add project from disk**.
4. Select the `unity-enemy-invasion` directory containing `Assets`, `Packages`, and `ProjectSettings`.
5. Open the project using the specified Unity Editor version.
6. Allow Unity to import the assets and packages.
7. Open the game scene from the `Assets/Scenes` directory.
8. Press **Play** in the Unity Editor to start the game.

The project uses the Unity Built-In Render Pipeline.

## Gameplay Demonstration

[Watch Gameplay Demo](demo.mp4)

The demonstration shows the 3D environment, Shooter movement, enemy behavior, projectile firing, collisions, and camera interaction.

## Academic Information

- **University:** University of Ioannina
- **Department:** Computer Science and Engineering
- **Course:** Computer Graphics and Interaction Systems
- **Academic Year:** 2025–2026
- **Assignment:** Programming Assignment 2
- **Original Project Title:** Project 2 – 2025 – Enemy Invasion
- **Project Type:** Academic Team Project
- **Team Size:** 2 students
- **Game Engine:** Unity 6.0
- **Programming Language:** C#

## Team Collaboration

This project was developed collaboratively by a team of two students.

The implementation was divided into components involving scene configuration, 3D object placement, enemy movement, projectile behavior, player controls, collision detection, and camera functionality.

Both team members collaborated on prefab integration, script configuration, testing, and the final application build.

## Copyright and Attribution

Copyright © 2025 the original student project contributors.

All rights reserved for the original student-developed source code and creative contributions.

The student-developed implementation is attributed to its original contributors. Unauthorized copying, redistribution, or presentation of this work, in whole or in part, as someone else's original work is not permitted.

The academic assignment specifications, provided 3D models and textures, and third-party software remain subject to the rights and licenses of their respective owners.

This repository is intended for educational and professional portfolio purposes.

No open-source license is granted for the original student-developed code.