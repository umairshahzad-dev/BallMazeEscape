# SCRIPT ATTACHMENT & SETUP GUIDE

## OVERVIEW

Scripts must be attached to specific GameObjects and configured in the Inspector.

---

## SCRIPT 1: BallMovement.cs

### Purpose:
Controls the player ball movement using keyboard input and physics.

### Attachment:
1. Select **PlayerBall** in Hierarchy
2. In Inspector, click "Add Component"
3. Search "BallMovement"
4. Click BallMovement.cs

### Inspector Settings:

Once attached, you'll see these fields:

```
Movement Settings
  Move Force: 10
  Max Speed: 15
  Ground Drag: 0.5
```

### What Each Setting Does:

- **Move Force (10)**: How much force is applied when moving
  - Higher = Faster acceleration
  - Lower = Slower response
  - Recommended: 8-15

- **Max Speed (15)**: Maximum ball velocity
  - Higher = Ball can go faster
  - Lower = Ball moves slower
  - Recommended: 10-20

- **Ground Drag (0.5)**: Air resistance/friction
  - Higher = Ball slows down faster
  - Lower = Ball keeps momentum
  - Recommended: 0.3-1.0

### Default Configuration (Beginner):
```
Move Force: 10
Max Speed: 15
Ground Drag: 0.5
```

This gives smooth, controllable movement good for beginners.

---

## SCRIPT 2: WinZone.cs

### Purpose:
Detects when player ball enters the finish zone and displays win message.

### Attachment:
1. Select **FinishZone** in Hierarchy
2. In Inspector, click "Add Component"
3. Search "WinZone"
4. Click WinZone.cs

### Inspector Settings:

```
Win Zone Settings
  Win UI Panel: (drag here)
```

### How to Configure:

1. Look for "Win UI Panel" field in Inspector
2. If there's no Canvas yet, create one:
   - Right-click in Hierarchy
   - UI → Panel
   - This creates Canvas

3. In the Canvas, create a Panel named "WinPanel"
   - Right-click Canvas
   - UI → Panel
   - Name it "WinPanel"

4. Drag "WinPanel" into the "Win UI Panel" field in WinZone script

### What This Does:
- When ball touches FinishZone, WinPanel appears
- Shows "YOU WIN" message
- Allows restart/quit

---

## SCRIPT 3: UIManager.cs

### Purpose:
Manages UI elements and button interactions.

### Attachment:
1. Create empty GameObject:
   - Right-click Hierarchy → Create Empty
   - Name: "UIManager"

2. Select UIManager
3. In Inspector, click "Add Component"
4. Search "UIManager"
5. Click UIManager.cs

### Inspector Settings:

```
UI References
  Instruction Text: (drag here)
  Win Text: (drag here)
  Win Panel: (drag here)
  Restart Button: (drag here)
  Quit Button: (drag here)
```

### How to Configure:

1. Create Canvas if not exists (see Script 2)

2. In Canvas, create text elements:
   - Right-click Canvas → UI → Text
   - Name: "InstructionText"
   - Text: "Reach the Finish!\n\nControls: WASD or Arrow Keys"

3. In WinPanel, create:
   - Text element: "WinText"
   - Text: "YOU WIN!"
   - Button: "RestartButton"
   - Button: "QuitButton"

4. Drag each element into UIManager fields:
   - Drag InstructionText into "Instruction Text" field
   - Drag WinText into "Win Text" field
   - Drag WinPanel into "Win Panel" field
   - Drag RestartButton into "Restart Button" field
   - Drag QuitButton into "Quit Button" field

---

## RIGIDBODY SETUP FOR PLAYERBALL

### Configure Physics:

1. Select **PlayerBall** in Hierarchy
2. Find "Rigidbody" component in Inspector
3. Set these values:

```
Rigidbody Settings:
  Mass: 1
  Drag: 0.5
  Angular Drag: 0.5
  Use Gravity: ON (✓)
  Is Kinematic: OFF
  Collision Detection: Continuous
  Constraints: Freeze Rotation Z (optional)
```

### What Each Setting Does:

- **Mass (1)**: Weight of ball
  - Higher = Heavier, harder to move
  - Lower = Lighter, easier to move

- **Drag (0.5)**: Air resistance
  - Prevents sliding
  - Feels more controllable

- **Angular Drag (0.5)**: Rotation resistance
  - Prevents spinning out
  - Makes movement feel natural

- **Use Gravity**: Must be ON for ball to fall

- **Collision Detection**: Continuous prevents tunneling through walls

- **Freeze Rotation Z**: Optional - prevents tipping

---

## SPHERE COLLIDER SETUP

### For PlayerBall:

1. Select **PlayerBall**
2. Find "Sphere Collider" component
3. Default values work fine:

```
Sphere Collider:
  Radius: 0.5
  Center: (0, 0, 0)
  Is Trigger: OFF
```

**Important:** "Is Trigger" must be OFF so ball can collide with walls.

---

## BOX COLLIDER SETUP FOR WALLS

### For Each Wall Cube:

1. Select wall cube
2. Find "Box Collider" component
3. Leave default values:

```
Box Collider:
  Size: (varies by wall)
  Center: (0, 0, 0)
  Is Trigger: OFF
```

**Important:** "Is Trigger" must be OFF so walls block the ball.

---

## FINISH ZONE COLLIDER SETUP

### Critical for Win Detection:

1. Select **FinishZone**
2. Find "Box Collider" component
3. **Enable "Is Trigger" checkbox** ✓

```
Box Collider (FinishZone):
  Size: (1, 0.1, 1)
  Center: (0, 0, 0)
  Is Trigger: ON (✓✓✓)
```

**Critical:** "Is Trigger" MUST be ON or win won't detect!

---

## TAG SETUP

### Create "Player" Tag:

1. Select **PlayerBall**
2. In Inspector, find "Tag" dropdown
3. Click dropdown
4. Select "Add Tag"
5. Create new tag: "Player"
6. Select PlayerBall again
7. Assign "Player" tag to it

This allows WinZone.cs to detect the ball.

---

## TESTING SCRIPT ATTACHMENT

### Quick Test:

1. Press Play (Ctrl+P)
2. Move ball with WASD/Arrows
3. Ball should move smoothly
4. Move to green FinishZone
5. "YOU WIN" should appear
6. Click Restart
7. Scene resets

### If Nothing Works:

- Check all scripts are attached
- Check all UI elements are assigned in Inspector
- Check PlayerBall has "Player" tag
- Check FinishZone has "Is Trigger" ON
- Check console for errors (Ctrl+Shift+C)

---

## SCRIPT FILES CHECKLIST

- [ ] BallMovement.cs attached to PlayerBall
- [ ] WinZone.cs attached to FinishZone
- [ ] UIManager.cs attached to UIManager GameObject
- [ ] All Inspector fields assigned correctly
- [ ] PlayerBall has "Player" tag
- [ ] Rigidbody configured on PlayerBall
- [ ] Colliders set correctly (Trigger vs Non-Trigger)
- [ ] Test play works without errors
