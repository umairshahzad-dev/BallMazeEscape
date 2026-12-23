# VISUAL STUDIO INTEGRATION GUIDE

## OVERVIEW

Unity works with Visual Studio Code or Visual Studio to edit C# scripts.

---

## SETUP: VISUAL STUDIO CODE (RECOMMENDED FOR BEGINNERS)

### Install Required Extensions:

1. Open Visual Studio Code
2. Click Extensions icon (left sidebar)
3. Search and install:
   - **"C# Dev Kit"** by Microsoft
   - **"Debugger for Unity"** by Unity Technologies

### Configure Unity to Use VS Code:

1. In Unity, go to: **Edit → Preferences → External Tools**
2. Find "External Script Editor"
3. Select Visual Studio Code
4. Click "Regenerate project files"

### Now When You Edit Scripts:

1. Double-click any C# script in Project window
2. Visual Studio Code opens automatically
3. Write your code
4. Save (Ctrl+S)
5. Go back to Unity - it compiles automatically!

---

## SETUP: VISUAL STUDIO 2022 (FULL EDITION)

### First Time Setup:

1. Make sure Visual Studio is installed with C# development tools
2. In Unity: **Edit → Preferences → External Tools**
3. Find "External Script Editor"
4. Click folder icon and select: `C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe`
5. Click "Regenerate project files"

### Using Visual Studio with Unity:

1. Double-click C# script in Unity Project
2. Visual Studio opens
3. Write code with IntelliSense help
4. Save (Ctrl+S)
5. Go back to Unity - automatically compiles

---

## EDITING SCRIPTS IN VISUAL STUDIO CODE

### Open Script:

**From Unity:**
1. In Project window, find your script (e.g., BallMovement.cs)
2. Double-click it
3. VS Code opens

**From VS Code:**
1. Open the folder: Assets/Scripts
2. Files appear in explorer
3. Click to edit

### Write Code:

```csharp
// Example in BallMovement.cs

void HandleMovement()
{
    float horizontalInput = 0f;
    // VS Code shows IntelliSense help
    // Red squiggles = errors
    // Green = warnings
}
```

### IntelliSense (Auto-Complete):

Press **Ctrl+Space** to see suggestions:
```
Input.Get... → shows Input.GetKey, Input.GetAxis, etc.
Vector3. → shows all Vector3 methods
```

### Save and Compile:

1. Press **Ctrl+S** to save
2. Go back to Unity
3. Unity automatically recompiles
4. Check Console for errors

---

## DEBUGGING IN VISUAL STUDIO

### Set Breakpoint:

1. Click left margin in code (red dot appears)
2. Run game in Unity
3. When game hits breakpoint, execution pauses
4. Step through code line by line

### Debug Console:

1. In VS Code, open Debug console
2. Type variables to inspect values
3. Watch variables change in real-time

---

## UNITY PROJECT STRUCTURE IN VS CODE

### When opened, you'll see:

```
BallMazeEscape/
├── Assets/
│   ├── Scripts/
│   │   ├── BallMovement.cs
│   │   ├── WinZone.cs
│   │   └── UIManager.cs
│   ├── Materials/
│   ├── Textures/
│   ├── Models/
│   └── Scenes/
├── ProjectSettings/
└── Packages/
```

### Important Files:

- **Assets/Scripts/** - Your C# code
- **Assets/Scenes/** - Game scenes
- **.sln** file - Solution file (open with VS)

---

## COMMON SCRIPT EDITING WORKFLOWS

### Workflow 1: Quick Fix

1. Play game in Unity
2. Get error in Console
3. Double-click error → VS Code opens to problem line
4. Fix the bug
5. Save (Ctrl+S)
6. Back to Unity - recompiles instantly
7. Play again to test

### Workflow 2: Add New Feature

1. Open existing script in VS Code
2. Add new code
3. Save
4. Go to Unity
5. Check for compilation errors
6. Adjust if needed
7. Attach script or modify inspector

### Workflow 3: Debug with Console.Log

```csharp
// Add debugging to see values
void Start()
{
    Debug.Log("Game started!");
    Debug.Log("Ball mass: " + rb.mass);
}

void HandleMovement()
{
    Debug.Log("Input: " + horizontalInput); // See each frame
}
```

Check Console in Unity to see output.

---

## FILE ORGANIZATION BEST PRACTICES

### Scripts Folder Structure:

```
Assets/
├── Scripts/
│   ├── Player/
│   │   └── BallMovement.cs
│   ├── Gameplay/
│   │   ├── WinZone.cs
│   │   └── UIManager.cs
│   └── Utils/
```

But for this simple game, flat structure is fine:
```
Assets/Scripts/
├── BallMovement.cs
├── WinZone.cs
└── UIManager.cs
```

---

## COMPILER ERRORS EXPLAINED

### Example Error:

```
error CS1002: ; expected
```

**Problem:** Missing semicolon at end of line
**Fix:** Add semicolon

### Example Error:

```
error CS0246: The type or namespace name 'UnityEngine' could not be found
```

**Problem:** Missing using statement
**Fix:** Add at top: `using UnityEngine;`

### Example Error:

```
error CS0103: The name 'rb' does not exist
```

**Problem:** Variable not defined
**Fix:** Check `rb = GetComponent<Rigidbody>();` is in Start()

---

## SAVING AND RECOMPILATION

### How It Works:

1. You save file in VS Code
2. VS Code saves to disk
3. Unity detects file changed
4. Unity recompiles all scripts
5. Red error messages appear if bugs found
6. No errors = Ready to test

### What Happens in Unity During Recompile:

- Bottom right shows spinning icon
- "Compiling..." message
- Wait for "Compiling finished" message
- Now ready to press Play

### If Compilation Takes Too Long:

- Normal: 5-10 seconds first time
- Subsequent: 1-3 seconds
- Very large projects: Can take longer
- This is fine!

---

## VISUAL STUDIO KEYBOARD SHORTCUTS

### Most Useful:

```
Ctrl+S      = Save file
Ctrl+/      = Comment/uncomment line
Ctrl+K, C   = Comment selection
Ctrl+K, U   = Uncomment selection
Ctrl+H      = Find and replace
Ctrl+F      = Find
F12         = Go to definition
Shift+F12   = Find all references
Ctrl+Shift+O = Organize usings
Ctrl+.      = Quick actions (fix errors)
```

---

## TROUBLESHOOTING

### Script doesn't compile:

1. Check for syntax errors (VS Code shows red underlines)
2. Check Console in Unity for errors
3. Look for missing semicolons, brackets, parentheses
4. Make sure class name matches filename

### Unity doesn't recognize script:

1. Make sure script is in Assets folder
2. Check filename matches class name
3. File should be: `BallMovement.cs` for class `BallMovement`
4. Right-click Assets → Reimport All

### Can't find script in Inspector:

1. Make sure script is saved
2. Make sure it's in Assets folder
3. Wait for compilation to finish
4. Try: Right-click script → Reimport

### Errors after opening in VS:

1. Save in VS (Ctrl+S)
2. Go back to Unity
3. Wait for compilation
4. Errors should resolve

---

## SETUP CHECKLIST

- [ ] VS Code installed with C# extensions
- [ ] Unity set to use VS Code as external editor
- [ ] Can double-click script and VS Code opens
- [ ] Can save and Unity recompiles
- [ ] Console shows no compilation errors
- [ ] Can run game without issues
