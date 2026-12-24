# 🏙️ CITY SCENE SETUP GUIDE - Delhi
## Step-by-Step: Build Your First City Scene in Unity

---

## 📋 OVERVIEW

**City:** Delhi
**Map Size:** 10km x 10km
**Main Route:** Ring Road Loop (20 km)
**Bus Stops:** 15 stops
**Buildings:** ~500 (procedural + landmarks)
**Target FPS:** 120 (flagship), 60 (mid-range)

---

## 🎯 SCENE HIERARCHY

```
City_Delhi (Scene)
│
├── 🌞 Lighting
│   ├── Directional Light (Sun)
│   ├── Reflection Probe (per block)
│   ├── Light Probes
│   └── Skybox Material
│
├── 🛣️ Roads
│   ├── MainRoads (Mesh)
│   ├── LaneMarkings (Mesh)
│   ├── Sidewalks (Mesh)
│   └── SpeedBreakers (Prefabs)
│
├── 🏢 Buildings
│   ├── Buildings_Procedural (generated)
│   ├── Landmarks/
│   │   ├── India_Gate
│   │   ├── Connaught_Place
│   │   ├── Red_Fort
│   │   ├── Parliament
│   │   └── ISBT_Kashmiri_Gate
│   └── Shops/
│       ├── Kirana_Store
│       ├── Chai_Stall
│       ├── Mobile_Shop
│       └── Sweet_Shop
│
├── 🚌 Bus System
│   ├── BusRoutes/
│   │   ├── Route_RingRoad (waypoints)
│   │   ├── Route_ConnaughtPlace
│   │   └── Route_Dwarka
│   ├── BusStops/ (15 stops)
│   │   ├── Stop_IndiaGate
│   │   ├── Stop_ConnaughtPlace
│   │   ├── Stop_ISBT
│   │   └── ... (12 more)
│   └── BusDepot (spawn point)
│
├── 🚗 Traffic System
│   ├── TrafficManager (script)
│   ├── WaypointNetwork/
│   │   ├── MainRoad_Waypoints
│   │   ├── SideRoad_Waypoints
│   │   └── UTurn_Points
│   ├── TrafficLights/ (20 signals)
│   └── VehicleSpawners/
│
├── 👥 People System
│   ├── PedestrianSpawners/
│   ├── BusStop_WaitingPoints/
│   └── PassengerSpawnPoints/
│
├── 🎮 Game Systems
│   ├── GameManager
│   ├── SaveSystem
│   ├── TrafficAI
│   ├── PassengerSystem
│   ├── GPSNavigation
│   ├── MinimapSystem
│   └── ObjectPooler
│
├── 📱 UI
│   ├── HUD_Canvas
│   ├── Minimap_Canvas
│   └── PauseMenu
│
├── 🎵 Audio
│   ├── AudioListener
│   ├── AmbientSource
│   └── AudioSource (traffic)
│
└── 📷 Cameras
    ├── MainCamera (BusCameraRig)
    ├── MinimapCamera
    └── FullMapCamera
```

---

## 🛣️ STEP 1: CREATE ROADS

### Method A: Procedural Roads (Recommended)
```
1. Create empty GameObject "Roads"
2. Add component: "Road Generator" (custom script) OR
3. Use Unity's "Tilemap" for grid-based roads
4. Or use free asset: "Road Builder" from Asset Store
```

### Method B: Manual Road Placement
```
1. Create Plane → Scale to road size (10m wide x 1000m long)
2. Apply road texture (asphalt with markings)
3. Duplicate and position along route
4. Use ProBuilder for custom intersections
```

### Road Specifications (India)
```
Width:
- Main road: 12m (3 lanes each side)
- Side road: 8m (2 lanes)
- Lane width: 3.5m
- Sidewalk: 2m each side

Markings (Indian style):
- Lane dividers: White dashed
- Center divider: Yellow solid (dual carriageway)
- Zebra crossing: White stripes
- Stop line: White solid

Surface:
- Material: Asphalt with patches
- Add pothole decals (alpha textures)
- Speed breaker prefabs every ~200m
```

### Road Textures
```
Download from:
- Poly Haven (free): polyhaven.com/a/asphalt_02
- Search: "indian road texture" on Google
- AI generate: "seamless indian road asphalt texture, 4K"
```

---

## 🏢 STEP 2: PLACE BUILDINGS

### Procedural Buildings (Fast)
```
1. Create 10-15 building prefabs:
   - Small shop (1-2 floors)
   - Apartment block (4-6 floors)
   - Office building (8-10 floors)
   - Government building (4 floors, columns)
   - Chawl (long narrow building)

2. Use "Prefab Scatter" tool or manual placement

3. Building placement rules:
   - Along roads with 5m setback
   - Vary heights (don't all be same)
   - Add gaps for alleys
   - Corner buildings = shops on ground floor
```

### Landmark Buildings (Manual)
```
Create these famous Delhi landmarks:

1. India Gate
   - Arch shape (use ProBuilder)
   - Material: Sandstone (light brown)
   - Surrounding: Lawn, fountains

2. Connaught Place
   - Circular building layout
   - White colonial architecture
   - Inner/outer circle

3. Red Fort
   - Large walls (red sandstone)
   - Gates and towers
   - Simplified for performance

4. Parliament House
   - Circular building
   - Dome on top

5. ISBT Kashmiri Gate
   - Bus terminal building
   - Multiple bays
```

### Building Textures
```
Free sources:
- Kenney City Kit: kenney.nl/assets/city-kit-commercial
- Google Poly: poly.google.com (archived)
- AI: "indian shop facade texture, kirana store, 4K"
- AI: "indian apartment building texture, balconies"
```

---

## 🚌 STEP 3: SETUP BUS ROUTES

### Create Waypoints
```
1. Create empty GameObject "Route_RingRoad"
2. Add child empties as waypoints:
   - WP_001 (Start: Bus Depot)
   - WP_002
   - WP_003
   - ... (50-100 waypoints for loop)
   - WP_100 (End: back to Depot)

3. Position waypoints along road centerline
4. Space: every 20-50m (closer at turns)
```

### Bus Stop Setup
```
For each bus stop:
1. Create "BusStop_[Name]" GameObject
2. Add components:
   - Box Collider (trigger zone, 10m radius)
   - BusStop script (or use BusStop class)
   - Shelter model (optional)
   - Waiting point transforms (3-5 spots)

3. Configure BusStop:
   - Stop Name: "India Gate" (English)
   - Hindi Name: "इंडिया गेट"
   - Connected Stops: Link to next stops
   - Routes Served: Ring Road, etc.
```

### 15 Delhi Bus Stops
```
1.  Bus Depot (Start)
2.  India Gate
3.  Connaught Place
4.  Barakhamba Road
5.  Mandi House
6.  Supreme Court
7.  ITO
8.  Delhi Gate
9.  Red Fort
10. Chandni Chowk
11. Kashmere Gate ISBT
12. Civil Lines
13. Rajouri Garden
14. Dwarka Sector 21
15. Janakpuri (End/Turn)
```

---

## 🚗 STEP 4: TRAFFIC SYSTEM

### Waypoint Network
```
1. Create "WaypointNetwork" parent
2. Map main roads with waypoints:
   - Ring Road: 100 waypoints (loop)
   - Connaught Place: 40 waypoints (circle)
   - Side roads: 20 waypoints each

3. Connect waypoints at intersections
4. Add U-turn points (every 500m on Ring Road)
```

### Traffic Lights
```
Create 20 traffic signals at major intersections:
1. Create "TrafficLight_[Location]"
2. Add TrafficLight script (already built)
3. Assign light references (Red, Yellow, Green)
4. Set timing:
   - Green: 10 seconds
   - Yellow: 3 seconds
   - Red: 12 seconds
```

### Vehicle Spawners
```
Create spawn zones:
- Around player (150m radius)
- Despawn at 200m radius
- Max vehicles: 50

Spawn weights (Indian traffic):
- Auto-rickshaw: 25%
- Bike: 20%
- Car: 20%
- Pedestrian: 10%
- Truck: 7%
- Cycle rickshaw: 5%
- Taxi: 4%
- E-rickshaw: 4%
- Cow: 3%
- Dog: 1%
- Bus: 1%
```

---

## 🌞 STEP 5: LIGHTING SETUP

### Day Lighting
```
Directional Light:
- Rotation: (50, -30, 0) - morning angle
- Intensity: 1.2
- Color: #FFF5E6 (warm white)
- Shadows: Soft, 2048 resolution
- Shadow Distance: 100m (for 120 FPS)

Skybox:
- Use "Procedural Skybox" OR
- HDRI: Search "delhi sky hdri" on Poly Haven
- Ambient: Skybox, Intensity 0.5
```

### Baking (Critical for 120 FPS!)
```
1. Window → Rendering → Lighting Settings
2. Set:
   - Mixed Lighting: ✅
   - Baked Global Illumination: ✅
3. Select all static buildings → Static ✅
4. Press "Generate Lighting"
5. Resolution: 20-40 texels/unit
6. Compression: High Quality

Result: Realistic lighting without performance cost!
```

### Time of Day (Optional)
```
For dynamic day/night:
- Use 3 lighting presets (Morning, Noon, Evening)
- Crossfade between them
- OR: Rotate directional light slowly
- Street lights: Enable at night (emissive material)
```

---

## 👥 STEP 6: PASSENGER SPAWN POINTS

### At Each Bus Stop
```
For each stop, create:
1. "WaitingPoints" (3-5 transforms)
   - Position: at bus stop shelter
   - Spacing: 1m apart
   - Facing: toward road

2. "BoardingPoints" (2 transforms)
   - Position: at bus door location
   - One for front door, one for rear

3. "AlightPoints" (2 transforms)
   - Position: on sidewalk near exit
   - Away from bus
```

### Passenger Prefabs
```
Import from Mixamo:
1. Passenger_Male (office worker)
2. Passenger_Female (saree/salwar)
3. Passenger_Elderly (walking stick)
4. Passenger_Child (school bag)
5. Passenger_Student (backpack)

Each needs Animator with:
- Idle, Walk, Sit, StandHold triggers
```

---

## 📱 STEP 7: UI SETUP

### HUD Canvas
```
Create Canvas (Screen Space - Overlay)
├── Speedometer (bottom right)
│   ├── Speed text
│   ├── RPM bar
│   └── Needle (optional)
├── Gear Indicator (center right)
├── Fuel Bar (bottom right)
├── Controls (bottom)
│   ├── Steering wheel (left)
│   ├── Throttle slider (right)
│   └── Brake slider (right)
├── Buttons (right side)
│   ├── Horn 📢
│   ├── Lights 💡
│   ├── Camera 📷
│   ├── Doors 🚪
│   └── Wipers 🌧️
├── Indicators (top)
│   ├── Left arrow
│   ├── Right arrow
│   └── Hazard ⚠️
├── GPS (top right)
│   ├── Next stop name
│   ├── Distance
│   ├── ETA
│   └── Turn arrow
├── Money (top left)
│   ├── Wallet amount
│   └── Fare earned
├── Minimap (top right corner)
│   └── RawImage + Camera
└── Notification (center top)
    └── Text (fades out)
```

### Minimap Camera
```
1. Create Camera "MinimapCamera"
2. Set:
   - Projection: Orthographic
   - Size: 50
   - Position: Above player (y=80)
   - Rotation: (90, 0, 0)
   - Cull: Only roads/buildings layer
   - Output: RenderTexture (256x256)
3. Assign RenderTexture to HUD RawImage
```

---

## 🎮 STEP 8: GAME OBJECTS

### Manager Objects
```
Create these singletons:

1. "GameManager"
   - GameManager.cs
   - SaveSystem.cs

2. "TrafficManager"  
   - TrafficAI.cs
   - ObjectPooler.cs

3. "PassengerManager"
   - PassengerSystem.cs

4. "NavigationManager"
   - GPSNavigation.cs
   - MinimapSystem.cs

5. "AudioManager"
   - BusAudioController.cs
```

### Player Bus
```
Create "PlayerBus" prefab:
1. Bus model (FBX)
2. Components:
   - Rigidbody (mass 9500)
   - BusController
   - BusInputHandler
   - BusHornSystem
   - BusLightSystem
   - BusCameraRig
   - BusAudioController
   - BusDoorController
   - BusWiperSystem
   - GyroControl
3. Child objects:
   - 6 WheelColliders
   - 6 Wheel meshes
   - Camera points (Driver, Passenger, Chase, Top)
   - Lights (headlights, indicators, brake)
   - Audio sources
```

---

## ⚡ STEP 9: PERFORMANCE OPTIMIZATION

### For 120 FPS
```
1. Baked Lighting (done in Step 5)
2. Occlusion Culling:
   - Window → Rendering → Occlusion Culling
   - Bake occlusion data

3. LOD for Buildings:
   - LOD0: Full detail (0-50m)
   - LOD1: Medium (50-100m)
   - LOD2: Low (100m+)
   - Use "LOD Group" component

4. Static Batching:
   - Mark all static objects → Static ✅

5. Culling Distance:
   - Buildings: 300m
   - Props: 100m
   - Particles: 50m

6. Texture Compression:
   - All textures → ASTC
   - Max size: 1024 (buildings), 512 (props)
```

### Object Pooling
```
Already implemented in ObjectPooler.cs
Pools to create:
- Traffic vehicles (50 max)
- Passengers (40 max)
- Particles (rain, dust)
```

---

## 🚀 STEP 10: BUILD & TEST

### Test Checklist
```
□ Scene loads without errors
□ Bus drives correctly
□ Traffic spawns and moves
□ Passengers board/alight
□ GPS shows next stop
□ Minimap works
□ Horn plays sound
□ Lights work
□ 60 FPS on mid-range phone
□ 120 FPS on flagship phone
□ No memory leaks (Profiler)
□ Save/Load works
```

### Build Settings
```
File → Build Settings:
1. Add Scene: City_Delhi
2. Platform: Android
3. Player Settings:
   - Min API: 29 (Android 10)
   - Target API: 34 (Android 14)
   - Scripting: IL2CPP
   - ARM64: ✅
   - Orientation: Landscape
4. Build → Choose folder → Build APK
```

---

## 📁 REQUIRED ASSETS

### Download Before Starting
| Asset | Source | Cost |
|-------|--------|------|
| Bus model | Sketchfab/TurboSquid | Free-₹2,000 |
| Car models | Unity Asset Store | Free-₹1,500 |
| Auto rickshaw | Sketchfab | Free-₹500 |
| Human characters | Mixamo | Free |
| Animations | Mixamo | Free |
| Road textures | Poly Haven | Free |
| Building textures | AI generation | Free |
| Indian props | Sketchfab | Free-₹1,000 |

### Estimated Time
| Task | Time |
|------|------|
| Roads | 4-6 hours |
| Buildings | 8-12 hours |
| Landmarks | 6-8 hours |
| Bus route | 3-4 hours |
| Traffic setup | 4-6 hours |
| Lighting | 2-3 hours |
| UI setup | 4-6 hours |
| Testing | 4-8 hours |
| **Total** | **35-53 hours** |

---

*City Scene Setup Guide - Delhi* 🇮🇳
