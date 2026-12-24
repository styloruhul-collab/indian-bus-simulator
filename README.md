# 🇮🇳 Indian Bus Simulator - Unity Project

**Complete Android Game Project Structure**
Real Bus Driving | All Indian Cities | 120 FPS | Gyro Control

---

## 📁 Complete Project Structure

```
IndianBusSimulator/
│
├── Assets/
│   │
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs          ← Master game controller
│   │   │   ├── SaveSystem.cs           ← Encrypted save/load
│   │   │   ├── BusCameraRig.cs         ← 7 camera modes
│   │   │   ├── BusDoorController.cs    ← Doors + boarding
│   │   │   └── BusAudioController.cs   ← Engine/brake sounds
│   │   │
│   │   ├── Vehicle/
│   │   │   ├── BusController.cs        ← Physics, gears, brakes
│   │   │   ├── BusInputHandler.cs      ← Touch/Tilt/Gamepad
│   │   │   ├── BusHornSystem.cs        ← 9 Indian horn tunes
│   │   │   ├── BusLightSystem.cs       ← Lights, indicators
│   │   │   └── BusWiperSystem.cs       ← Rain wipers
│   │   │
│   │   ├── Passenger/
│   │   │   └── PassengerSystem.cs      ← Real people, fares, conductor
│   │   │
│   │   ├── Traffic/
│   │   │   └── TrafficAI.cs            ← Indian traffic + signals
│   │   │
│   │   ├── Navigation/
│   │   │   └── GPSNavigation.cs        ← Turn-by-turn, minimap
│   │   │
│   │   ├── Career/
│   │   │   └── CareerSystem.cs         ← Money, fines, ranks, garage
│   │   │
│   │   ├── Input/
│   │   │   └── GyroControl.cs          ← Gyroscope steering
│   │   │
│   │   ├── UI/
│   │   │   ├── BusUIController.cs      ← HUD (speedo, gear, fare)
│   │   │   └── MainMenuUI.cs           ← All menu screens
│   │   │
│   │   ├── Audio/
│   │   │   └── (Audio clips go here)
│   │   │
│   │   ├── Utils/
│   │   │   └── ObjectPooler.cs         ← Performance pooling
│   │   │
│   │   └── IndianBusSimulator.Core.asmdef
│   │
│   ├── Prefabs/
│   │   ├── Buses/                      ← Bus prefabs
│   │   │   ├── AL_Falcon.prefab
│   │   │   ├── Tata_Ultra.prefab
│   │   │   ├── BEST_DoubleDecker.prefab
│   │   │   ├── Volvo_9400.prefab
│   │   │   └── Electric_Bus.prefab
│   │   │
│   │   ├── Vehicles/                   ← Traffic vehicles
│   │   │   ├── AutoRickshaw.prefab
│   │   │   ├── Bike.prefab
│   │   │   ├── Car.prefab
│   │   │   ├── Truck.prefab
│   │   │   ├── Cow.prefab
│   │   │   └── Pedestrian.prefab
│   │   │
│   │   ├── Characters/                 ← Real people
│   │   │   ├── Passenger_Male.prefab
│   │   │   ├── Passenger_Female.prefab
│   │   │   ├── Passenger_Elderly.prefab
│   │   │   ├── Passenger_Child.prefab
│   │   │   └── Conductor.prefab
│   │   │
│   │   ├── Environment/
│   │   │   ├── BusStop.prefab
│   │   │   ├── TrafficLight.prefab
│   │   │   ├── StreetVendor.prefab
│   │   │   └── SpeedBreaker.prefab
│   │   │
│   │   └── UI/
│   │       ├── HUD_Canvas.prefab
│   │       ├── MainMenu.prefab
│   │       ├── BusCard.prefab
│   │       └── CityCard.prefab
│   │
│   ├── Scenes/
│   │   ├── Menu/
│   │   │   └── MainMenu.unity
│   │   └── Cities/
│   │       ├── City_Delhi.unity
│   │       ├── City_Mumbai.unity
│   │       ├── City_Kolkata.unity
│   │       ├── City_Bangalore.unity
│   │       ├── City_Chennai.unity
│   │       └── City_Hyderabad.unity
│   │
│   ├── Art/
│   │   ├── Models/
│   │   │   ├── Buses/                  ← FBX bus models
│   │   │   ├── Vehicles/               ← FBX traffic models
│   │   │   ├── Characters/             ← FBX human models
│   │   │   ├── Buildings/              ← FBX buildings
│   │   │   └── Props/                  ← FBX street props
│   │   │
│   │   ├── Textures/
│   │   │   ├── Bus/                    ← Bus liveries, signs
│   │   │   ├── Road/                   ← Asphalt, markings
│   │   │   ├── Building/               ← Facades, walls
│   │   │   └── Character/              ← Skin, clothing
│   │   │
│   │   ├── Materials/
│   │   │   ├── Bus_Materials/
│   │   │   ├── Road_Materials/
│   │   │   └── Environment_Materials/
│   │   │
│   │   ├── Animations/
│   │   │   ├── Bus/                    ← Door, wiper, wheel
│   │   │   ├── Characters/             ← Walk, sit, stand
│   │   │   └── Traffic/                ← Vehicle movement
│   │   │
│   │   └── VFX/
│   │       ├── Rain/
│   │       ├── Exhaust/
│   │       └── Dust/
│   │
│   ├── Audio/
│   │   ├── Engine/
│   │   │   ├── Engine_Idle.wav
│   │   │   ├── Engine_Running.wav
│   │   │   ├── Engine_Start.wav
│   │   │   └── AirBrake.wav
│   │   │
│   │   ├── Horn/
│   │   │   ├── Horn_Bombay.wav
│   │   │   ├── Horn_Delhi.wav
│   │   │   ├── Horn_Karnataka.wav
│   │   │   ├── Horn_Bollywood.wav
│   │   │   └── Horn_TempleBell.wav
│   │   │
│   │   ├── Ambient/
│   │   │   ├── City_Day.wav
│   │   │   ├── City_Night.wav
│   │   │   ├── Rain.wav
│   │   │   └── Traffic_Jam.wav
│   │   │
│   │   └── Music/
│   │       ├── Menu_Music.wav
│   │       └── Loading_Music.wav
│   │
│   ├── Settings/
│   │   ├── URP/
│   │   │   ├── URP_HighQuality.asset    ← 120 FPS flagship
│   │   │   ├── URP_Medium.asset         ← 60 FPS mid-range
│   │   │   └── URP_Low.asset            ← 30 FPS low-end
│   │   │
│   │   ├── Input/
│   │   │   └── InputActions.inputactions
│   │   │
│   │   └── Quality/
│   │       └── QualitySettings.asset
│   │
│   └── Resources/
│       └── Config/
│           ├── BusConfig.json
│           └── CityConfig.json
│
├── Packages/
│   └── manifest.json                   ← Unity packages
│
├── ProjectSettings/                    ← Unity generates this
│
├── Docs/
│   ├── README_SETUP.md                 ← Setup guide
│   └── RealisticVisuals_Guide.md       ← Models & textures guide
│
├── .gitignore
└── README.md                           ← This file
```

---

## 🚀 Quick Start (5 Steps)

### Step 1: Create Unity Project
```
Unity Hub → New Project → 3D (URP) → Name: "IndianBusSimulator"
```

### Step 2: Copy Scripts
```
Copy Assets/Scripts/* → Your Unity project's Assets/Scripts/
```

### Step 3: Create Bus GameObject
```
Create empty GameObject "Bus"
Add Components:
  - Rigidbody (mass: 9500)
  - BusController
  - BusInputHandler  
  - BusHornSystem
  - BusLightSystem
  - BusCameraRig
  - BusAudioController
  - BusDoorController
  - BusWiperSystem
  - GyroControl
```

### Step 4: Setup UI Canvas
```
Create Canvas with:
  - BusUIController (HUD elements)
  - Speed text, Gear text, Fuel bar
  - Gas/Brake sliders
  - Steering wheel image
  - Horn, Lights, Camera buttons
```

### Step 5: Hit Play
```
Press Play → Drive the bus!
Keyboard: WASD = drive, H = horn, C = camera, 1-6 = gears
```

---

## 🎮 Controls Reference

### Keyboard (PC Testing)
| Key | Action |
|-----|--------|
| W / ↑ | Throttle |
| S / ↓ | Brake |
| A / D / ← / → | Steer |
| 1-6 | Gears (manual) |
| Space | Handbrake |
| H | Horn |
| L | Headlights |
| Q / E | Left/Right blinker |
| C | Cycle camera |
| ESC | Pause |

### Mobile Touch
- **Right sliders:** Gas / Brake pedals
- **Left wheel:** Steering
- **Buttons:** Horn, Lights, Camera, Doors, Gear

### Gyro (Tilt)
- **Tilt left/right:** Steer
- **Tilt forward:** Gas
- **Tilt backward:** Brake
- **Shake phone:** Horn

---

## 📊 120 FPS Optimization Checklist

- [x] Object pooling (no Instantiate/Destroy in gameplay)
- [x] URP pipeline (not Built-in or HDRP)
- [ ] Baked lighting (no realtime GI)
- [ ] LOD system for buildings/buses
- [ ] Occlusion culling
- [ ] ASTC texture compression
- [ ] GPU instancing for repeated objects
- [ ] Addressables for city map downloads
- [ ] Target: CPU < 8ms, GPU < 8ms

---

## 📱 Build for Android

### Settings
```
File → Build Settings → Android
Player Settings:
  - Minimum API: Android 10 (API 29)
  - Target API: Android 14 (API 34)
  - Scripting Backend: IL2CPP
  - ARM64: ✅
  - Managed Stripping: Medium
  - Graphics APIs: Vulkan (primary), OpenGLES3 (fallback)
  - Orientation: Landscape
```

### Build
```
File → Build Settings → Build → Choose folder → Build APK
```

---

## 📦 Packages Included

| Package | Purpose |
|---------|---------|
| URP | Rendering pipeline |
| TextMeshPro | UI text |
| Input System | Touch/input handling |
| Cinemachine | Camera (optional) |
| Addressables | City map streaming |
| Ads | Monetization |
| IAP | In-app purchases |
| Android Logcat | Debug logging |
| Newtonsoft JSON | Data serialization |

---

## 📂 All Scripts (16 files)

| # | Script | Lines | Purpose |
|---|--------|-------|---------|
| 1 | BusController.cs | 320 | Physics, gears, suspension |
| 2 | BusInputHandler.cs | 280 | All input schemes |
| 3 | BusHornSystem.cs | 220 | 9 Indian horn melodies |
| 4 | BusLightSystem.cs | 130 | Lights, indicators |
| 5 | BusCameraRig.cs | 200 | 7 camera modes |
| 6 | BusAudioController.cs | 150 | Engine, brakes, ambient |
| 7 | BusDoorController.cs | 160 | Doors, boarding |
| 8 | BusWiperSystem.cs | 90 | Rain wipers |
| 9 | BusUIController.cs | 250 | Full HUD |
| 10 | PassengerSystem.cs | 350 | Real people, fares |
| 11 | TrafficAI.cs | 450 | Indian traffic, signals |
| 12 | GPSNavigation.cs | 300 | Turn-by-turn, minimap |
| 13 | CareerSystem.cs | 380 | Money, fines, ranks |
| 14 | MainMenuUI.cs | 550 | All menu screens |
| 15 | GyroControl.cs | 250 | Gyroscope steering |
| 16 | GameManager.cs | 180 | Game state, scenes |
| 17 | SaveSystem.cs | 220 | Encrypted save/load |
| 18 | ObjectPooler.cs | 100 | Performance pooling |

**Total: ~4,500 lines of production C# code**

---

## 🔗 Next Steps

1. **Import Mixamo characters** → `Assets/Art/Characters/`
2. **Download bus models** → `Assets/Art/Models/Buses/`
3. **Create first scene** → `Assets/Scenes/Cities/City_Delhi.unity`
4. **Setup lighting** → Bake lightmaps for performance
5. **Test on phone** → Check FPS

**Documentation:**
- `Docs/README_SETUP.md` - Detailed setup guide
- `Docs/RealisticVisuals_Guide.md` - Where to get models/textures

---

*Indian Bus Simulator - Complete Unity Project* 🇮🇳🚌
