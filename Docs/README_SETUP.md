# 🇮🇳 Indian Bus Simulator - Bus Controller Code
## Complete C# Scripts for Unity - Setup Guide

---

## 📦 Scripts Included (8 Files)

| # | Script | Purpose |
|---|--------|---------|
| 1 | **BusController.cs** | Core physics: engine, gears, brakes, suspension, steering |
| 2 | **BusInputHandler.cs** | Touch / Tilt / Gamepad / Keyboard input |
| 3 | **BusHornSystem.cs** | Indian musical horns (Bombay, Delhi, Karnataka tunes) |
| 4 | **BusLightSystem.cs** | Headlights, indicators, hazards, brake/reverse lights |
| 5 | **BusCameraRig.cs** | Driver POV, Chase, Passenger, Top, Mirror cameras |
| 6 | **BusAudioController.cs** | Engine sound, air brakes, doors, city ambience |
| 7 | **BusDoorController.cs** | Front/rear doors, passenger boarding system |
| 8 | **BusWiperSystem.cs** | Rain wipers (Off/Low/High/Intermittent) |
| 9 | **BusUIController.cs** | Full HUD: speedo, gear, fuel, fare, minimap, GPS |

---

## 🔧 Unity Setup (10 Minutes)

### Step 1: Create Project
1. Open **Unity Hub** → New Project → **3D (URP)** template
2. Name: `IndianBusSimulator`
3. Unity Version: **2022.3 LTS** or **Unity 6**

### Step 2: Import Scripts
1. Copy all `.cs` files to `Assets/Scripts/Bus/`
2. Unity will auto-compile

### Step 3: Setup Bus GameObject
```
Bus (GameObject)
├── Rigidbody (mass: 9500)
├── BusController (script)
├── BusInputHandler (script)
├── BusHornSystem (script)
├── BusLightSystem (script)
├── BusCameraRig (script)
├── BusAudioController (script)
├── BusDoorController (script)
├── BusWiperSystem (script)
├── BusUIController (script - or put on Canvas)
│
├── Body (child - bus mesh)
├── WheelColliders (6x WheelCollider)
│   ├── WC_FL, WC_FR, WC_RL, WC_RR, WC_RL2, WC_RR2
├── WheelMeshes (6x empty transforms matching wheels)
├── CameraPoints
│   ├── DriverSeat (transform)
│   ├── PassengerSeat1..N
│   ├── ChasePoint
│   └── TopPoint
├── Lights
│   ├── Headlight_L, Headlight_R
│   ├── Indicator_FL, Indicator_FR, Indicator_RL, Indicator_RR
│   ├── BrakeL, BrakeR
│   └── DashboardLight
└── Audio Sources (engine, brake, door, ambient)
```

### Step 4: Assign Wheel Colliders in BusController Inspector
- Wheel 0: Front Left (steers)
- Wheel 1: Front Right (steers)
- Wheel 2-5: Rear wheels (drive - RWD)

### Step 5: Setup UI Canvas
Create Canvas with:
- Speed text, Gear text, RPM text, Fuel bar
- Gas pedal slider (bottom right)
- Brake pedal slider (bottom right)
- Steering wheel image (bottom left)
- Horn button, Lights button, Camera button
- Indicator icons, Passenger count, Minimap

### Step 6: Create Test Scene
1. Plane (ground) + material
2. Some cubes (buildings)
3. Bus prefab with all scripts
4. Camera → BusCameraRig
5. Hit Play!

---

## 🎮 Controls

### Keyboard (PC Testing)
| Key | Action |
|-----|--------|
| W / ↑ | Throttle |
| S / ↓ | Brake |
| A / D / ← / → | Steer |
| 1-6 | Gear (manual) |
| Space | Handbrake |
| H | Horn |
| L | Headlights |
| Q / E | Left/Right indicator |
| C | Cycle camera |

### Mobile Touch
- **Right slider:** Throttle / Brake
- **Left wheel:** Steering
- **Buttons:** Horn, Lights, Camera, Doors, Gear

---

## 🎵 Indian Horn Melodies Included

| Melody | Style |
|--------|-------|
| `BombayStyle` | Long wailing - Mumbai BEST |
| `DelhiDTC` | Two-tone beep - Delhi |
| `Karnataka` | Musical tune - Karnataka |
| `KeralaGreen` | Soft melodic - KSRTC |
| `TamilNadu` | Aggressive rapid - TN |
| `BengalYellow` | Gentle double - Kolkata |
| `Punjab` | Loud long blast |
| `Bollywood` | Famous "pom-pom-pa" |
| `TempleBell` | Ding dong |

Change in Inspector: `BusHornSystem → Current Melody`

---

## 📊 Performance Tips for 120 FPS

1. **Turn off** real-time shadows → use Baked lighting
2. **Reduce** WheelCollider count if needed (4 wheels enough)
3. **Disable** `BusAudioController` procedural horn during traffic
4. **Use** URP with no post-processing on low-end
5. **Object pool** passengers, traffic cars
6. **Profile** with `Ctrl+Shift+F` → look for spikes

---

## 🔗 Next Scripts to Build

Ready for next module? Say the word:
1. **🚌 Passenger System** - Spawn, sit, stand, fare calculation
2. **🚗 Traffic AI** - Indian cars, autos, bikes, signals
3. **🗺️ GPS Navigation** - Route following, next stop arrow
4. **💰 Career/Money System** - Salary, fines, upgrades
5. **📱 Main Menu** - Garage, city select, settings

---

*Code by Arena.ai - Indian Bus Simulator Dev Plan* 🇮🇳
