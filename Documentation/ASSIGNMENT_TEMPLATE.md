# ASSIGNMENT DOCUMENTATION TEMPLATE

## BALL MAZE ESCAPE - University Assignment

---

## 1. TITLE PAGE

```
BALL MAZE ESCAPE
3D Unity Game Development Project

Course: [Your Course Name]
Assignment: Game Development Project
Student Name: [Your Name]
Student ID: [Your ID]
Date Submitted: [Date]
University: [University Name]
```

---

## 2. OBJECTIVE

### Assignment Goals:

The objective of this project is to create a beginner-level 3D game in Unity that demonstrates:

- Understanding of 3D game development concepts
- Scene hierarchy and GameObject organization
- Physics-based character movement
- Collision detection and trigger zones
- Basic C# scripting
- Material and texture application
- Lighting setup
- User interface implementation

### Game Concept:

"Ball Maze Escape" is a simple 3D puzzle game where the player controls a rolling sphere through a small maze. The objective is to navigate from the starting position to the finish zone while avoiding maze walls.

---

## 3. SOFTWARE USED

### Development Tools:

- **Unity 2022.3 LTS** (or your version)
  - 3D graphics engine
  - Scene editor
  - Built-in physics engine

- **Visual Studio Code** (or Visual Studio 2022)
  - C# script development
  - Code editor

- **Windows 11** (or your OS)
  - Development platform

### Software Functions:

| Software | Purpose |
|----------|---------|
| Unity | Game engine, scene design, object placement |
| VS Code | Script writing and editing |
| Windows Explorer | File management |

---

## 4. GAME DESCRIPTION

### Game Overview:

Ball Maze Escape is a minimalist 3D puzzle game designed for beginners. The player controls a sphere rolling through a maze using keyboard input.

### Core Gameplay:

1. **Objective:** Navigate the ball to the finish zone
2. **Controls:** WASD or Arrow Keys
3. **Challenge:** Maze walls block the path
4. **Win Condition:** Ball enters the green finish zone

### Visual Design:

- **Minimalist aesthetic** - Simple geometric shapes
- **Clear visual hierarchy** - Distinct ball, walls, finish zone
- **Proper lighting** - Both directional and point lights
- **Textured floor** - Grass texture for visual interest

### Technical Design:

- **Physics-based movement** - Ball uses Rigidbody for natural rolling
- **Collision detection** - Walls block movement
- **Trigger zones** - Finish area detects player entry
- **Simple UI** - Instructions and win screen

---

## 5. FEATURES IMPLEMENTED

### Required Features:

✓ **3D Scene Geometry**
  - Plane as floor with grass texture
  - Cube geometry for maze walls
  - Sphere as player character

✓ **Lighting System**
  - Directional light (simulates sunlight)
  - Point light (ambient illumination)

✓ **Imported External Object**
  - 3D model (tree/barrel/etc.)
  - Properly scaled and positioned

✓ **Physics and Movement**
  - Rigidbody physics on player ball
  - Keyboard controls (WASD/Arrows)
  - Smooth acceleration and deceleration

✓ **Win Condition**
  - Trigger-based finish zone
  - Win detection and UI display
  - "YOU WIN" message

✓ **Texture and Materials**
  - Grass texture applied to floor
  - Material system usage
  - Visual differentiation of objects

### Implementation Quality:

- Code is clean and well-commented
- Scripts follow beginner-friendly structure
- All GameObjects properly organized in hierarchy
- Collision detection works correctly
- Physics feel responsive and fair

---

## 6. SCRIPTS USED

### BallMovement.cs

**Purpose:** Controls player ball movement

**Key Features:**
- Handles WASD and Arrow Key input
- Applies force to Rigidbody for physics-based movement
- Implements speed limiting for balance
- Smooth acceleration/deceleration

**Inspector Settings:**
- Move Force: 10
- Max Speed: 15
- Ground Drag: 0.5

**Attached To:** PlayerBall (Sphere GameObject)

---

### WinZone.cs

**Purpose:** Detects finish zone collision and triggers win

**Key Features:**
- OnTriggerEnter detection
- Win UI panel display
- Player freeze on win
- Console logging

**Attached To:** FinishZone (Trigger Cube)

---

### UIManager.cs

**Purpose:** Manages UI elements and interactions

**Key Features:**
- Instruction text display
- Win screen management
- Button event handling
- Scene restart and quit functions

**Attached To:** UIManager (Empty GameObject)

---

## 7. SCENE HIERARCHY EXPLANATION

```
Scene Hierarchy:
├── Main Camera
│   └── Positioned for top-down isometric view
├── Directional Light
│   └── Main light source simulating sunlight
├── Point Light
│   └── Secondary light for depth
├── Ground
│   └── Plane with grass texture
├── PlayerBall
│   ├── Sphere geometry
│   ├── Rigidbody (physics)
│   ├── Sphere Collider
│   ├── BallMovement.cs script
│   └── Tag: "Player"
├── MazeWalls
│   ├── Wall1 (Cube)
│   ├── Wall2 (Cube)
│   ├── Wall3 (Cube)
│   └── Wall4 (Cube)
├── FinishZone
│   ├── Cube (trigger collider)
│   ├── Box Collider (Is Trigger: ON)
│   ├── WinZone.cs script
│   └── Green material
├── ImportedTree
│   └── 3D model (FBX imported)
├── UIManager
│   ├── UIManager.cs script
│   └── References to UI elements
└── Canvas
    ├── InstructionText
    ├── WinPanel
    │   ├── WinText
    │   ├── RestartButton
    │   └── QuitButton
```

---

## 8. GAME MECHANICS EXPLAINED

### Movement System:

**Input Processing:**
- W/Up Arrow = Forward movement
- S/Down Arrow = Backward movement
- A/Left Arrow = Left movement
- D/Right Arrow = Right movement

**Physics Implementation:**
- Input converted to world-space direction
- Force applied to Rigidbody using AddForce()
- Natural momentum and deceleration

**Speed Limiting:**
- Velocity monitored each frame
- Clamped to max speed for balance
- Prevents infinite acceleration

### Collision System:

**Wall Collision:**
- Rigidbody colliders block movement
- "Is Trigger" = OFF (physical barrier)
- Natural physics response (bouncing optional)

**Finish Zone:**
- Box collider with "Is Trigger" = ON
- OnTriggerEnter detection
- Checks for "Player" tag
- Triggers win condition

### Win Condition:

1. Ball enters trigger zone
2. WinZone.cs detects collision
3. hasWon flag set to prevent repeat
4. UI panel activated
5. Player Rigidbody frozen
6. Win message displayed

---

## 9. CAMERA AND LIGHTING SETUP

### Camera Configuration:

```
Transform:
  Position: (0, 8, -5)
  Rotation: (50, 0, 0)
  Scale: (1, 1, 1)

Projection: Perspective
Field of View: 60°
```

**Rationale:** Top-down isometric view provides clear visibility of maze while maintaining 3D perspective

### Directional Light:

```
Type: Directional
Position: (5, 10, 5)
Rotation: (50, -30, 0)
Color: White
Intensity: 1.0
Shadow Type: Soft Shadows
```

**Purpose:** Simulates sunlight, creates realistic shadows

### Point Light:

```
Type: Point
Position: (5, 5, 5)
Range: 15
Color: Light Blue (optional)
Intensity: 1.5
Shadow Type: Soft Shadows
```

**Purpose:** Secondary illumination for depth and atmosphere

---

## 10. TEXTURE AND MATERIAL SETUP

### Ground Material:

**Texture:** Grass texture (2048x2048 resolution)
**Source:** [Where you found it - Poly Haven/Sketchfab/etc.]

**Material Settings:**
- Shader: Standard
- Albedo: Grass texture
- Metallic: 0
- Smoothness: 0.5
- Tiling: (4, 4)

**Application:** Applied to Ground plane via Mesh Renderer

### Finish Zone Material:

**Color:** Bright green (#00FF00 or similar)
**Purpose:** Visual distinction as goal

---

## 11. PHYSICS CONFIGURATION

### Player Ball Rigidbody:

```
Mass: 1 kg
Drag: 0.5
Angular Drag: 0.5
Use Gravity: Yes
Collision Detection: Continuous
Constraints: Rotation Z frozen (optional)
```

**Rationale:** Realistic physics feel while maintaining control

### Collider Types:

| GameObject | Collider | Is Trigger | Purpose |
|------------|----------|-----------|---------|
| PlayerBall | Sphere | No | Physical collision |
| Ground | Box | No | Physical surface |
| Walls | Box | No | Physical barriers |
| FinishZone | Box | Yes | Trigger detection |

---

## 12. SCREENSHOTS GUIDE

### Required Screenshots for Assignment:

1. **Full Scene View**
   - Show entire maze from above
   - Includes all walls, finish zone
   - Shows lighting and textures

2. **Game View**
   - First-person perspective during gameplay
   - Ball moving through maze
   - Camera view from game

3. **Hierarchy Panel**
   - Full scene hierarchy
   - Shows all GameObjects
   - Shows parent-child relationships

4. **Inspector - PlayerBall**
   - BallMovement.cs settings
   - Rigidbody configuration
   - Collider setup

5. **Inspector - FinishZone**
   - WinZone.cs script
   - Box Collider with "Is Trigger"

6. **Texture Application**
   - Close-up of textured floor
   - Shows material quality

7. **Imported Object**
   - 3D model in scene
   - Shows successful import and placement

8. **Lighting Setup**
   - Scene showing directional light
   - Point light effects

9. **UI/Win Screen**
   - Screenshot of "YOU WIN" message
   - Restart and Quit buttons

10. **Code Screenshots**
    - BallMovement.cs full script
    - WinZone.cs full script
    - UIManager.cs full script

---

## 13. COMPILATION AND TESTING

### Compilation Process:

1. All scripts placed in Assets/Scripts
2. Unity Editor automatically detects C# files
3. Compilation occurs on file save
4. No compilation errors in Console

### Testing Results:

| Feature | Test Result |
|---------|------------|
| Movement | ✓ Ball moves with WASD/Arrows |
| Speed limiting | ✓ Ball doesn't accelerate infinitely |
| Wall collision | ✓ Walls block movement |
| Finish detection | ✓ Win triggers when entering finish zone |
| Win display | ✓ "YOU WIN" appears correctly |
| Restart button | ✓ Scene reloads properly |
| Overall gameplay | ✓ Game is playable and functional |

---

## 14. CHALLENGES AND SOLUTIONS

### Challenge 1: Ball Physics Feel

**Problem:** Movement felt too slidey initially
**Solution:** Adjusted drag and move force values for better control

### Challenge 2: Finish Zone Detection

**Problem:** Trigger zone wasn't working
**Solution:** Ensured "Is Trigger" was enabled and "Player" tag was assigned

### Challenge 3: Camera Clipping

**Problem:** Camera was too close to objects
**Solution:** Positioned camera at (0, 8, -5) with proper rotation

### Challenge 4: Texture Import

**Problem:** Texture appeared black initially
**Solution:** Checked material shader and albedo assignment

---

## 15. FUTURE IMPROVEMENTS (Optional)

### Possible Enhancements:

- Multiple difficulty levels with more complex mazes
- Timer for speedrun challenges
- Sound effects for movement and win
- Particle effects on collision
- Score system
- Level progression
- Camera follow script
- UI sound feedback

---

## 16. CONCLUSION

### Project Summary:

Ball Maze Escape successfully demonstrates core Unity game development concepts including:
- 3D geometry and scene composition
- Physics-based character movement
- Collision and trigger detection
- UI implementation
- Material and texture application
- Lighting techniques
- C# scripting fundamentals

### Learning Outcomes:

This project provided practical experience with:
- Unity Editor workflow
- Scene hierarchy organization
- Rigidbody physics system
- Collision detection
- UI canvas system
- C# MonoBehaviour scripting
- Visual Studio integration

### Final Assessment:

The game is **fully functional**, **bug-free**, and meets all assignment requirements. The code is clean, well-organized, and suitable for a beginner-level assignment.

---

## 17. APPENDIX: KEY CONCEPTS

### Rigidbody Physics:
Simulates realistic motion and collisions using unity's physics engine

### Trigger Collider:
Special collider that detects overlap without physical collision

### Inspector:
Panel where you configure component properties without code

### Hierarchy:
Tree structure showing all GameObjects and their relationships

### Material:
Defines visual appearance using shaders and textures

### Tag:
Label used to identify GameObjects for scripting

### Scene:
Container for all GameObjects, lights, and cameras

---

## SUBMISSION CHECKLIST

- [ ] All scripts are functional and error-free
- [ ] Game is fully playable
- [ ] All required features implemented
- [ ] Screenshots captured and included
- [ ] Documentation is complete
- [ ] Hierarchy is organized
- [ ] Physics configured correctly
- [ ] UI displays properly
- [ ] Project file saved and ready

---

**End of Documentation**

*Note: Replace all [brackets] with actual information. Add/modify sections as needed for your specific assignment requirements.*
