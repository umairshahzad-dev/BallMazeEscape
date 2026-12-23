# BALL MAZE ESCAPE - Complete Project Guide

## PROJECT OVERVIEW

**Ball Maze Escape** is a beginner-level 3D Unity game designed as a university assignment. It demonstrates core game development concepts while remaining simple enough for beginners.

### Game Summary:
- **Type:** 3D Maze Puzzle Game
- **Platform:** Windows (playable in Unity Editor)
- **Engine:** Unity 2022.3 LTS+
- **Programming Language:** C#
- **Difficulty:** Beginner Level
- **Duration:** 2-3 hours to complete

---

## QUICK START (Choose One)

### Option A: Follow Step-by-Step (Recommended)
1. Read: `SetupGuides/00_QUICK_START.md` (5 minutes overview)
2. Read: `SetupGuides/01_COMPLETE_SETUP_GUIDE.md` (detailed setup)
3. Follow all steps carefully
4. Test each section before moving on

### Option B: Follow Detailed Guides
1. `01_COMPLETE_SETUP_GUIDE.md` - Full scene setup
2. `02_CAMERA_LIGHTING_SETTINGS.md` - Camera and lights
3. `03_TEXTURE_MATERIAL_SETUP.md` - Textures and materials
4. `04_IMPORTED_OBJECT_GUIDE.md` - 3D model import
5. `05_SCRIPT_ATTACHMENT_GUIDE.md` - Script configuration
6. `06_VISUAL_STUDIO_GUIDE.md` - Editor and scripting

### Option C: Copy Files Directly
If you have experience with Unity:
1. Copy Scripts folder to Assets/Scripts
2. Copy all scripts into your project
3. Follow `01_COMPLETE_SETUP_GUIDE.md` step 2-10
4. Attach scripts and configure

---

## WHAT YOU'LL CREATE

### Game Features:
✓ 3D playable ball character
✓ Small maze with walls
✓ Physics-based movement (smooth, natural)
✓ Win zone detection
✓ Textured floor with grass
✓ Professional lighting setup
✓ Imported 3D model
✓ Simple UI with win screen

### Learning Outcomes:
✓ Unity Editor fundamentals
✓ Scene hierarchy organization
✓ 3D geometry and transforms
✓ Physics and Rigidbody
✓ Collision detection
✓ C# scripting basics
✓ Material and texture application
✓ Lighting techniques
✓ UI canvas and text

---

## FOLDER STRUCTURE

```
BallMazeEscape_ProjectGuide/
│
├── Scripts/                          (Ready-to-use C# scripts)
│   ├── BallMovement.cs              (Ball physics and control)
│   ├── WinZone.cs                   (Win detection)
│   └── UIManager.cs                 (UI management)
│
├── SetupGuides/                     (Step-by-step instructions)
│   ├── 00_QUICK_START.md            (5-minute overview)
│   ├── 01_COMPLETE_SETUP_GUIDE.md   (Full detailed setup)
│   ├── 02_CAMERA_LIGHTING_SETTINGS.md
│   ├── 03_TEXTURE_MATERIAL_SETUP.md
│   ├── 04_IMPORTED_OBJECT_GUIDE.md
│   ├── 05_SCRIPT_ATTACHMENT_GUIDE.md
│   └── 06_VISUAL_STUDIO_GUIDE.md
│
└── Documentation/                   (Assignment documentation)
    └── ASSIGNMENT_TEMPLATE.md       (Complete assignment template)
```

---

## REQUIREMENTS CHECK

### Software Requirements:
- ✓ Unity 2022.3 LTS or newer
- ✓ Visual Studio Code or Visual Studio 2022
- ✓ Windows 10 or Windows 11
- ✓ At least 4GB RAM
- ✓ 5GB free disk space

### University Assignment Requirements:
✓ Game runs without errors
✓ Ball can move and be controlled
✓ Physics-based movement
✓ Maze with walls that block player
✓ Finish zone that triggers win
✓ At least one texture applied
✓ Directional light
✓ Point light
✓ At least one imported external 3D object
✓ C# scripts properly organized
✓ Complete documentation

---

## SCRIPTS PROVIDED

### BallMovement.cs
**Purpose:** Controls the player's rolling ball
**Attached to:** PlayerBall (Sphere GameObject)
**Controls:** WASD and Arrow Keys
**Features:**
- Smooth physics-based movement
- Speed limiting for gameplay balance
- Responsive keyboard input
- Works with Rigidbody component

### WinZone.cs
**Purpose:** Detects when player reaches the finish
**Attached to:** FinishZone (Trigger Collider)
**Features:**
- Trigger collision detection
- Win UI display
- Player freeze on victory
- Scene restart capability

### UIManager.cs
**Purpose:** Manages all UI elements
**Attached to:** UIManager (Empty GameObject)
**Features:**
- Instruction text display
- Win screen management
- Button event handling
- Restart and quit functions

---

## SETUP TIME ESTIMATE

| Task | Time |
|------|------|
| Create new project | 2 min |
| Create scene geometry | 8 min |
| Configure physics | 5 min |
| Copy and attach scripts | 3 min |
| Create UI | 5 min |
| Initial testing | 3 min |
| Add texture | 5 min |
| Import 3D model | 5 min |
| Lighting adjustment | 3 min |
| Final testing and polish | 10 min |
| **Total** | **~49 minutes** |

---

## STEP-BY-STEP SUMMARY

### Phase 1: Project Creation (5 minutes)
1. Open Unity Hub
2. Create new 3D project named "BallMazeEscape"
3. Wait for initialization

### Phase 2: Scene Setup (15 minutes)
1. Create Ground, PlayerBall, FinishZone, Walls
2. Position Camera at (0, 8, -5)
3. Create Directional Light and Point Light
4. Set all positions and scales

### Phase 3: Physics Configuration (5 minutes)
1. Add Rigidbody to PlayerBall
2. Configure colliders
3. Add "Player" tag to PlayerBall

### Phase 4: Scripting (5 minutes)
1. Copy scripts to Assets/Scripts
2. Attach BallMovement to PlayerBall
3. Attach WinZone to FinishZone
4. Create UIManager and attach script

### Phase 5: UI Setup (5 minutes)
1. Create Canvas
2. Add instruction text
3. Add win panel with win text
4. Add restart/quit buttons

### Phase 6: Testing (5 minutes)
1. Press Play
2. Test movement
3. Test win detection
4. Test UI

### Phase 7: Enhancement (15 minutes)
1. Add grass texture to ground
2. Import 3D model (tree/barrel)
3. Fine-tune lighting
4. Adjust colors and materials

---

## COMMON ERRORS & SOLUTIONS

| Error | Solution |
|-------|----------|
| Ball falls through floor | Check Ground has non-trigger collider |
| Ball won't move | Check BallMovement attached and "Player" tag set |
| Can't reach finish | Check FinishZone has "Is Trigger" enabled |
| Win screen doesn't appear | Check WinZone script attached and UI properly connected |
| Texture is black | Check material Shader is "Standard" |
| Script won't compile | Check file is in Assets folder, wait for compilation |
| Camera clipping | Adjust camera position and rotation |
| Model invisible | Check scale values aren't 0 |

---

## GAMEPLAY WALKTHROUGH

### Game Start:
1. Ball is at starting position (0, 1.5, 0)
2. Instruction text visible: "Reach the Finish!"
3. Camera shows top-down isometric view
4. Lighting shows maze clearly

### Player Actions:
1. Press W, A, S, D or Arrow Keys
2. Ball rolls smoothly in that direction
3. Player navigates through maze
4. Walls block forward progress
5. Player steers around obstacles

### Win Condition:
1. Ball enters green FinishZone (5, 0.5, 5)
2. Collision detected by WinZone trigger
3. UI panel becomes visible
4. "YOU WIN!" text appears
5. Player can restart or quit

---

## ASSIGNMENT SUBMISSION GUIDE

### Files to Include:

**1. Project Folder** (.zip)
```
BallMazeEscape/
├── Assets/
│   ├── Scripts/
│   ├── Scenes/
│   ├── Materials/
│   ├── Textures/
│   └── Models/
├── ProjectSettings/
└── Packages/
```

**2. Screenshots** (10-15 images)
- Scene hierarchy
- Game view
- Inspector panels
- Code screenshots
- Win screen
- Texture application
- Lighting setup
- Imported object

**3. Documentation** (PDF/Word)
- Title page
- Objective
- Features implemented
- Scripts explanation
- Hierarchy structure
- Setup instructions
- Conclusion

---

## RESOURCES

### Learning Resources:
- [Unity Learn](https://learn.unity.com/) - Official tutorials
- [Unity Documentation](https://docs.unity3d.com/) - Complete reference
- [Microsoft C# Docs](https://docs.microsoft.com/en-us/dotnet/csharp/) - C# reference

### Asset Sources:
- [Poly Haven](https://polyhaven.com/) - Free textures and models
- [Sketchfab](https://sketchfab.com/) - Free 3D models
- [OpenGameArt](https://opengameart.org/) - Game assets
- [Unity Asset Store](https://assetstore.unity.com/) - Free assets

---

## TIPS FOR SUCCESS

### During Development:
1. **Save frequently** - Save scene and scripts often
2. **Test incrementally** - Test after each major change
3. **Use descriptive names** - Name GameObjects clearly
4. **Organize hierarchy** - Keep scene tidy
5. **Comment code** - Explain what code does
6. **Check console** - Look for errors and warnings

### For Assignment:
1. **Start early** - Don't rush at last minute
2. **Follow requirements** - Satisfy all assignment criteria
3. **Take screenshots** - Document your work
4. **Write clearly** - Explain your design choices
5. **Test thoroughly** - Ensure game works perfectly
6. **Polish UI** - Make win screen look professional

---

## TROUBLESHOOTING QUICK REFERENCE

**Q: Game won't start**
A: Check Console (Ctrl+Shift+C) for errors. Fix any red errors.

**Q: Ball moves too fast/slow**
A: Edit BallMovement.cs - adjust moveForce and maxSpeed values

**Q: Physics feel wrong**
A: Check Rigidbody settings. Try different drag values.

**Q: Texture doesn't apply**
A: Ensure texture is in Textures folder and material shader is "Standard"

**Q: Imported model doesn't show**
A: Check scale (not 0), check position, reimport file

**Q: UI won't display**
A: Check Canvas exists, check UI elements are children of Canvas

**Q: Scripts have errors**
A: Check all using statements at top, check class names match filenames

---

## NEXT STEPS AFTER COMPLETION

### Optional Enhancements:
- Add sound effects (rolling, win chime)
- Create multiple levels with increasing difficulty
- Add timer for speedrun mode
- Implement score system
- Add particle effects
- Create better UI with animations
- Add camera follow script
- Implement difficulty settings

### For Future Projects:
- Try more complex game mechanics
- Experiment with 3D modeling
- Learn advanced C# concepts
- Explore physics interactions
- Create AI enemies
- Implement multiplayer elements

---

## FAQ

### Q: Do I need to use these exact scripts?
A: No, you can write your own. These are provided as a starting point.

### Q: Can I make the game more complex?
A: Yes! This is the minimum. Feel free to add more features.

### Q: What if my textures look wrong?
A: Check the material shader, adjust tiling, try different textures.

### Q: How do I add more walls?
A: Create more Cube objects under MazeWalls parent. Adjust positions and scales.

### Q: Can I use different 3D models?
A: Yes, any FBX model works. Download from Sketchfab or Asset Store.

### Q: Is there a time limit for gameplay?
A: No, this game is open-ended. You can make it timer-based if you want.

### Q: Can I make the maze larger?
A: Yes, but keep it simple for a beginner assignment. Larger = harder to navigate.

### Q: What if I get stuck?
A: Check the specific setup guide for that feature. Check Console for errors.

---

## GRADING RUBRIC (Example)

| Criterion | Points | Notes |
|-----------|--------|-------|
| Game Functionality | 20 | Game runs, no errors |
| Ball Movement | 15 | Smooth, responsive controls |
| Physics Simulation | 15 | Realistic ball behavior |
| Collision Detection | 15 | Walls block, win detects |
| Textures & Materials | 10 | Grass texture applied |
| Lighting | 10 | Directional + Point lights |
| Imported Object | 10 | External model imported |
| Code Quality | 5 | Well-organized, documented |
| Documentation | 5 | Complete, clear writing |
| **Total** | **100** | - |

---

## PROJECT COMPLETION CHECKLIST

### Before Submission:
- [ ] All scripts compile without errors
- [ ] Game is fully playable
- [ ] Ball moves with WASD/Arrows
- [ ] Walls block movement
- [ ] Finish zone detection works
- [ ] Win screen appears
- [ ] Restart button works
- [ ] Grass texture applied to ground
- [ ] Directional light configured
- [ ] Point light configured
- [ ] 3D model imported and placed
- [ ] Camera positioned correctly
- [ ] UI displays properly
- [ ] Screenshots captured (10+ images)
- [ ] Documentation complete
- [ ] Project folder zipped
- [ ] All files ready to submit

---

## SUPPORT

### If You Need Help:
1. **Check the setup guides** - Most answers are there
2. **Search Console output** - Look for error messages
3. **Review the code comments** - Scripts have explanations
4. **Check asset requirements** - Make sure files are correct format
5. **Test incrementally** - Test after each change

### Common Resources:
- Unity Forum: forum.unity.com
- Stack Overflow: stackoverflow.com (tag: unity3d)
- Reddit: r/Unity3D
- Official Docs: docs.unity3d.com

---

## FINAL NOTES

This project is designed to be **beginner-friendly** while **meeting professional standards**. You can:
- Complete it in 1-2 hours for a basic version
- Spend 3-4 hours to add polish and enhancements
- Extend it further with additional features

The scripts are **well-commented** and **easy to modify**. You can change values in the Inspector without touching code.

**Good luck with your project! You've got this!**

---

**Last Updated:** May 20, 2026
**Version:** 1.0
**For:** University Game Development Assignments
**Difficulty:** Beginner Level
**Estimated Completion Time:** 2-3 hours
