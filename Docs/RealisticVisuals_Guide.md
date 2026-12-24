# 🎨 REALISTIC VISUALS GUIDE - Real Buses & Real People
## How to Get Photo-Realistic Indian Buses and Human Characters in Unity

---

## 🚌 PART 1: REAL BUS MODELS

### Option A: Free / Cheap 3D Models

| Source | Quality | Price | What You Get |
|--------|---------|-------|--------------|
| **Sketchfab** | ⭐⭐⭐⭐ | Free-Paid | Search "Indian bus", "Ashok Leyland", "Tata bus" |
| **TurboSquid** | ⭐⭐⭐⭐⭐ | $20-100 | Professional bus models with interiors |
| **CGTrader** | ⭐⭐⭐⭐ | $15-80 | Indian-specific bus models available |
| **Unity Asset Store** | ⭐⭐⭐⭐ | $30-120 | Ready-to-use bus prefabs with scripts |
| **BlenderKit** | ⭐⭐⭐ | Free | Basic bus models to customize |

**Search Terms:**
- "Indian city bus 3D model"
- "Ashok Leyland Falcon model"
- "BEST double decker 3D"
- "Tata Ultra bus model"
- "KSRTC bus 3D model"

### Option B: AI-Generated Textures (For Custom Models)

Use **AI image generators** to create realistic bus liveries:

```
Prompt for bus side texture:
"Photorealistic Indian city bus side panel, KSRTC green livery,
route board text in Hindi and English, destination board,
registration number, AC stickers, clean vector style, 4K texture"

Prompt for bus front:
"Indian bus front view, destination board reading 'HOWRAH - SALT LAKE',
headlights, grille, Ashok Leyland logo area, number plate WB-1234,
photorealistic, game texture"
```

### Option C: Model It Yourself (Blender - Free)

**Bus Modeling Pipeline:**
1. Get bus blueprints/photos (search "Ashok Leyland Falcon side view")
2. Model in Blender (box modeling - 2-3 days for basic)
3. UV unwrap
4. Apply textures
5. Export as FBX → Import to Unity

**Blender Add-ons for Vehicles:**
- **HardOps/BoxCutter** - Quick hard-surface modeling
- **UV Packmaster** - Better UV packing
- **Simply Cloth** - Bus curtain/tarp simulation

### Option D: Ready Bus Assets on Unity Store

**Recommended Assets (Search Unity Asset Store):**
1. **"City Bus Pack"** - ~$40 - Multiple city buses
2. **"Indian Vehicles Pack"** - ~$60 - Auto, rickshaw, bus
3. **"Public Transport Bundle"** - ~$80 - Buses, trains, trams
4. **"Vehicle Physics + Models"** - ~$100 - Physics + meshes

---

## 👥 PART 2: REAL PEOPLE (Human Characters)

### Option A: Ready Character Models

| Source | Quality | Price | Notes |
|--------|---------|-------|-------|
| **Mixamo** (Adobe) | ⭐⭐⭐⭐⭐ | Free | 100+ characters + animations! |
| **Ready Player Me** | ⭐⭐⭐⭐ | Free | Custom avatars |
| **MakeHuman** | ⭐⭐⭐ | Free | Open source human generator |
| **Character Creator** | ⭐⭐⭐⭐⭐ | $200+ | Professional quality |
| **Reallusion** | ⭐⭐⭐⭐⭐ | $50-300 | Best for realistic humans |

### Mixamo (RECOMMENDED - Free!)

**How to use Mixamo:**
1. Go to **mixamo.com** (free Adobe account)
2. Download **character** (choose diverse Indian-looking characters)
3. Download **animations**:
   - "Idle" - standing at bus stop
   - "Walking" - boarding bus
   - "Sitting" - passenger sitting
   - "Talking" - passengers chatting
   - "Standing Hold" - holding bus handle
   - "Talking on Phone"
   - "Reading Newspaper"
4. Import both to Unity
5. Setup Animator Controller

**Mixamo Character Recommendations:**
- Search: "South Asian", "Indian", "Middle Eastern" for authentic look
- Download 5-10 different characters
- Vary: male, female, elderly, child

### Option B: AI-Generated Character Textures

For custom low-poly characters:

```
Prompt for face texture:
"Photorealistic Indian man face texture, 40 years old, warm skin tone,
slight mustache, game character UV map, neutral expression, 4K"

Prompt for clothing:
"Indian office worker clothing texture, formal shirt, trousers,
lunch bag, UV map for 3D character, photorealistic fabric"
```

### Option C: Purchase Character Packs

**Unity Asset Store - Best Human Packs:**
1. **"Universal Dynamic Skinned Mesh"** - $50 - Customizable Indians
2. **"Population"** - $40 - 20+ diverse characters
3. **"Humans Pack"** - $30 - Basic characters with animations
4. **"Asian Characters Pack"** - $60 - Specifically Asian faces

### Option D: MakeHuman + Blender (Free)

1. Download **MakeHuman** (makehumancommunity.org)
2. Generate realistic human:
   - ethnicity: set to "south asian" or similar
   - age: 20-70 (vary)
   - gender: male/female
3. Export as FBX with skeleton
4. Import to Unity
5. Add Mixamo animations

---

## 🎭 PART 3: ANIMATIONS FOR PASSENGERS

### Required Animations (Download from Mixamo)

| Animation | Use Case | Search Term |
|-----------|----------|-------------|
| Idle | Waiting at stop | "Idle" |
| Walking | Boarding/alighting | "Walking" |
| Sitting | Seated passenger | "Sitting" |
| Standing | Holding handle | "Standing" |
| Talking | Two passengers chat | "Talking" |
| Phone Call | On phone | "Talking on Phone" |
| Reading | Reading newspaper | "Reading" |
| Sleeping | Elderly sleeping | "Sleeping" |
| Looking Around | Waiting, checking time | "Looking Around" |
| Gesturing | Talking with hands | "Gesturing" |

### Animator Controller Setup (Unity)

```
PassengerAnimator (Animator Controller)
├── States:
│   ├── Idle (default)
│   ├── Walk
│   ├── Sit
│   ├── StandHold
│   ├── Talk
│   └── Alight
├── Transitions:
│   Idle → Walk (trigger: Walk)
│   Walk → Sit (trigger: Sit)
│   Walk → StandHold (trigger: StandHold)
│   Sit → StandHold (trigger: StandUp)
│   any → Alight (trigger: Alight)
└── Parameters:
    - Walk (Trigger)
    - Sit (Trigger)
    - StandUp (Trigger)
    - StandHold (Trigger)
    - Alight (Trigger)
    - Speed (Float) - for walk speed blending
```

---

## 🌆 PART 4: REALISTIC CITY VISUALS

### Buildings - Indian Architecture

**Free Building Models:**
- **Kenney City Kit** (kenney.nl) - Free low-poly buildings
- **Unity's "Village" free pack** - Some Indian-style
- **Sketchfab** - "Indian shop", "Indian house", "chawl"

**AI Textures for Buildings:**
```
Prompt: "Indian street shop texture, kirana store, painted signboards,
Hindi text, peeling paint, photorealistic, game texture, 4K"

Prompt: "Indian apartment building facade texture, balconies with clothes,
drying laundry, water tanks on roof, photorealistic"
```

### Street Elements (Must Have for India!)

| Element | Source | Priority |
|---------|--------|----------|
| Auto-rickshaw | Sketchfab / Unity Store | 🔴 HIGH |
| Street vendor cart | Sketchfab | 🔴 HIGH |
| Chai stall (tapri) | Sketchfab / Custom | 🟡 MEDIUM |
| Cow on road | Sketchfab / Unity | 🔴 HIGH |
| Stray dog | Sketchfab / Unity | 🟡 MEDIUM |
| Speed breaker | Model yourself (easy) | 🔴 HIGH |
| Pothole decals | AI texture | 🟡 MEDIUM |
| Indian road signs | AI texture / Custom | 🔴 HIGH |
| Electricity poles + wires | Sketchfab | 🟡 MEDIUM |
| Temples / Mosques / Churches | Sketchfab | 🟡 MEDIUM |
| Petrol pump | Sketchfab | 🟢 LOW |
| Dhaba restaurant | Sketchfab | 🟢 LOW |

### Road Textures

```
Prompt: "Indian road asphalt texture with patches, potholes,
crack repairs, faded lane markings, photorealistic, seamless, 4K"

Prompt: "Indian road with zebra crossing, white-yellow lane markings,
worn out, dusty, photorealistic game texture"
```

---

## 🖼️ PART 5: GRAPHICS SETTINGS FOR REALISM

### Unity URP Settings for Photorealistic Look

```
URP Asset Settings:
├── Rendering
│   ├── HDR: ON (for better lighting)
│   ├── MSAA: 2x (4x on high-end)
│   └── Render Scale: 1.0 (120 FPS mode)
├── Lighting
│   ├── Additional Lights: Per Pixel
│   ├── Main Light: Per Pixel
│   └── Shadows: 2048, 2 cascades (high-end)
├── Post Processing (URP Volume)
│   ├── Bloom: subtle (intensity 0.3)
│   ├── Color Adjustments: slight contrast boost
│   ├── Vignette: subtle (0.2) - for immersion
│   ├── Film Grain: OFF (for 120 FPS)
│   ├── Depth of Field: OFF while driving (perf)
│   └── Motion Blur: OFF (120 FPS priority)
└── Quality
    ├── Anisotropic Filtering: Per-Pixel
    └── Texture Quality: Full Res (ASTC compressed)
```

### Lighting Setup for Indian City

```
Scene Lighting:
├── Directional Light (Sun)
│   ├── Intensity: 1.2 (day), 0.3 (evening)
│   ├── Color: warm orange (sunrise/sunset)
│   └── Shadows: Soft, 2048
├── Skybox
│   └── Procedural Skybox OR HDRI (Indian sky)
├── Reflection Probes
│   ├── One per city block
│   └── Box projection for streets
├── Lightmaps
│   ├── Bake all static buildings
│   ├── Resolution: 20-40 texels/unit
│   └── Compression: High Quality
└── Ambient
    ├── Source: Skybox
    └── Intensity: 0.5-1.0
```

---

## 📱 PART 6: PERFORMANCE vs REALISM (120 FPS)

| Feature | Ultra (120 FPS) | High (60 FPS) | Medium |
|---------|-----------------|---------------|--------|
| Shadow Resolution | 1024 | 2048 | 4096 |
| Shadow Distance | 80m | 120m | 200m |
| Post-FX | Off | Bloom only | Full |
| Texture Quality | 1024 | 2048 | 4096 |
| Draw Distance | 300m | 400m | 500m |
| Pedestrian Count | 30 | 50 | 80 |
| Vehicle Count | 30 | 50 | 80 |
| MSAA | Off | 2x | 4x |
| Reflection Probes | Every 2 blocks | Every block | Every building |

**Key for 120 FPS:** Reduce shadow distance, disable post-FX, lower draw distance

---

## 🛒 PART 7: QUICK START SHOPPING LIST

### Free (Start Here!)
1. ✅ **Mixamo** - Characters + Animations (free)
2. ✅ **Sketchfab** - Search & download bus models (free ones)
3. ✅ **Kenney.nl** - UI elements, basic props (free)
4. ✅ **Poly Haven** - HDRI skies, textures (free)
5. ✅ **Blender** - Model custom buses (free)

### Budget ₹5,000-10,000
1. Unity Asset Store: **Vehicle pack** (₹2,000-4,000)
2. CGTrader: **Indian bus model** (₹1,500-3,000)
3. TurboSquid: **Human characters** (₹1,000-2,000)
4. AI tools: **Midjourney/DALL-E** for textures (₹500/month)

### Professional ₹50,000+
1. Character Creator 4 + Reallusion (₹25,000)
2. Custom bus model from freelancer (₹15,000-30,000)
3. Professional environment artist (₹30,000/month)

---

## 🎯 REALISM CHECKLIST

### Buses
- [ ] Accurate bus proportions (12m length, 3.2m width)
- [ ] Real route boards (Hindi + English text)
- [ ] Working door animations
- [ ] Interior visible through windows
- [ ] Indian registration plates (WB-1234, MH-01-AB-1234)
- [ ] Operator logos (generic versions)
- [ ] Weathered/dirty textures (not showroom clean)
- [ ] Rust, scratches, dents (realistic wear)

### People
- [ ] Diverse Indian faces (Mixamo/MakeHuman)
- [ ] Traditional + modern clothing (saree, kurta, jeans, office wear)
- [ ] Elderly with walking sticks
- [ ] School children with bags
- [ ] Ladies-only section indicator
- [ ] Realistic sitting/standing poses
- [ ] Phone using, newspaper reading animations

### Environment
- [ ] Indian road signs (Hindi + English)
- [ ] Speed breakers (rumble strips)
- [ ] Potholes and patches
- [ ] Street vendors and chai stalls
- [ ] Cows and dogs on road
- [ ] Indian-style buildings (chawls, apartments, shops)
- [ ] Wires and electricity poles
- [ ] Temple/Mosque/Church spires in skyline

---

## 🔗 NEXT STEPS

1. **Download Mixamo** → Get 10 characters + 10 animations
2. **Search Sketchfab** → "Indian bus" → Download 2-3 models
3. **Set up Unity URP** → Apply settings above
4. **Test on phone** → Check FPS with characters + bus

**Want me to build next?**
- 🚗 **Traffic AI expansion** - more Indian vehicles
- 📊 **Minimap system** - full route map with stops
- 💾 **Save/Load system** - cloud save with Firebase
- 🔊 **Sound pack guide** - real Indian horn/audio sources
- 📱 **Play Store upload guide** - full publishing steps

---

*Realistic Visuals Guide - Indian Bus Simulator* 🇮🇳
