# COMPREHENSIVE TROUBLESHOOTING GUIDE

## SECTION 1: GENERAL ISSUES

### Problem: Project Won't Open

**Symptoms:**
- Unity Hub says "Missing"
- Can't open project
- Error dialog appears

**Solutions:**

1. **Re-import the project:**
   - Open Unity Hub
   - Click "Open" (folder icon)
   - Navigate to BallMazeEscape folder
   - Select and open

2. **Check Unity version compatibility:**
   - Project created in: 2022.3 LTS
   - Minimum version: 2022.0 LTS
   - If you have older version, upgrade Unity

3. **Repair installation:**
   - Uninstall and reinstall Unity
   - Use Unity Hub to install

### Problem: Scene Won't Load

**Symptoms:**
- Scene appears empty
- All objects missing
- Scene opens but nothing visible

**Solutions:**

1. **Check scene file exists:**
   - Assets → Scenes → Find "SampleScene" or your scene name
   - Should show in Project

2. **Reimport scene:**
   - Right-click scene file
   - Select "Reimport"
   - Wait for import to complete

3. **Reset main camera view:**
   - Select Main Camera in Hierarchy
   - Press "Frame Selected" (Shift+F)
   - Scene should come into view

4. **Check GameObjects hidden:**
   - Look in Hierarchy for eye icons
   - Click to unhide if grayed out

---

## SECTION 2: PHYSICS ISSUES

### Problem: Ball Falls Through Ground

**Symptoms:**
- Ball drops below maze
- Immediately falls out of world
- No collision with ground

**Possible Causes & Fixes:**

1. **Ground doesn't have collider:**
   - Select Ground in Hierarchy
   - Look for "Box Collider" component
   - Should exist and NOT be trigger
   - If missing: Add Component → Physics → Box Collider

2. **Ground collider set as trigger:**
   - Select Ground
   - Find Box Collider in Inspector
   - Uncheck "Is Trigger" ☐
   - Checkbox should be EMPTY

3. **PlayerBall is kinematic:**
   - Select PlayerBall
   - Find Rigidbody component
   - Check "Is Kinematic" - should be UNCHECKED ☐
   - Uncheck if checked

4. **PlayerBall position too low:**
   - Select PlayerBall
   - Check Position Y value: should be 1.5 or higher
   - If Y = 0, ball is inside ground
   - Change to Y = 1.5

5. **Ground scale wrong:**
   - Select Ground
   - Check Scale: Should be (10, 1, 10)
   - Not (0, 0, 0) or tiny values

**Quick Test:**
1. Press Play
2. Ball should rest on ground
3. Should NOT fall immediately
4. If it does, use fixes above

### Problem: Ball Won't Move

**Symptoms:**
- Press WASD/Arrows but nothing happens
- Ball stays in place
- No response to input

**Possible Causes & Fixes:**

1. **BallMovement script not attached:**
   - Select PlayerBall
   - Look in Inspector for "BallMovement" component
   - If missing: Add Component → BallMovement
   - Search "BallMovement" if not in list

2. **Script attached but values are 0:**
   - Select PlayerBall
   - Find "BallMovement" component
   - Check Move Force: should be 10 (not 0)
   - Check Max Speed: should be 15 (not 0)
   - Change if they're 0

3. **Rigidbody is kinematic:**
   - Select PlayerBall
   - Find "Rigidbody" component
   - Check "Is Kinematic" - should be UNCHECKED ☐
   - If checked, uncheck it

4. **Rigidbody missing:**
   - Select PlayerBall
   - Look for "Rigidbody" in Inspector
   - If missing: Add Component → Physics → Rigidbody

5. **Gravity disabled:**
   - Select PlayerBall
   - Find Rigidbody → "Use Gravity"
   - Should be CHECKED ✓
   - Check if unchecked

6. **Input not being detected:**
   - Check caps lock key isn't on
   - Ensure game window is focused
   - Try different keys

**Quick Test:**
1. Select PlayerBall
2. In Inspector, check:
   - ✓ BallMovement attached
   - ✓ Move Force = 10 (not 0)
   - ✓ Rigidbody exists
   - ✓ Is Kinematic = unchecked
   - ✓ Use Gravity = checked
3. Press Play and try movement

### Problem: Ball Moves Too Fast/Slow

**Symptoms:**
- Ball accelerates too quickly
- Ball is sluggish
- Can't control properly

**If Too Fast:**

1. Decrease Move Force:
   - Select PlayerBall
   - BallMovement component
   - Change Move Force from 10 to 5
   - Test, adjust if needed

2. Decrease Max Speed:
   - Same location
   - Change Max Speed from 15 to 10
   - Test, adjust if needed

3. Increase Ground Drag:
   - Same location
   - Change Ground Drag from 0.5 to 1.0
   - More drag = more friction

**If Too Slow:**

1. Increase Move Force:
   - Change Move Force from 10 to 15 or 20
   - Larger = faster

2. Increase Max Speed:
   - Change Max Speed from 15 to 20 or 25
   - Larger = faster

3. Decrease Ground Drag:
   - Change Ground Drag from 0.5 to 0.1 or 0.2
   - Less drag = more gliding

### Problem: Ball Slides/Won't Stop

**Symptoms:**
- Ball keeps sliding after release
- Can't make sharp turns
- Feels slippery like ice

**Solutions:**

1. **Increase Ground Drag:**
   - Select PlayerBall
   - BallMovement component
   - Increase Ground Drag: try 1.0 or 2.0
   - Higher = grippier

2. **Increase Rigidbody Drag:**
   - Select PlayerBall
   - Find Rigidbody component
   - Increase Drag: try 1.0 or 2.0
   - Higher = more resistance

3. **Create Friction Material:**
   - Right-click Assets → Create → Physics Material
   - Name: "BallMaterial"
   - Set Static Friction: 1.0
   - Set Dynamic Friction: 1.0
   - Drag onto PlayerBall Sphere Collider

---

## SECTION 3: COLLISION ISSUES

### Problem: Ball Goes Through Walls

**Symptoms:**
- Ball passes through maze walls
- Can reach finish without navigating maze
- Walls don't block movement

**Possible Causes & Fixes:**

1. **Wall colliders are triggers:**
   - Select each wall cube
   - Find Box Collider component
   - "Is Trigger" should be UNCHECKED ☐
   - Uncheck all walls if checked

2. **Wall colliders missing:**
   - Select wall
   - Look for Box Collider in Inspector
   - If missing: Add Component → Physics → Box Collider
   - Repeat for all walls

3. **Ball collision detection wrong:**
   - Select PlayerBall
   - Find Rigidbody → "Collision Detection"
   - Change to "Continuous"
   - Prevents ball clipping through

4. **Physics material too slippery:**
   - Select wall
   - Find Box Collider → Material
   - Should have physics material
   - If too slippery, increase friction

**Quick Test:**
1. Select PlayerBall
2. Move to ball toward wall
3. Ball should bounce/stop
4. If passes through, use fixes above

### Problem: Ball Bounces Strangely

**Symptoms:**
- Ball bounces unexpectedly
- Bouncing too much/too little
- Weird angles

**Solutions:**

1. **Adjust physics material:**
   - Create Physics Material (if no material)
   - Set Bounciness: 0.5 (half bounce)
   - Or set to 0 (no bounce)
   - Set Friction: 1.0

2. **Change ball mass:**
   - Select PlayerBall
   - Rigidbody → Mass
   - Try 1 (default) or 2 (heavier)
   - Heavier = less bounce

3. **Adjust angular drag:**
   - Select PlayerBall
   - Rigidbody → Angular Drag: try 1.0 or 2.0
   - Higher = less rotation

**For Beginner Game:**
Set Bounciness = 0 (no bouncing)

---

## SECTION 4: WIN CONDITION ISSUES

### Problem: Win Screen Doesn't Appear

**Symptoms:**
- Reach finish zone, nothing happens
- No "YOU WIN" message
- No error in console

**Possible Causes & Fixes:**

1. **WinZone script not attached:**
   - Select FinishZone
   - Look for "WinZone" component in Inspector
   - If missing: Add Component → WinZone
   - If not in list: search "WinZone"

2. **FinishZone doesn't have trigger collider:**
   - Select FinishZone
   - Find Box Collider component
   - "Is Trigger" should be CHECKED ✓
   - If unchecked, check it

3. **PlayerBall doesn't have "Player" tag:**
   - Select PlayerBall
   - Look at Tag dropdown in Inspector (top right)
   - Should show "Player"
   - If not, click dropdown → Add Tag "Player"
   - Then assign to PlayerBall

4. **WinPanel not assigned:**
   - Select FinishZone
   - Find WinZone script component
   - Look for "Win UI Panel" field
   - If empty or "None", drag WinPanel here
   - WinPanel should be in Canvas

5. **WinPanel doesn't exist:**
   - Check Canvas in Hierarchy
   - Look for "WinPanel" child
   - If missing: Right-click Canvas → UI → Panel
   - Name it "WinPanel"

6. **Ball doesn't reach finish zone:**
   - Check FinishZone position: (5, 0.5, 5)
   - Check it's not blocked by walls
   - Try moving closer and testing

**Quick Test:**
1. Select FinishZone
2. Verify: WinZone script attached
3. Verify: Is Trigger = checked ✓
4. Select PlayerBall
5. Verify: Tag = "Player"
6. Check Canvas → WinPanel exists
7. Press Play
8. Move ball to green FinishZone
9. Should trigger win

### Problem: Win Triggers Multiple Times

**Symptoms:**
- Win message appears many times
- Restart button doesn't work properly
- Game state is confused

**Solution:**

This is actually working as designed (flag prevents it), but if happening:

1. Check Console for multiple messages
2. Verify hasWon flag in WinZone.cs
3. Make sure script compiles without errors
4. Try Scene → New Scene, re-add all elements

---

## SECTION 5: SCRIPT & COMPILATION ISSUES

### Problem: Script Won't Compile

**Symptoms:**
- Red errors in Console
- Red text in VS Code
- Scripts don't appear in Add Component menu

**Possible Causes & Fixes:**

1. **Syntax error - missing semicolon:**
   ```csharp
   // Wrong:
   Vector3 pos = new Vector3(0, 1, 0)
   
   // Right:
   Vector3 pos = new Vector3(0, 1, 0);
   ```
   Solution: Add semicolon at end of line

2. **Missing using statement:**
   ```csharp
   // Wrong - no using statement
   rb.AddForce(move);
   
   // Right - has using statement
   using UnityEngine;
   ```
   Solution: Add `using UnityEngine;` at top

3. **Class name doesn't match filename:**
   ```
   File: BallMovement.cs
   Class: public class BallMovement
   
   Wrong: public class PlayerBall
   Right: public class BallMovement
   ```
   Solution: Make filename match class name

4. **Curly brackets don't match:**
   ```csharp
   // Wrong - missing closing }
   void Start()
   {
       Debug.Log("test");
   
   // Right - has closing }
   void Start()
   {
       Debug.Log("test");
   }
   ```
   Solution: Count opening { and closing } - should match

5. **Script not in Assets folder:**
   - Script must be in Assets → Scripts
   - Not on Desktop
   - Not in Documents
   Solution: Move to correct folder

**How to fix:**
1. Check Console for error message
2. Double-click error to go to line
3. Read error carefully
4. Fix the problem
5. Save (Ctrl+S)
6. Wait for recompilation (look for spinning icon)
7. Errors should disappear

### Problem: Scripts Don't Show in Add Component Menu

**Symptoms:**
- Can't find script when clicking Add Component
- Script exists but not available
- Search returns nothing

**Solutions:**

1. **Check script is in Assets/Scripts:**
   - Scripts must be in Assets folder
   - Create Scripts folder if missing
   - Move scripts into Scripts folder

2. **Verify script compiles:**
   - Check Console for errors
   - All errors must be fixed
   - Compilation must succeed

3. **Check class is public:**
   ```csharp
   // Wrong:
   class BallMovement : MonoBehaviour
   
   // Right:
   public class BallMovement : MonoBehaviour
   ```
   Solution: Add `public` before `class`

4. **Inherits from MonoBehaviour:**
   ```csharp
   // Wrong:
   public class BallMovement
   
   // Right:
   public class BallMovement : MonoBehaviour
   ```
   Solution: Add `: MonoBehaviour`

5. **Try reimporting:**
   - Right-click script → Reimport
   - Or: Assets → Reimport All Assets

---

## SECTION 6: TEXTURE & MATERIAL ISSUES

### Problem: Texture is Black/Purple

**Symptoms:**
- Ground shows black instead of grass
- Purple checkerboard pattern
- Material looks broken

**Possible Causes & Fixes:**

1. **Material shader is wrong:**
   - Select GroundMaterial in Project
   - Inspector → Shader dropdown
   - Select "Standard" (most common)
   - Black/purple goes away

2. **Texture not assigned to Albedo:**
   - Select material
   - Find "Albedo" section
   - Should show thumbnail of texture
   - If black, click circle next to it
   - Select your grass texture
   - Drag texture from Textures folder

3. **Texture file is missing:**
   - Check Assets → Textures folder
   - Texture file should be there
   - If missing, re-download and import

4. **Texture not imported as texture:**
   - Right-click texture file
   - Select "Reimport"
   - Or delete and re-drag into project

**Quick Fix:**
1. Select Ground in scene
2. In Inspector find Mesh Renderer
3. Look at Material - should have texture
4. If broken, try simple color:
   - Select GroundMaterial
   - Albedo section → Color box (not circle)
   - Choose green color
   - Test

### Problem: Texture Looks Blurry

**Symptoms:**
- Texture is pixelated/blocky
- Quality is poor
- Doesn't look professional

**Solutions:**

1. **Use higher resolution texture:**
   - Original: 1024x1024
   - Better: 2048x2048 or 4096x4096
   - Download higher res from Poly Haven

2. **Adjust tiling:**
   - Select GroundMaterial
   - Find Tiling property
   - Try smaller values: (2, 2) instead of (4, 4)
   - Fewer repeats = less pixelated

3. **Change texture filter:**
   - Select texture file in Project
   - Inspector → Filter Mode
   - Try "Trilinear" instead of "Bilinear"
   - Better for distant viewing

### Problem: Texture Doesn't Apply to Ground

**Symptoms:**
- Ground is white/gray
- Texture doesn't show
- Material looks disconnected

**Solutions:**

1. **Material not assigned to Ground:**
   - Select Ground
   - Mesh Renderer component
   - Check Materials section
   - Drag GroundMaterial here
   - Or click circle, select material

2. **Mesh Renderer component missing:**
   - Select Ground
   - Should have Mesh Renderer component
   - If missing: Add Component → Mesh Renderer

3. **Ground mesh corrupted:**
   - Delete Ground
   - Create new Plane: Right-click → 3D Object → Plane
   - Reassign material

---

## SECTION 7: CAMERA ISSUES

### Problem: Can't See the Maze

**Symptoms:**
- Game view is black/empty
- Nothing visible
- Can see in Scene but not Game view

**Solutions:**

1. **Camera not positioned correctly:**
   - Select Main Camera
   - Position: (0, 8, -5)
   - Rotation: (50, 0, 0)
   - Try these exact values

2. **Camera too close/inside object:**
   - Increase Y value: try (0, 15, -10)
   - Move back further

3. **Maze is outside camera view:**
   - Select any object in maze
   - Scroll and zoom in Game view
   - Or adjust camera position

4. **Camera clipping:**
   - Select Main Camera
   - Camera component
   - Near Clip Plane: 0.3 (default OK)
   - Far Clip Plane: 1000 (default OK)

**Quick Fix:**
1. Select Main Camera
2. Press Shift+F (Frame Selected)
3. Camera frames Ground
4. Adjust from there

### Problem: Camera View is Wrong Angle

**Symptoms:**
- Can't see maze properly
- Too high or too low
- Wrong perspective

**Solutions:**

Try these camera positions:

**Isometric View (Best for maze):**
```
Position: (0, 8, -5)
Rotation: (50, 0, 0)
```

**Top-Down View:**
```
Position: (0, 15, 0)
Rotation: (90, 0, 0)
```

**Third-Person Behind:**
```
Position: (0, 3, -5)
Rotation: (20, 0, 0)
```

**Side View:**
```
Position: (10, 3, 0)
Rotation: (0, 0, 0)
```

---

## SECTION 8: UI ISSUES

### Problem: UI Text Not Visible

**Symptoms:**
- No text on screen
- "Reach the Finish" missing
- Win screen won't show

**Possible Causes & Fixes:**

1. **Canvas doesn't exist:**
   - Check Hierarchy for "Canvas"
   - If missing: Right-click → UI → Panel
   - Creates Canvas automatically

2. **Text is outside Canvas:**
   - Expand Canvas in Hierarchy
   - Should have child text elements
   - If missing, create them:
     - Right-click Canvas → UI → Text

3. **Text color is same as background:**
   - Select text in Hierarchy
   - Find Text component
   - Color section → Click color box
   - Change to visible color (white, black, etc.)

4. **Font size is 0:**
   - Select text element
   - Text component → Font Size
   - Should be 30 or higher
   - Not 0

5. **Text is hidden off-screen:**
   - Select text
   - RectTransform component
   - Pos X: 0, Pos Y: 0
   - Adjust to center

### Problem: Buttons Don't Work

**Symptoms:**
- Click restart button, nothing happens
- Buttons are visible but unresponsive
- No click feedback

**Solutions:**

1. **Button not connected to script:**
   - Select button in Hierarchy
   - Find Button component in Inspector
   - On Click () list - should have entry
   - If empty, UIManager needs to connect
   - Make sure UIManager.cs attached to UIManager

2. **Button script not attached:**
   - Select UIManager in Hierarchy
   - Should have UIManager script
   - If missing: Add Component → UIManager

3. **EventSystem missing:**
   - Should be in Hierarchy automatically
   - If missing: Right-click → UI → Event System
   - Recreates event system

4. **Button reference not assigned:**
   - Select UIManager in Inspector
   - Find "Restart Button" field
   - If "None", drag button here from Hierarchy

---

## SECTION 9: PERFORMANCE ISSUES

### Problem: Game is Slow/Laggy

**Symptoms:**
- Low frame rate
- Stuttering
- Input lag

**Solutions:**

1. **Check frame rate:**
   - Game view → Add Stat bar
   - Look at "Frame: X ms"
   - Should be < 16ms for 60 FPS
   - > 16ms = lag

2. **Reduce complexity:**
   - Turn off shadows: Light → Shadow Type: None
   - Reduce point light range
   - Reduce texture resolution
   - Remove unnecessary effects

3. **Close other programs:**
   - Close browser, Discord, etc.
   - Frees up RAM and CPU
   - Improves performance

4. **Optimize physics:**
   - Physics settings mostly fine for small game
   - If very slow: Edit → Project Settings → Physics
   - Increase Default Solver Iterations (if high)

### Problem: Texture/Model Won't Load

**Symptoms:**
- Imported files missing
- Can't find assets
- Assets folder empty

**Solutions:**

1. **Check file is in correct folder:**
   - Textures: Assets → Textures
   - Models: Assets → Models
   - Scripts: Assets → Scripts

2. **Reimport files:**
   - Right-click file → Reimport
   - Or: Assets → Reimport All Assets

3. **Check file format:**
   - Textures: PNG, JPG, TGA
   - Models: FBX, OBJ, GLTF
   - Scripts: .cs only

---

## QUICK DIAGNOSIS FLOWCHART

```
Game won't start?
├─ Check Console for errors → Fix errors
├─ Check scripts compile → Verify syntax
└─ Check all GameObjects exist → Create missing

Ball doesn't move?
├─ BallMovement attached? → Attach if missing
├─ "Player" tag assigned? → Add tag
├─ Rigidbody exists? → Add if missing
└─ Move Force > 0? → Increase value

Can't reach finish?
├─ Finish zone visible? → Check position
├─ Walls blocking? → Navigate around
└─ Finish too high? → Lower to Y = 0.5

Win screen not showing?
├─ WinZone attached? → Attach script
├─ Is Trigger enabled? → Check box
├─ Player tag assigned? → Add tag
└─ WinPanel exists? → Create if missing

Texture is black?
├─ Material exists? → Create material
├─ Shader is Standard? → Set shader
├─ Texture assigned? → Assign to Albedo
└─ Material on ground? → Drag to renderer
```

---

**If you still have problems after using this guide, check:**
1. Console for error messages (most helpful!)
2. Inspector values match setup guide
3. All components are attached
4. Hierarchy is organized correctly
