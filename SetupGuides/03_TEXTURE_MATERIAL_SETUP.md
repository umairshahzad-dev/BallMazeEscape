# TEXTURE & MATERIAL SETUP GUIDE

## STEP 1: FIND A FREE GRASS TEXTURE

### Online Sources:
- **Textures Haven** (textures-haven.com) - Free textures
- **Poly Haven** (polyhaven.com/textures) - High quality free textures
- **OpenGameArt** (opengameart.org) - Game asset resources
- **Unsplash** (unsplash.com) - Free quality images

### What to Download:
- Search: "Grass Texture" or "Stone Texture"
- Download at least 2048x2048 resolution
- Format: PNG or JPG
- Avoid images with people or objects

### Example Search Results:
- "Green Grass Texture" - Perfect for maze floor
- "Rough Stone" - Alternative for maze walls
- "Gravel Ground" - Another option

---

## STEP 2: IMPORT TEXTURE INTO UNITY

### Method 1: Drag and Drop

1. Download texture file (e.g., grass.png)
2. In Project window, create "Textures" folder:
   - Right-click Assets → Create → Folder
   - Name: "Textures"
3. Drag grass.png into Textures folder
4. Unity automatically imports it

### Method 2: Manual Import

1. Download texture file
2. Copy file to: `Assets/Textures/`
3. Go back to Unity
4. Right-click → Refresh
5. Texture appears in Project

---

## STEP 3: CREATE MATERIAL

### Create Ground Material:

1. In Project window, create "Materials" folder:
   - Right-click Assets → Create → Folder
   - Name: "Materials"

2. Create new Material:
   - Right-click Materials folder
   - Create → Material
   - Name: "GroundMaterial"

3. Select GroundMaterial in Project

4. In Inspector, find Shader dropdown:
   - Make sure it shows "Standard"

5. Find "Albedo" field:
   - Click on the texture icon (small circle)
   - Select your grass texture
   - Texture is now applied!

---

## STEP 4: APPLY MATERIAL TO GROUND

### Apply to Ground Plane:

1. In Hierarchy, select "Ground"
2. In Inspector, find "Mesh Renderer" component
3. Find "Materials" section
4. Drag "GroundMaterial" onto Material slot
5. Or click circle and select GroundMaterial

### Result:
- Ground now shows grass texture!

---

## STEP 5: ADJUST TEXTURE TILING

### Make Texture Repeat:

1. Select GroundMaterial
2. In Inspector, find "Albedo" texture
3. Look for "Tiling" property
4. Change values:
   - Default: (1, 1)
   - Try: (4, 4) for more repeats
   - Try: (10, 10) for small squares

### Experiment:
- Smaller texture = more detail but busier
- Larger texture = cleaner look

---

## STEP 6: OPTIONAL - CREATE WALL TEXTURE

### Repeat for Maze Walls:

1. Download different texture (stone, metal, etc.)
2. Import into Textures folder
3. Create new material: "WallMaterial"
4. Apply texture to WallMaterial
5. Select all wall cubes
6. Drag WallMaterial onto them

---

## STEP 7: OPTIONAL - COLOR FINISH ZONE

### Make Finish Zone Visible:

1. Select FinishZone in Hierarchy
2. Create or use material:
   - Option A: Drag existing material to it
   - Option B: Create new green material
3. Make it bright/different color so it stands out

### Green Material:
1. Create "FinishMaterial"
2. Set Albedo Color to bright green
3. Apply to FinishZone

---

## MATERIAL SETTINGS EXPLAINED

### Standard Shader Properties:

```
Albedo: Base color/texture
Metallic: How shiny (0 = dull, 1 = mirror)
Smoothness: Surface roughness (0 = rough, 1 = glossy)
Normal Map: Optional for detail
```

### For Game:
- Albedo: Your texture
- Metallic: 0 (not shiny)
- Smoothness: 0.5 (slightly rough)

---

## SIMPLE COLOR ALTERNATIVE

### If You Can't Find Texture:

1. Create material without texture
2. Select GroundMaterial
3. Find Albedo section
4. Click color box (not texture icon)
5. Choose light green or brown
6. Adjust Metallic and Smoothness if desired

---

## UNITY BUILT-IN MATERIALS

### Quick Alternative:

1. Window → Rendering → Materials
2. Unity has some built-in materials
3. Can use as quick placeholder
4. Replace with texture later

---

## TROUBLESHOOTING TEXTURES

### Texture doesn't appear:
- Check texture is in Textures folder
- Make sure material is assigned to mesh
- Verify "Albedo" field has texture selected
- Try Reimport: Right-click texture → Reimport

### Texture looks stretched:
- Adjust Tiling values
- Check mesh scale
- Try UV Layout for more control

### Texture looks blurry:
- Use higher resolution texture (2048x2048+)
- Adjust texture filtering in settings
- Check texture compression settings

### Texture doesn't tile well:
- Try different tiling values
- Find seamless texture that repeats naturally
- Use texture that's designed for tiling

---

## ASSIGNMENT REQUIREMENT CHECKLIST

- [ ] Imported at least one external texture
- [ ] Created material in Materials folder
- [ ] Applied texture to ground plane
- [ ] Texture is visible in Game view
- [ ] Texture is visible in screenshots
