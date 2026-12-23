# IMPORTED 3D OBJECT GUIDE

## STEP 1: FIND FREE 3D MODELS

### Recommended Free Model Sites:

**Best Options:**
1. **Sketchfab** (sketchfab.com)
   - Highest quality free models
   - Filter: "Downloadable" + "Free"
   - Look for FBX format

2. **CGTrader Free** (cgtrader.com/free-3d-models)
   - Professional quality models
   - Search "free"

3. **Poly Haven** (polyhaven.com)
   - High-quality 3D models
   - All free
   - Multiple formats available

4. **TurboSquid** (turbosquid.com/search/3d-models/free)
   - Large library of free models

5. **Unity Asset Store**
   - Many free assets
   - Easy to import directly

### Model Types to Search:
- Tree
- Barrel
- Crate
- Flag
- Lamp post
- Fence section
- Rock
- Any small decorative object

---

## STEP 2: DOWNLOAD MODEL

### What Format to Look For:
- **Best: FBX** (.fbx) - Most compatible with Unity
- Also good: OBJ (.obj), GLTF (.gltf, .glb)

### Download Process:
1. Find model you like
2. Click Download
3. Choose free version if available
4. Select format: FBX if possible
5. Save to your computer (e.g., Downloads folder)
6. Extract ZIP file if needed

### Example: Downloading a Tree
1. Go to Sketchfab.com
2. Search "free tree model"
3. Find one you like
4. Click Download
5. Choose FBX format
6. Save: "lowpoly_tree.fbx"

---

## STEP 3: IMPORT MODEL INTO UNITY

### Method 1: Drag and Drop

1. In Project window, create "Models" folder:
   - Right-click Assets → Create → Folder
   - Name: "Models"

2. Download model (e.g., tree.fbx)

3. Drag downloaded FBX file into Models folder:
   - Windows Explorer: Open Downloads
   - Unity: Show Models folder in Project
   - Drag from Windows to Unity
   - Unity automatically imports!

### Method 2: Manual File Copy

1. Create Models folder in Assets
2. Navigate to Downloads folder
3. Copy downloaded FBX file
4. Paste into: `Assets/Models/`
5. Go back to Unity
6. Right-click in Project → Refresh

### Import Process:
- Unity reads FBX file
- Creates materials (might need adjustment)
- Shows model in Project hierarchy

---

## STEP 4: ADD MODEL TO SCENE

### Option A: Drag from Project to Scene

1. Locate imported model in Project window (Models folder)
2. Drag into Scene view or Hierarchy
3. Model appears in world!

### Option B: Drag to Existing GameObject

1. Create empty GameObject in Hierarchy (name: "ImportedTree")
2. Drag imported model onto ImportedTree in Hierarchy
3. Model becomes child of ImportedTree

### Position Model:

1. Select imported model in Hierarchy
2. In Inspector, set Transform:
   ```
   Position:
     X: -5
     Y: 0
     Z: -5
   
   Rotation:
     X: 0
     Y: 0
     Z: 0
   
   Scale: Adjust as needed
   ```

---

## STEP 5: ADJUST MODEL SIZE

### Scale Model to Fit:

The imported model might be too big or too small!

1. Select model in Hierarchy
2. Find "Scale" in Transform component
3. Try different values:
   - Default: (1, 1, 1)
   - Too big? Try: (0.5, 0.5, 0.5)
   - Too small? Try: (2, 2, 2)
4. Adjust until it looks right

### Scale Proportionally:
- Change all X, Y, Z to same value
- Example: (2, 2, 2) instead of (2, 0.5, 3)

---

## STEP 6: FIX MODEL MATERIALS (If Needed)

### If Model is Black/Purple:

1. Select model in Hierarchy
2. Look at "Mesh Renderer" in Inspector
3. Materials might need setup
4. Try:
   - Right-click model → Extract Materials
   - Or download model with textures included

### If Materials Look Wrong:

1. Expand model in Hierarchy to see sub-parts
2. Select each part
3. Try different materials
4. Some models need material adjustment

### Simple Fix:
- Create simple material
- Apply gray or white color
- Temporarily use until materials work

---

## STEP 7: POSITION IN SCENE

### Good Placement Options:

**Corner Decoration:**
```
Position: (-5, 0, -5)
Scale: (1, 1, 1)
```

**Near Finish Zone:**
```
Position: (6, 0, 5)
Scale: (1, 1, 1)
```

**Center of Maze:**
```
Position: (0, 0, 0)
Scale: (0.5, 0.5, 0.5)
Warning: Might block player!
```

**Outside Maze:**
```
Position: (-8, 0, 0)
Scale: (1.5, 1.5, 1.5)
```

### Tips:
- Don't place inside walls (blocks player)
- Place where camera can see it
- Make sure it's visible in Game view

---

## STEP 8: VERIFY IN GAME VIEW

1. Select model in Hierarchy
2. Click "Game" tab in editor
3. Play (Ctrl+P)
4. Move ball around
5. Confirm model is visible
6. Check it doesn't interfere with gameplay

---

## TROUBLESHOOTING IMPORTED MODELS

### Model is invisible:
- Check scale (might be 0.001 or 1000)
- Check position (might be far away)
- Check layers and culling
- Try: Position (0, 0, 0), Scale (1, 1, 1)

### Model has no materials:
- Extract materials from original package
- Create simple material and assign
- Materials will show up gray for now

### Model is huge/tiny:
- Adjust Scale values
- Try (0.1, 0.1, 0.1) if too big
- Try (10, 10, 10) if too small

### Model looks distorted:
- Check if scale values are negative
- Try positive values only
- Look for rotation issues

### Model won't import:
- Make sure file is .fbx format
- Try downloading again
- Try different model from Sketchfab
- Check Assets/Models folder exists

---

## ALTERNATIVE: USE UNITY ASSET STORE

### Easier Method:
1. Window → Asset Store
2. Search "free tree" or "free barrel"
3. Click Download
4. Click Import
5. Opens in your project automatically!
6. Drag into scene

---

## ASSIGNMENT REQUIREMENT CHECKLIST

- [ ] Found free 3D model online
- [ ] Downloaded FBX or OBJ format
- [ ] Imported into Unity
- [ ] Added to scene
- [ ] Positioned and scaled correctly
- [ ] Visible in Game view
- [ ] Materials applied (even if temporary)
- [ ] Included in screenshots
