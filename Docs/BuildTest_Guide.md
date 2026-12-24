# 📱 BUILD & TEST GUIDE - Indian Bus Simulator
## Complete APK Building, Testing & Play Store Upload

---

## 🔧 PART 1: UNITY SETUP FOR ANDROID

### Prerequisites
```
Install these FIRST:

1. Unity Hub: https://unity.com/download
2. Unity 2022.3 LTS (or Unity 6)
   - Module: Android Build Support
   - Module: Android SDK & NDK Tools
   - Module: OpenJDK

3. Android Studio (for SDK tools):
   https://developer.android.com/studio

4. Java JDK 17:
   https://adoptium.net/
```

### Unity Android Setup
```
1. Open Unity Hub → Install Unity 2022.3 LTS
2. During install, check:
   ✅ Android Build Support
   ✅ Android SDK & NDK Tools
   ✅ OpenJDK

3. Open Project:
   - Unity Hub → Open → Select IndianBusSimulator folder
   - Wait for import (5-10 minutes first time)
```

---

## ⚙️ PART 2: PROJECT SETTINGS

### File → Build Settings
```
Platform: Android
[Switch Platform] ← Click this!

Scenes in Build:
  ☑ Assets/Scenes/Menu/MainMenu.unity
  ☑ Assets/Scenes/Cities/City_Delhi.unity
  ☑ Assets/Scenes/Cities/City_Mumbai.unity
  ☑ Assets/Scenes/Cities/City_Kolkata.unity
  ☑ Assets/Scenes/Cities/City_Bangalore.unity
  ☑ Assets/Scenes/Cities/City_Chennai.unity
  ☑ Assets/Scenes/Cities/City_Hyderabad.unity

Texture Compression: ASTC
Use HarmonyOS: ❌
```

### Player Settings (Edit → Project Settings → Player)
```
=== COMPANY & PRODUCT ===
Company Name: YourStudioName
Product Name: Indian Bus Simulator
Version: 1.0.0
Bundle Identifier: com.yourstudio.indianbussimulator

=== ICON ===
- Upload 512x512 icon
- Generate all sizes

=== OTHER SETTINGS ===
Color Space: Linear
Splash Image: Custom (your logo)
=== RESOLUTION & PRESENTATION ===
Default Orientation: Landscape Left
Allowed Orientations:
  ☑ Landscape Left
  ☑ Landscape Right
  ☐ Portrait
  ☐ Portrait Upside Down

=== OPTIMIZATION ===
Managed Stripping Level: Medium
Code Optimization: IL2CPP
Scripting Backend: IL2CPP
Api Compatibility Level: .NET Standard 2.1

=== ANDROID ===
Minimum API Level: Android 10.0 (API 29)
Target API Level: Android 14.0 (API 34)
Preferred install location: Automatic
Internet Access: Require
Write Permission: External (Internal if no save files)

=== GRAPHICS ===
Auto Graphics API: ❌
Graphics APIs:
  - Vulkan (top - primary)
  - OpenGLES3 (fallback)

=== ARM ===
ARMv7: ❌ (deprecated)
ARM64: ✅ (required for Play Store!)
```

### Quality Settings (Edit → Project Settings → Quality)
```
Create 3 levels:

Level 0: "Low"
  - Shadows: No Shadows
  - Texture Quality: Half Res
  - Anisotropic: Disable
  - Anti-Aliasing: None
  - VSync: Don't Sync
  - Pixel Light Count: 0

Level 1: "Medium" (Default for mid-range)
  - Shadows: Hard Only, 512, 1 cascade
  - Texture Quality: Full Res
  - Anisotropic: Per Texture
  - Anti-Aliasing: 2x
  - VSync: Don't Sync
  - Pixel Light Count: 4

Level 2: "High" (For 120 FPS flagships)
  - Shadows: Soft Shadows, 2048, 2 cascades
  - Texture Quality: Full Res
  - Anisotropic: Force Enable
  - Anti-Aliasing: 2x (not 4x - saves FPS)
  - VSync: Don't Sync
  - Pixel Light Count: 8

Default: Medium
```

---

## 📦 PART 3: BUILD APK

### Method A: Unity Editor Build (Simplest)
```
1. File → Build Settings
2. Platform: Android ✅
3. Click [Build]
4. Choose save location:
   - Desktop or project folder
   - Name: IndianBusSimulator_v1.0.apk
5. Wait 5-15 minutes (first build)
6. Done! APK is ready
```

### Method B: Build App Bundle (For Play Store)
```
1. File → Build Settings
2. Click [Build App Bundle (.aab)]
3. Save: IndianBusSimulator_v1.0.aab
4. This is REQUIRED for Play Store upload
```

### Method C: Command Line Build (For CI/CD)
```bash
# Windows
Unity.exe -batchmode -quit -projectPath "C:\Projects\IndianBusSimulator" ^
  -buildTarget Android ^
  -executeMethod BuildScript.BuildAndroid

# Mac/Linux
unity-editor -batchmode -quit -projectPath "/path/to/project" ^
  -buildTarget Android ^
  -executeMethod BuildScript.BuildAndroid
```

### Build Troubleshooting
```
ERROR: "SDK not found"
→ Edit → Preferences → External Tools
→ Set Android SDK path (usually auto-detected)
→ Set JDK path
→ Set NDK path

ERROR: "Gradle build failed"
→ Clear Library folder: Delete /Library/
→ Reopen project
→ Or: File → Build Settings → Gradle → Regression

ERROR: "IL2CPP failed"
→ Ensure ARM64 is checked
→ Ensure IL2CPP backend selected
→ Reinstall Android module

BUILD SLOW (30+ min first time):
→ Normal! First build compiles everything
→ Subsequent builds: 3-5 minutes
```

---

## 📲 PART 4: INSTALL ON PHONE

### Enable Developer Mode
```
Android Phone:
1. Settings → About Phone
2. Tap "Build Number" 7 times
3. "You are now a developer!"
4. Settings → Developer Options
5. Enable: USB Debugging
6. Enable: Install via USB (if available)
```

### Install APK via USB
```
1. Connect phone via USB cable
2. On phone: Allow USB debugging (tap OK)
3. On computer:
   - Double-click the .apk file OR
   - Drag and drop to phone OR
   - Use ADB: adb install app.apk
4. On phone: Tap "Install"
5. Done! Open "Indian Bus Simulator"
```

### Install APK via Phone Storage
```
1. Transfer .apk to phone (USB, WhatsApp, Google Drive)
2. On phone: Open Files app
3. Navigate to .apk file
4. Tap → "Install"
5. If blocked: Settings → Security → "Unknown Sources" → Allow
6. Tap "Install" → "Open"
```

---

## 🧪 PART 5: TESTING

### Testing Checklist - Functional
```
□ App launches without crash
□ Main menu displays correctly
□ All buttons are tappable
□ Bus can be selected in garage
□ City can be selected
□ Scene loads (Delhi)
□ Bus starts moving (throttle works)
□ Steering works
□ Brakes work
□ Gears shift (1-6, R, N)
□ Horn plays sound
□ Headlights toggle
□ Indicators blink
□ Camera changes (C key/button)
□ Doors open/close
□ Passengers board
□ GPS shows next stop
□ Minimap displays
□ Money updates
□ Fines work (red light = ₹500)
□ Save works (close & reopen app)
□ Gyro steering works (if enabled)
```

### Testing Checklist - Performance
```
□ Frame rate: 120 FPS on flagship
□ Frame rate: 60 FPS on mid-range
□ No frame drops during gameplay
□ Memory usage < 500MB
□ No memory leaks (Profiler)
□ Battery drain < 15% in 30 minutes
□ No overheating
□ Loading time < 10 seconds
□ APK size < 200MB
```

### Test Devices (Minimum)
```
FLAGSHIPS (120 FPS target):
- Samsung Galaxy S23/S24
- OnePlus 11/12
- Google Pixel 8 Pro
- Xiaomi 14

MID-RANGE (60 FPS target):
- Samsung Galaxy A54
- OnePlus Nord 3
- Redmi Note 13 Pro
- Poco X6 Pro

LOW-END (30 FPS fallback):
- Samsung Galaxy A14
- Redmi 12
- Realme C55
```

### Using Unity Profiler
```
1. Connect phone via USB
2. Window → Analysis → Profiler
3. Select "Android" as target
4. Click "Play" on phone
5. Watch for:
   - CPU: Should be < 8ms (for 120 FPS)
   - GPU: Should be < 8ms
   - Memory: Should be stable
   - GC Alloc: Should be 0 during gameplay

COMMON ISSUES:
- High CPU → Reduce AI/traffic updates
- High GPU → Reduce shadow quality/draw distance
- GC Alloc spikes → Use object pooling
- Memory leak → Check for unclosed references
```

---

## 🐛 PART 6: COMMON BUGS & FIXES

### Crash on Launch
```
CAUSE: Missing scene in build
FIX: File → Build Settings → Add all scenes

CAUSE: Null reference in Awake
FIX: Check console for errors, fix null checks

CAUSE: IL2CPP stripping removed code
FIX: Add link.xml to preserve classes
```

### Black Screen
```
CAUSE: Camera not set up
FIX: Ensure MainCamera exists, tag as "MainCamera"

CAUSE: Lighting not baked
FIX: Window → Rendering → Generate Lighting
```

### Low FPS
```
CAUSE: Real-time shadows
FIX: Use baked shadows or reduce shadow distance

CAUSE: Too many draw calls
FIX: Enable GPU Instancing, use LOD

CAUSE: Post-processing
FIX: Disable Bloom/DOF on low-end

CAUSE: Texture size too large
FIX: Set max texture size to 1024 or 512
```

### Audio Not Playing
```
CAUSE: AudioListener missing
FIX: Add AudioListener to MainCamera

CAUSE: Audio clip not imported correctly
FIX: Check import settings, set to "Decompress on Load"
```

### Touch Not Working
```
CAUSE: EventSystem missing
FIX: Create → UI → Event System

CAUSE: Canvas not set to Screen Space
FIX: Canvas → Render Mode → Screen Space - Overlay

CAUSE: Button blocked by other UI
FIX: Check Canvas sorting order
```

### Save Not Working
```
CAUSE: PlayerPrefs blocked
FIX: Check Application.persistentDataPath

CAUSE: Encryption key mismatch
FIX: Ensure same key used for save/load
```

---

## 🚀 PART 7: PLAY STORE UPLOAD

### Step 1: Create Developer Account
```
1. Go to: https://play.google.com/console
2. Sign in with Google account
3. Pay $25 one-time registration fee
4. Complete developer profile:
   - Developer name
   - Email
   - Website (optional)
   - Phone number verification
```

### Step 2: Create App
```
1. Click "Create app"
2. App name: Indian Bus Simulator 3D
3. Game: Yes
4. Free: Yes
5. Default language: English (India)
6. Play App Signing: Enable (Google manages keys)
```

### Step 3: Store Listing
```
Upload:
□ App icon (512x512)
□ Feature graphic (1024x500)
□ Phone screenshots (minimum 2, upload 8)
□ Short description (80 chars)
□ Full description (4000 chars)
  (Copy from Docs/PlayStore_Listing.md)

Category: Game → Simulation → Vehicles
Content rating: Everyone (3+)
Contact email: your@email.com
Privacy policy URL: (required - use free generator)
```

### Step 4: Content Rating
```
Complete questionnaire:
- Violence: None
- Sexual content: None
- Language: None
- Controlled substances: None
- User-generated content: No
- Gambling: No
→ Rating: 3+ (Everyone)
```

### Step 5: Privacy Policy
```
Use free generator:
https://app.privacypolicygenerator.info/

Include:
- Data collection (none or minimal)
- Data usage
- Third-party services (AdMob, Firebase)
- Contact information
```

### Step 6: Data Safety
```
Declare:
- Personal info: Name (optional)
- App activity: Game progress
- Device IDs: For ads (if using AdMob)
- No data sold to third parties

Safety:
- Encrypted in transit: Yes
- Can request deletion: Yes
```

### Step 7: Upload Build
```
1. Create Release → Production
2. Upload .aab file (NOT .apk!)
3. Release name: "1.0.0"
4. Release notes: "Initial release!"
5. Countries: Select target countries
   - India (primary)
   - USA, UK, UAE, Singapore (Indian diaspora)
6. Click "Review release"
7. Click "Start rollout to production"
```

### Step 8: Review Timeline
```
Initial review: 1-7 days (sometimes longer)
Updates: Usually 24-48 hours
Rejection reasons:
- Missing privacy policy → Add it
- Broken functionality → Fix and rebuild
- Impersonation → Don't copy other apps
- Intellectual property → No real logos
```

---

## 📊 PART 8: POST-LAUNCH

### Monitor
```
Google Play Console:
- Installs and uninstalls
- Ratings and reviews
- Crash reports (ANR, crashes)
- Android Vitals (performance)
- Conversion funnel
```

### Update Cycle
```
Week 1: Fix critical bugs (quick updates)
Week 2: Add requested features
Month 1: New bus or route
Month 2: New city
Ongoing: Weekly events, new content
```

### Respond to Reviews
```
Reply to ALL reviews within 24 hours:
- 5 stars: "Thanks! 🙏"
- 4 stars: "Thanks! What can we improve?"
- 3 stars: "Sorry! Tell us the issue"
- 2 stars: "Sorry! We're fixing it"
- 1 star: "Sorry! Contact us at support@..."
```

---

## ⚡ QUICK BUILD COMMAND

```bash
# One-liner build (if Unity CLI set up)
# Replace paths as needed

# Windows
"C:\Program Files\Unity\Hub\Editor\2022.3.0f1\Editor\Unity.exe" ^
  -batchmode -quit ^
  -projectPath "C:\Projects\IndianBusSimulator" ^
  -buildTarget Android ^
  -executeMethod BuildScript.BuildAndroid

# Check build result
echo "Build complete! Check Builds/ folder"
```

---

## ✅ FINAL CHECKLIST BEFORE LAUNCH

```
PRE-BUILD:
□ All scenes added to Build Settings
□ IL2CPP + ARM64 enabled
□ Quality settings configured
□ Lighting baked
□ No console errors

BUILD:
□ APK builds without errors
□ APK size < 200MB
□ App launches on phone
□ No crashes during 30-min gameplay

TESTING:
□ All features work
□ 120 FPS on flagship
□ 60 FPS on mid-range
□ Save/Load works
□ Gyro works (if enabled)

PLAY STORE:
□ Developer account created
□ Store listing complete
□ Screenshots uploaded (8)
□ Content rating done
□ Privacy policy added
□ Data safety form complete
□ .aab uploaded
□ Review submitted

POST-LAUNCH:
□ Monitor crash reports
□ Reply to reviews
□ Plan first update
```

---

*Build & Test Guide - Indian Bus Simulator* 📱🇮🇳
