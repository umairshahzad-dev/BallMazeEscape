# CAMERA & LIGHTING SETUP

## CAMERA CONFIGURATION

### Main Camera Transform Values

```
Position:
  X: 0
  Y: 8
  Z: -5

Rotation:
  X: 50
  Y: 0
  Z: 0

Scale:
  X: 1
  Y: 1
  Z: 1

Field of View: 60 (default)
Near Clip Plane: 0.3
Far Clip Plane: 1000
```

### Why These Values?
- **Y: 8** - Height above maze for top-down view
- **Z: -5** - Back position to see into maze
- **Rotation X: 50°** - Tilted down to see maze from isometric angle
- Creates a 3D perspective while maintaining player control feel

### Alternative Camera Positions

**Pure Top-Down View:**
```
Position: (0, 15, 0)
Rotation: (90, 0, 0)
```

**Side View:**
```
Position: (10, 3, 0)
Rotation: (0, 0, 0)
```

**Close Third-Person:**
```
Position: (0, 3, -5)
Rotation: (20, 0, 0)
```

---

## DIRECTIONAL LIGHT SETUP

### Transform Values

```
Position:
  X: 5
  Y: 10
  Z: 5

Rotation:
  X: 50
  Y: -30
  Z: 0

Scale: 1, 1, 1
```

### Light Component Settings

```
Light Type: Directional
Color: White (255, 255, 255)
Intensity: 1.0
Shadow Type: Soft Shadows
Shadow Strength: 1.0
```

### Purpose
- Main light source for the scene
- Creates realistic shadows on maze walls and ground
- Simulates sunlight

---

## POINT LIGHT SETUP

### Transform Values

```
Position:
  X: 5
  Y: 5
  Z: 5

Scale: 1, 1, 1
```

### Light Component Settings

```
Light Type: Point
Color: Light Blue (150, 200, 255) or Light Yellow
Intensity: 1.5
Range: 15
Shadow Type: Soft Shadows
Shadow Strength: 0.8
```

### Purpose
- Secondary light source
- Adds depth and fills shadows
- Can use different color for artistic effect
- Helps light the maze interior

---

## LIGHTING COMBINATIONS

### Option 1: Realistic Daylight
- Directional Light: White, Intensity 1.5
- Point Light: Light Blue, Intensity 1.0
- Result: Natural outdoor appearance

### Option 2: Night Scene with Lantern
- Directional Light: Very dim white, Intensity 0.3
- Point Light: Warm yellow, Intensity 2.0
- Result: Night scene with light source

### Option 3: Bright and Clear
- Directional Light: White, Intensity 2.0
- Point Light: Very light color, Intensity 0.5
- Result: Well-lit, clear vision

### Option 4: Moody Atmosphere
- Directional Light: Slight blue tint, Intensity 1.0
- Point Light: Purple/Orange, Intensity 1.5
- Result: Interesting artistic look

---

## ADJUSTING LIGHTING

### If Scene is Too Dark:
1. Increase Directional Light Intensity to 1.5-2.0
2. Increase Point Light Intensity
3. Increase Point Light Range to 20+

### If Scene is Too Bright:
1. Decrease Directional Light Intensity to 0.5-0.7
2. Decrease Point Light Intensity
3. Adjust shadow strength

### If Shadows Look Wrong:
1. Check "Shadow Type" is set to Soft Shadows
2. Adjust Directional Light rotation
3. Move Point Light to different position

---

## CAMERA SCRIPT (Optional Advanced)

If you want smooth camera following (not required for assignment):

```csharp
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0, 8, -5);
    [SerializeField] private float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 desiredPosition = player.position + offset;
            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );
        }
    }
}
```

Attach to Main Camera and assign PlayerBall as target.

---

## TESTING LIGHTING

1. Press Play
2. Look at how shadows fall
3. Check if maze interior is visible
4. Verify ball is clearly visible
5. Adjust if needed and stop Play
6. Fine-tune light settings
