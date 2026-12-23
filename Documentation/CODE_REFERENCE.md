# CODE REFERENCE & EXPLANATIONS

## BallMovement.cs - DETAILED BREAKDOWN

### Complete Code Structure:

```csharp
using UnityEngine;

/// Namespace: UnityEngine - gives access to Unity API
/// Comment: /// - creates documentation
```

### Breakdown by Section:

#### Header Comments:
```csharp
/// <summary>
/// BallMovement.cs
/// 
/// Controls the rolling ball physics movement.
/// Handles keyboard input (WASD and Arrow Keys) and applies force to the Rigidbody.
/// 
/// ATTACH THIS SCRIPT TO: PlayerBall (Sphere GameObject)
/// </summary>
```
**Explains:** What this script does and where to attach it

#### Class Declaration:
```csharp
public class BallMovement : MonoBehaviour
```
- `public` - Can be accessed from other scripts
- `class` - Defines the script type
- `: MonoBehaviour` - Inherits from MonoBehaviour (required for all game scripts)

#### Serialized Fields:
```csharp
[Header("Movement Settings")]
[SerializeField] private float moveForce = 10f;
[SerializeField] private float maxSpeed = 15f;
[SerializeField] private float groundDrag = 0.5f;
```
- `[Header("...")]` - Creates section in Inspector
- `[SerializeField]` - Makes private variable visible in Inspector
- `float` - Decimal number variable
- `= 10f` - Default value

**In Inspector, you can change:**
- Move Force: 10
- Max Speed: 15
- Ground Drag: 0.5

#### Rigidbody Reference:
```csharp
private Rigidbody rb;
```
- Stores reference to the Rigidbody component
- `private` - Only this script can access it

#### Start() Method:
```csharp
void Start()
{
    rb = GetComponent<Rigidbody>();
    rb.drag = groundDrag;
}
```
- Called once when game starts
- `GetComponent<Rigidbody>()` - Finds Rigidbody on this GameObject
- Assigns custom drag value for smoother movement

#### FixedUpdate() Method:
```csharp
void FixedUpdate()
{
    HandleMovement();
    LimitSpeed();
}
```
- Called every physics frame (50-60 times per second)
- Executes movement and speed checking every frame

#### HandleMovement() Method:
```csharp
void HandleMovement()
{
    // Get input from keyboard
    float horizontalInput = 0f;
    float verticalInput = 0f;

    // Check for W/A/S/D keys
    if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        verticalInput = 1f;
```

**How it works:**
1. Initialize input values to 0
2. Check if W or Up Arrow is pressed
3. If yes, set verticalInput to 1 (move forward)
4. Similar for other directions
5. Create direction vector
6. Apply force if input exists

**Input System:**
- `Input.GetKey()` - Returns true while key is held
- Different from GetKeyDown (only first frame)
- Different from GetKeyUp (only when released)

#### LimitSpeed() Method:
```csharp
void LimitSpeed()
{
    Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

    if (flatVel.magnitude > maxSpeed)
    {
        Vector3 limitedVel = flatVel.normalized * maxSpeed;
        rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
    }
}
```

**Why needed:**
- Prevents ball from accelerating infinitely
- `flatVel` ignores vertical velocity (Y)
- `magnitude` calculates total speed
- `normalized` gets direction without speed
- Keeps vertical (falling) intact

---

## WinZone.cs - DETAILED BREAKDOWN

### Key Concept: Trigger Collider

**Trigger vs Normal Collider:**
| Property | Trigger | Normal |
|----------|---------|--------|
| Is Trigger | ON | OFF |
| Physical blocking | No | Yes |
| Callback | OnTriggerEnter | OnCollisionEnter |
| Use case | Zones, detectors | Obstacles, ground |

### OnTriggerEnter() Callback:

```csharp
void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player") && !hasWon)
    {
        hasWon = true;
        // ... rest of code
    }
}
```

**How it works:**
1. `OnTriggerEnter` - Automatically called when something enters trigger
2. `other` - The collider that entered
3. `CompareTag("Player")` - Checks if it's tagged "Player"
4. `!hasWon` - Ensures win only triggers once
5. If both true, run win code

### Why hasWon Flag?

```csharp
private bool hasWon = false;

if (other.CompareTag("Player") && !hasWon)
{
    hasWon = true;
    // Win only happens once
}
```

**Purpose:**
- Prevents multiple win triggers
- Stops duplicate UI displays
- One win per game session

---

## UIManager.cs - DETAILED BREAKDOWN

### Button Connection:

```csharp
if (restartButton != null)
{
    restartButton.onClick.AddListener(RestartGame);
}
```

**How it works:**
1. Find restart button in Inspector
2. `!= null` - Check button was assigned
3. `onClick.AddListener()` - Subscribe to button click
4. `RestartGame` - Function to call when clicked

### Scene Reload:

```csharp
void RestartGame()
{
    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
}
```

**What happens:**
1. Gets current scene name
2. Reloads that scene
3. Resets all GameObjects
4. Restarts game from beginning

---

## INSPECTOR FIELD GUIDE

### BallMovement.cs Inspector Fields:

```
[Header("Movement Settings")]
┌─────────────────────────────────┐
│ Move Force: 10                  │ ← How hard to push
│ Max Speed: 15                   │ ← Speed limit
│ Ground Drag: 0.5                │ ← Friction amount
└─────────────────────────────────┘
```

**Adjusting These Values:**

**Increase Move Force (e.g., 15):**
- Ball accelerates faster
- Feels more responsive
- Harder to control precisely

**Decrease Move Force (e.g., 5):**
- Ball accelerates slower
- Takes longer to reach speed
- More precise control

**Increase Max Speed (e.g., 20):**
- Ball can go faster overall
- Game becomes harder
- Increased difficulty

**Decrease Max Speed (e.g., 10):**
- Ball max speed slower
- Game easier to manage
- Reduced difficulty

**Increase Ground Drag (e.g., 1.0):**
- Ball stops faster
- Less sliding
- More "grippy" feel

**Decrease Ground Drag (e.g., 0.1):**
- Ball keeps momentum
- More sliding
- More "icy" feel

### Rigidbody Inspector Fields:

```
Mass: 1                           ← Weight (kg)
Drag: 0.5                         ← Air resistance
Angular Drag: 0.5                 ← Rotation resistance
Use Gravity: ✓                    ← Falls down
Is Kinematic: (unchecked)         ← Physics enabled
Collision Detection: Continuous   ← Prevents tunneling
```

### Collider Inspector Fields:

```
Box Collider / Sphere Collider
├─ Size: (1, 1, 1)               ← Physical size
├─ Center: (0, 0, 0)             ← Pivot point
├─ Material: (Physics Material)   ← Friction settings
└─ Is Trigger: (checked/unchecked)
   ├─ Checked (✓)   = No physical collision
   └─ Unchecked ( ) = Physical collision
```

---

## COMMON MODIFICATIONS

### Make Ball Move Faster:

**Option 1: Increase Move Force**
```csharp
[SerializeField] private float moveForce = 15f;  // Was 10f
```

**Option 2: Increase Max Speed**
```csharp
[SerializeField] private float maxSpeed = 20f;   // Was 15f
```

**Option 3: In Inspector**
- Select PlayerBall
- In BallMovement component
- Change Move Force to 15
- Change Max Speed to 20

### Make Ball Stop Quicker:

**Increase Drag Values**
```csharp
[SerializeField] private float groundDrag = 1.0f;  // Was 0.5f
```

### Add Walls Programmatically:

```csharp
// This code creates a wall at runtime
GameObject wall = new GameObject("Wall");
BoxCollider collider = wall.AddComponent<BoxCollider>();
wall.transform.position = new Vector3(3, 0.5f, 0);
wall.transform.localScale = new Vector3(0.5f, 1, 2);
```

But easier to create manually in Editor!

---

## VECTOR3 BASICS

### Creating Vectors:

```csharp
Vector3 position = new Vector3(0, 1, 5);
                                X  Y  Z

// Common vectors:
Vector3.zero      = (0, 0, 0)
Vector3.one       = (1, 1, 1)
Vector3.up        = (0, 1, 0)
Vector3.right     = (1, 0, 0)
Vector3.forward   = (0, 0, 1)
```

### Vector Operations:

```csharp
Vector3 a = new Vector3(1, 2, 3);
Vector3 b = new Vector3(4, 5, 6);

Vector3 c = a + b;              // (5, 7, 9)
Vector3 d = a - b;              // (-3, -3, -3)
Vector3 e = a * 2;              // (2, 4, 6)

float magnitude = a.magnitude;  // Length of vector
Vector3 normalized = a.normalized;  // Direction only
```

### Using Normalized:

```csharp
Vector3 direction = moveDirection.normalized;
// Takes any direction and makes it unit length
// Useful for: applying consistent force in any direction

// Example:
// (10, 0, 10) → normalized → (0.707, 0, 0.707)
// Always length 1, direction preserved
```

---

## PHYSICS FORMULAS USED

### Force Application:

```
F = m × a

In code:
rb.AddForce(direction * moveForce, ForceMode.Force);
// direction: normalized vector (1 unit)
// moveForce: 10 (force magnitude)
// Result: 10 Newtons of force applied
```

### Speed Limiting:

```
Speed = √(Vx² + Vy² + Vz²)

In code:
flatVel.magnitude
// Calculates total speed from velocity components
// Used to check if speed exceeds maxSpeed
```

### Drag Effect:

```
Drag reduces velocity each frame
Higher drag = faster velocity reduction
Lower drag = more momentum retention
```

---

## DEBUGGING TECHNIQUES

### Using Debug.Log():

```csharp
void Start()
{
    Debug.Log("Game started!");
    Debug.Log("Ball position: " + transform.position);
    Debug.Log("Rigidbody mass: " + rb.mass);
}
```

**How to view:**
1. Press Play in Unity
2. Window → General → Console
3. See all Debug.Log messages

### Checking Values:

```csharp
void HandleMovement()
{
    Debug.Log("Horizontal: " + horizontalInput);
    Debug.Log("Vertical: " + verticalInput);
}
```

**Output in Console each frame:**
```
Horizontal: 1
Vertical: 0
Horizontal: 1
Vertical: 1
```

### Conditional Debugging:

```csharp
if (hasWon)
{
    Debug.Log("Player won at time: " + Time.time);
    Debug.Log("Player position: " + transform.position);
}
```

---

## PHYSICS TESTING CHECKLIST

### After Setting Up Physics:

- [ ] Ball sits on ground (doesn't fall)
- [ ] Ball moves smoothly with input
- [ ] Ball stops gradually (drag working)
- [ ] Ball doesn't go too fast
- [ ] Ball bounces off walls naturally
- [ ] Ball can reach all maze areas
- [ ] Win zone detects correctly
- [ ] No weird clipping or tunneling

---

## REFERENCE DOCUMENTATION LINKS

### Built-in Unity Classes Used:

**MonoBehaviour:**
- docs.unity3d.com/ScriptReference/MonoBehaviour.html

**Rigidbody:**
- docs.unity3d.com/ScriptReference/Rigidbody.html

**Input:**
- docs.unity3d.com/ScriptReference/Input.html

**Collider (Box/Sphere):**
- docs.unity3d.com/ScriptReference/Collider.html

**Physics:**
- docs.unity3d.com/ScriptReference/Physics.html

**SceneManager:**
- docs.unity3d.com/ScriptReference/SceneManagement.SceneManager.html

---

## OPTIMIZATION NOTES

### Performance Considerations:

**BallMovement.cs:**
- FixedUpdate is efficient for physics
- Input checking is minimal
- Vector calculations are fast

**WinZone.cs:**
- OnTriggerEnter only called when entering
- Flag prevents repeated checks
- Efficient collision detection

**UIManager.cs:**
- Button listeners set in Start
- Only runs when button clicked
- No continuous checking

**For Beginners:** Don't worry about optimization yet!

---

**This reference guide explains every concept used in the scripts.**
**Refer back to these explanations when you have questions.**
