# 2D Vertical Endless Runner

A Unity-based 2D endless runner game where the player moves upward while avoiding obstacles and collecting items.

## Game Overview

- **Movement**: Player automatically moves upward, player controls left/right movement
- **Objective**: Survive as long as possible while collecting items for points
- **Controls**: Use A/D or Left/Right arrow keys to move horizontally
- **Camera**: Follows player vertically for smooth scrolling

## Features

- Vertical scrolling gameplay
- Procedural obstacle spawning
- Score system
- Game over and restart functionality
- Smooth camera following
- Background parallax scrolling
- Collectible items

## Setup Instructions

1. **Open in Unity**: Open Unity Hub and create a new 2D project, or open this folder in Unity
2. **Import Scripts**: All C# scripts are in the `Assets/Scripts/` folder
3. **Scene Setup**: Open the `GameScene.unity` file
4. **Configure Components**: 
   - Attach `PlayerController` script to the Player GameObject
   - Attach `GameManager` script to the GameManager GameObject
   - Attach `CameraFollow` script to the Main Camera
5. **Build and Run**: Press Play in Unity or build for your target platform

## Scripts Overview

- **PlayerController.cs**: Handles player movement and collision detection
- **GameManager.cs**: Manages game state, scoring, and obstacle spawning
- **ObstacleMovement.cs**: Controls obstacle behavior and movement
- **CameraFollow.cs**: Smooth camera following for vertical movement
- **BackgroundScroller.cs**: Parallax background scrolling effect
- **Collectible.cs**: Collectible item behavior
- **ObstacleSpawner.cs**: Advanced obstacle spawning system

## Customization

- Adjust movement speeds in PlayerController
- Modify spawn rates in GameManager
- Change obstacle types and patterns
- Customize camera follow behavior
- Add new collectible types

## Requirements

- Unity 2022.3 LTS or newer
- 2D template project recommended
- Basic C# knowledge for modifications

## Controls

- **A/Left Arrow**: Move left
- **D/Right Arrow**: Move right
- **Space**: (Future: Jump/Boost)
- **R**: Restart game (when game over)

## Game Mechanics

- Player continuously moves upward
- Obstacles spawn randomly and move toward the player
- Collect items for points
- Avoid obstacles to survive
- Difficulty increases over time
- Game ends on collision with obstacles

## Future Enhancements

- Power-ups and special abilities
- Multiple player characters
- Sound effects and music
- Particle effects
- Level progression system
- Achievement system

 Game Structure Created
Core Scripts:
PlayerController.cs - Handles player movement (automatic upward + manual left/right)
GameManager.cs - Manages game state, scoring, and basic obstacle spawning
ObstacleMovement.cs - Controls obstacle behavior and movement
CameraFollow.cs - Smooth camera following for vertical movement
BackgroundScroller.cs - Parallax background scrolling effect
Collectible.cs - Collectible item behavior for scoring
ObstacleSpawner.cs - Advanced obstacle spawning system
Obstacle.cs - Basic obstacle properties and behavior
UIManager.cs - Handles game UI and menus
Key Features:
✅ Vertical scrolling - Player moves upward automatically
✅ Horizontal control - Use A/D or arrow keys to dodge left/right
✅ Obstacle spawning - Random obstacles that move toward the player
✅ Scoring system - Collect items for points
✅ Game over handling - Restart functionality
✅ Camera following - Smooth vertical camera movement
✅ Background scrolling - Parallax effect for immersion
How to Use:
Open Unity and create a new 2D project
Copy these scripts into your Assets/Scripts/ folder
Create the scene objects:
Player GameObject with PlayerController script
GameManager GameObject with GameManager script
Main Camera with CameraFollow script
Set up the UI elements (score text, game over panel, restart button)
Press Play to test!
Controls:
A/Left Arrow: Move left
D/Right Arrow: Move right
Automatic: Player moves upward continuously
The game is designed to be easily expandable - you can add power-ups, different obstacle types, sound effects, particle systems, and more advanced features. All the core mechanics are in place for a solid endless runner foundation!
Would you like me to help you set up any specific part of the game or add additional features?