# BALL MAZE ESCAPE - COMPLETE SETUP GUIDE

## STEP 1: CREATE NEW UNITY PROJECT

1. Open Unity Hub
2. Click "New Project"
3. Select "3D"
4. Name: "BallMazeEscape"
5. Create Project

---

## STEP 2: SCENE HIERARCHY SETUP

### Create the following GameObjects in this order:

#### 1. Create Main Camera (modify default)
- Keep the default Main Camera
- Position: (0, 8, -5)
- Rotation: (50, 0, 0)
- This gives a top-down isometric view

#### 2. Create Directional Light
- Right-click in Hierarchy → Light → Directional
- Name: "Directional Light"
- Position: (5, 10, 5)
- Rotation: (50, -30, 0)
- Color: White (already default)
- Intensity: 1.0

#### 3. Create Point Light
- Right-click in Hierarchy → Light → Point
- Name: "Point Light"
- Position: (5, 5, 5)
- Range: 15
- Intensity: 1.5
- Color: Light blue or yellow

#### 4. Create Ground (Floor)
- Right-click in Hierarchy → 3D Object → Plane
- Name: "Ground"
- Position: (0, 0, 0)
- Scale: (10, 1, 10)

#### 5. Create Player Ball
- Right-click in Hierarchy → 3D Object → Sphere
- Name: "PlayerBall"
- Position: (0, 1.5, 0)
- Scale: (1, 1, 1)
- Tag: "Player" (create new tag)

#### 6. Create Maze Walls
- Create empty GameObject: Name "MazeWalls"
- Create Cubes inside MazeWalls as walls:
  - Wall1: Position (3, 0.5, 0), Scale (0.5, 1, 2)
  - Wall2: Position (-3, 0.5, 0), Scale (0.5, 1, 2)
  - Wall3: Position (0, 0.5, 3), Scale (2, 1, 0.5)
  - Wall4: Position (0, 0.5, -3), Scale (2, 1, 0.5)

#### 7. Create Finish Zone
- Right-click in Hierarchy → 3D Object → Cube
- Name: "FinishZone"
- Position: (5, 0.5, 5)
- Scale: (1, 0.1, 1)
- Color: Green
- **Enable "Is Trigger" checkbox on Box Collider**

#### 8. Create Imported Object Container
- Right-click in Hierarchy → Create Empty
- Name: "ImportedTree"
- Position: (-5, 0, -5)

---

## STEP 3: CONFIGURE PLAYER BALL PHYSICS

### Select PlayerBall and configure:

**Rigidbody Component:**
- Mass: 1
- Drag: 0.5
- Angular Drag: 0.5
- Gravity: Enabled ✓
- Collision Detection: Continuous
- Constraints: Freeze Rotation Z (optional, prevents tipping)

**Sphere Collider:**
- Radius: 0.5 (default)
- Material: Bouncy (optional - create or use default)

---

## STEP 4: CONFIGURE FINISH ZONE

### Select FinishZone and configure:

**Box Collider:**
- **Enable "Is Trigger" checkbox** ✓
- Size: (1, 0.1, 1)

**Add Script:**
- Attach WinZone.cs script

---

## STEP 5: ADD SCRIPTS TO SCENE

### PlayerBall:
- Attach BallMovement.cs
- In Inspector:
  - Move Force: 10
  - Max Speed: 15
  - Ground Drag: 0.5

### FinishZone:
- Attach WinZone.cs
- Drag Canvas → WinPanel into the WinZone script (Win UI Panel field)

### UIManager (New Empty GameObject):
- Create empty GameObject: Name "UIManager"
- Attach UIManager.cs

---

## STEP 6: CREATE UI

### Create Canvas:
- Right-click in Hierarchy → UI → Panel
- This creates Canvas automatically

### In Canvas, create:

**1. Instruction Text:**
- Right-click Canvas → UI → Text
- Name: "InstructionText"
- Position: (0, 200, 0)
- Text: "Reach the Finish!\n\nControls: WASD or Arrow Keys"
- Font Size: 30
- Color: White

**2. Win Panel (Hidden initially):**
- Right-click Canvas → UI → Panel
- Name: "WinPanel"
- Color: Black with alpha 200 (semi-transparent)
- This panel will show when player wins

**3. Win Text:**
- Right-click WinPanel → UI → Text
- Name: "WinText"
- Text: "YOU WIN!\n\nCongratulations!"
- Font Size: 60
- Color: Gold/Yellow
- Alignment: Center

**4. Restart Button:**
- Right-click WinPanel → UI → Button
- Name: "RestartButton"
- Text: "RESTART"
- Position: (-100, -100, 0)

**5. Quit Button:**
- Right-click WinPanel → UI → Button
- Name: "QuitButton"
- Text: "QUIT"
- Position: (100, -100, 0)

---

## STEP 7: CONFIGURE TAGS

### For PlayerBall:
1. Select PlayerBall in Hierarchy
2. In Inspector, find Tag dropdown
3. Click "Add Tag"
4. Create tag: "Player"
5. Assign "Player" tag to PlayerBall

---

## STEP 8: IMPORT EXTERNAL 3D OBJECT

### Option 1: Free Models from Unity Asset Store
1. Window → Asset Store
2. Search "free tree" or "free barrel"
3. Import a model
4. Drag into scene under ImportedTree

### Option 2: Download from Sketchfab/Turbosquid
1. Download free FBX model
2. Right-click in Project Assets folder
3. Create "Models" folder
4. Drag FBX file into Models folder
5. Drag model from Assets into scene

### Position Imported Object:
- Position: (-5, 0, -5)
- Scale: Adjust as needed
- Rotation: Adjust for appearance

---

## STEP 9: APPLY TEXTURES

### Create Materials Folder:
1. In Project Assets, create "Materials" folder
2. Right-click → Material
3. Name: "GroundMaterial"

### Assign Grass Texture (Option A - Use Built-in):
1. Search online for free grass texture (PNG/JPG)
2. Download and save
3. Create "Textures" folder in Assets
4. Drag texture file into Textures folder
5. In GroundMaterial, set Albedo to your texture
6. Drag GroundMaterial onto Ground plane

### Assign Built-in White Material:
- If no texture available, select Ground
- In Material, set Color to light green

---

## STEP 10: PLAY AND TEST

1. Press Play (or Ctrl+P)
2. Test movement with WASD and Arrow Keys
3. Try to reach the green FinishZone
4. Win screen should appear
5. Click Restart to restart scene

---

## QUICK CHECKLIST

- [ ] Main Camera positioned (0, 8, -5)
- [ ] Directional Light created
- [ ] Point Light created
- [ ] Ground plane created and scaled
- [ ] PlayerBall created with Rigidbody and Sphere Collider
- [ ] PlayerBall tagged as "Player"
- [ ] Maze walls created
- [ ] FinishZone created and set as Trigger
- [ ] BallMovement.cs attached to PlayerBall
- [ ] WinZone.cs attached to FinishZone
- [ ] UIManager.cs created and attached
- [ ] Canvas and UI elements created
- [ ] Grass texture applied to Ground
- [ ] Imported 3D object placed in scene
- [ ] Test play and reach finish zone
- [ ] Win screen appears
- [ ] Restart button works

---

## TROUBLESHOOTING

**Ball falls through ground:**
- Check Ground has Box Collider (not Trigger)
- Check PlayerBall has Rigidbody with gravity enabled

**Ball doesn't move:**
- Check BallMovement.cs is attached to PlayerBall
- Check Move Force value is not 0
- Check keyboard input keys (W/A/S/D or Arrows)

**Win screen doesn't appear:**
- Check FinishZone has "Is Trigger" enabled
- Check PlayerBall has "Player" tag
- Check WinZone.cs is attached to FinishZone
- Check WinPanel is assigned in WinZone inspector

**Can't see imported object:**
- Check object is scaled correctly (might be too small/large)
- Check object position is visible on screen
- Check materials are applied

**Camera view is wrong:**
- Main Camera Position: (0, 8, -5)
- Main Camera Rotation: (50, 0, 0)
