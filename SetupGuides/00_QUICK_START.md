# QUICK START GUIDE - Ball Maze Escape

## 5-MINUTE OVERVIEW

This guide covers the absolute essentials to get Ball Maze Escape running.

---

## PART 1: CREATE PROJECT (5 minutes)

1. **Open Unity Hub**
2. **New Project** → 3D → Create
3. **Name:** BallMazeEscape
4. **Wait for creation**

---

## PART 2: SETUP SCENE (10 minutes)

### Create GameObjects:

**Right-click Hierarchy, Create:**
- 3D Object → Plane (name: Ground)
- 3D Object → Sphere (name: PlayerBall)
- 3D Object → Cube (name: FinishZone)
- Light → Directional (default ok)
- Light → Point (default ok)

### Quick Setup Values:

| Object | Position | Scale |
|--------|----------|-------|
| Ground | (0, 0, 0) | (10, 1, 10) |
| PlayerBall | (0, 1.5, 0) | (1, 1, 1) |
| FinishZone | (5, 0.5, 5) | (1, 0.1, 1) |
| Camera | (0, 8, -5) | (1, 1, 1) |

### Configure PlayerBall:

1. Select PlayerBall
2. Add Component → Rigidbody
3. Settings: Default values OK
4. Add Component → Add Tag → "Player"

### Configure FinishZone:

1. Select FinishZone
2. In Inspector, find Box Collider
3. **Check "Is Trigger"** ✓

---

## PART 3: ADD SCRIPTS (5 minutes)

### Copy Script Files:

1. In Project, create "Scripts" folder
2. Copy these files into Scripts:
   - BallMovement.cs
   - WinZone.cs
   - UIManager.cs

### Attach Scripts:

**PlayerBall:**
- Add Component → BallMovement

**FinishZone:**
- Add Component → WinZone

**New Empty GameObject (name: UIManager):**
- Add Component → UIManager

---

## PART 4: CREATE UI (5 minutes)

### Create Canvas:
- Right-click Hierarchy
- UI → Panel
- This creates Canvas automatically

### Add Text to Canvas:
- Right-click Canvas → UI → Text
- Text content: "Reach the Finish!"
- Font Size: 30

### Add Win Panel:
- Right-click Canvas → UI → Panel
- Name: "WinPanel"

### In WinPanel, add:
- Right-click WinPanel → UI → Text
- Name: "WinText"
- Text: "YOU WIN!"

---

## PART 5: TEST (2 minutes)

1. **Press Play** (Ctrl+P)
2. **Move ball** with WASD or Arrow Keys
3. **Reach green FinishZone**
4. **"YOU WIN" should appear**
5. **Press Stop** (Ctrl+P again)

---

## MINIMAL WORKING VERSION

### Simplified Checklist:

- [ ] Ground plane created
- [ ] PlayerBall (sphere) created with Rigidbody
- [ ] FinishZone (cube) created with "Is Trigger" enabled
- [ ] Lights created (can use defaults)
- [ ] Camera adjusted to (0, 8, -5)
- [ ] Scripts copied and attached
- [ ] Canvas created with basic UI
- [ ] Tested and working

**This minimal setup is enough to pass! Everything else is enhancement.**

---

## NEXT: ADD DETAILS

Once basic game works, add:

1. **Texture:** Apply grass texture to ground
2. **Maze walls:** Add more cubes as barriers
3. **Imported model:** Add a tree/barrel
4. **Polish UI:** Make win screen prettier
5. **Documentation:** Take screenshots and write report

---

## COMMON ISSUES - QUICK FIXES

### Ball won't move:
- Check BallMovement attached to PlayerBall
- Check "Player" tag is assigned
- Check Rigidbody is not kinematic

### Can't see finish zone:
- Make sure it's positioned at (5, 0.5, 5)
- Check it's visible in Scene view
- Try changing color in material

### Win screen doesn't appear:
- Check FinishZone has "Is Trigger" ON
- Check WinZone script is attached
- Check Console for errors (Ctrl+Shift+C)

### Script won't compile:
- Check file is in Assets/Scripts
- Check filename matches class name
- Save and wait for compilation

---

## CONTROL SCHEME

```
W / Up Arrow    = Move forward
S / Down Arrow  = Move backward
A / Left Arrow  = Move left
D / Right Arrow = Move right
```

---

## SUCCESS CRITERIA

Your game succeeds when:

1. ✓ Ball moves smoothly with controls
2. ✓ Ball doesn't go through walls
3. ✓ Reaching finish zone shows "YOU WIN"
4. ✓ Restart button works
5. ✓ No console errors
6. ✓ Game runs for at least 5 minutes

---

## FILE STRUCTURE

After setup, your project should have:

```
Assets/
├── Scripts/
│   ├── BallMovement.cs
│   ├── WinZone.cs
│   └── UIManager.cs
├── Scenes/
│   └── SampleScene.unity
├── Materials/
└── Textures/
```

---

## ASSIGNMENT SUBMISSION

### Include in submission:

1. **Project file** (.zip of entire BallMazeEscape folder)
2. **Screenshots:**
   - Scene view with hierarchy
   - Game view during play
   - "YOU WIN" screen
   - Code screenshots (all 3 scripts)
3. **Documentation:**
   - Title page
   - Project description
   - Features list
   - Setup instructions
   - Conclusion

---

## RESOURCES

- **Unity Manual:** docs.unity3d.com
- **C# Docs:** docs.microsoft.com/en-us/dotnet/csharp/
- **Free 3D Models:** sketchfab.com, polyhaven.com
- **Free Textures:** poly-haven.com/textures

---

**You're ready to start! Good luck!**
