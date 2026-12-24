# 🔊 SOUND PACK SOURCES - Indian Bus Simulator
## Where to Get Real Engine, Horn & Ambience Sounds

---

## 🎯 SOUND CATEGORIES NEEDED

| Category | Count | Priority |
|----------|-------|----------|
| Engine Sounds | 8-10 | 🔴 CRITICAL |
| Horn Melodies | 9 | 🔴 CRITICAL |
| Air Brakes | 3 | 🔴 CRITICAL |
| City Ambience | 6 | 🟡 HIGH |
| UI Sounds | 10 | 🟡 HIGH |
| Music | 2-3 | 🟢 MEDIUM |
| Voice/Announcements | 5 | 🟢 MEDIUM |

---

## 🆓 FREE SOURCES

### 1. Freesound.org (BEST FREE SOURCE)
**URL:** https://freesound.org

**Search Terms:**
```
Engine Sounds:
- "diesel engine idle"
- "bus engine start"
- "truck engine running"
- "air brake hiss"

Horns:
- "truck horn"
- "bus horn"
- "air horn"
- "vehicle horn india"

Ambience:
- "india traffic"
- "indian street"
- "delhi traffic"
- "mumbai street"
- "indian market"

UI:
- "button click"
- "menu select"
- "notification ding"
- "cash register"
```

**License:** Check each sound (CC0 = free commercial, CC-BY = credit needed)

**Recommended:**
- `diesel-engine-idle-loop` (CC0)
- `air-brake-release` (CC0)
- `truck-horn-short` (CC0)

---

### 2. Kenney.nl (CC0 - Completely Free)
**URL:** https://kenney.nl/assets/audio

**Available:**
- UI Sounds pack (buttons, notifications)
- Impact sounds
- License: **CC0 - No attribution needed!**

---

### 3. Mixkit.co (Free for Commercial)
**URL:** https://mixkit.co/free-sound-effects/

**Available:**
- Vehicle sounds
- UI sounds
- Ambience
- License: Free commercial use

---

### 4. pixabay.com/sound-effects (Free)
**URL:** https://pixabay.com/sound-effects/

**Search:**
```
- "engine"
- "horn"
- "india"
- "traffic"
- "bus"
```
**License:** Free commercial use, no attribution

---

## 💰 PAID SOURCES (Professional Quality)

### 1. SoundSnap ($15/month or pay-per-download)
**URL:** https://www.soundsnap.com

**Quality:** ⭐⭐⭐⭐⭐
**Best for:** Engine sounds, horns, air brakes

**Search:**
```
- "bus engine"
- "diesel engine loop"
- "air horn"
- "air brake"
- "indian traffic ambience"
```

**Approx Cost:** $5-15 per sound

---

### 2. AudioJungle (Envato) ($2-10 per sound)
**URL:** https://audiojungle.net

**Quality:** ⭐⭐⭐⭐⭐
**Best for:** Music, ambience, effects

**Search:**
```
- "indian street ambience"
- "delhi traffic"
- "bollywood music loop"
- "indian horn"
```

**Approx Cost:** $2-10 per sound

---

### 3. Epidemic Sound ($15/month)
**URL:** https://www.epidemicsound.com

**Quality:** ⭐⭐⭐⭐⭐
**Best for:** Music (menu, loading, gameplay)
**License:** Unlimited use with subscription

---

### 4. Game Audio Market ($5-50 per pack)
**URL:** https://gamedevmarket.net/resources/audio

**Best for:** Game-specific sound packs
**Search:** "vehicle sounds", "racing sounds", "city ambience"

---

## 🎵 INDIAN HORN MELODIES - How to Create

### Option A: Record Real Horns (Best Authenticity)
```
Equipment needed:
- Smartphone recorder
- Go to any Indian bus stand/traffic
- Record 10-15 different horns
- Clean up in Audacity (free)
```

**Recording Locations:**
- Bus stands (BEST, KSRTC depots)
- Traffic signals
- National highways
- Market areas

**Tips:**
- Record at least 5 seconds per horn
- Get close but safe distance
- Record during busy hours for variety
- Multiple takes of same horn

---

### Option B: Synthesize with Software (Already Built!)
Our `BusHornSystem.cs` already generates procedural horns:

**Included Melodies:**
1. Standard beep-beep
2. Bombay wailing
3. Delhi DTC two-tone
4. Karnataka musical
5. Kerala soft melodic
6. Tamil rapid beeps
7. Bengal gentle double
8. Punjab long blast
9. Bollywood "pom-pom-pa"

**To use:** No audio files needed! Just attach `BusHornSystem.cs`.

---

### Option C: Use Existing Horn Sounds

**Freesound.org searches:**
```
- "indian truck horn"
- "air horn blast"
- "musical horn"
- "truck horn melody"
```

**Recommended files to look for:**
- `air-horn-long.wav`
- `truck-horn-musical.wav`
- `vehicle-horn-india.wav`

---

### Option D: Record Your Own (Easiest)

**Using phone:**
1. Find a truck/bus with musical horn
2. Record 3-5 seconds
3. Transfer to computer
4. Trim in Audacity (free)
5. Export as .wav or .mp3
6. Import to Unity

---

## 🔧 RECOMMENDED SOUND PACKS

### Complete Pack (₹2,000-5,000)
**Buy from AudioJungle:**
| Sound | Search Term | Est. Price |
|-------|-------------|------------|
| Diesel engine loop | "diesel engine idle loop" | $5 |
| Engine start | "engine start stop" | $4 |
| Air brake | "air brake release" | $3 |
| Horn x5 | "truck horn variety" | $8 |
| Indian traffic | "indian street ambience" | $6 |
| UI sounds | "game UI pack" | $5 |
| Menu music | "indian fusion loop" | $8 |
| **Total** | | **~$40 (₹3,500)** |

---

### Budget Pack (₹0-500)
**Free sources only:**
| Sound | Source | Cost |
|-------|--------|------|
| Engine | Freesound.org | Free |
| Horns | Procedural (code) | Free |
| Air brakes | Freesound.org | Free |
| Ambience | Pixabay | Free |
| UI | Kenney.nl | Free |
| Music | Pixabay | Free |
| **Total** | | **₹0** |

---

## 📁 UNITY IMPORT SETTINGS

### Import Procedure
```
1. Drag .wav/.mp3 files to Assets/Audio/
2. Select each clip in Inspector:
   - Load Type: Compressed In Memory (short sounds)
   - Load Type: Streaming (music, ambience)
   - Compression: Vorbis (quality 70)
   - Force to Mono: ✅ (for mono sounds)
   - Load In Background: ✅
```

### Audio Source Setup (Unity)
```
Engine Sound:
- Loop: ✅
- Play On Awake: ✅
- Spatial Blend: 0.4 (3D)
- Doppler Level: 0
- Min Distance: 5
- Max Distance: 50

Horn Sound:
- Loop: ❌
- Spatial Blend: 0.7 (3D)
- Max Distance: 80

Ambience:
- Loop: ✅
- Spatial Blend: 0 (2D)
- Volume: 0.3
```

---

## 📋 COMPLETE SOUND CHECKLIST

### Engine (8 sounds)
- [ ] Engine idle loop
- [ ] Engine running loop
- [ ] Engine start
- [ ] Engine stop
- [ ] Engine rev up
- [ ] Engine rev down
- [ ] Engine knock/diesel clatter
- [ ] Engine off (silence ambience)

### Horns (9 sounds)
- [ ] Standard beep-beep
- [ ] Bombay wailing
- [ ] Delhi two-tone
- [ ] Karnataka musical
- [ ] Kerala melodic
- [ ] Tamil rapid
- [ ] Bengal gentle
- [ ] Punjab long
- [ ] Bollywood pom-pom-pa

### Brakes & Mechanical (5 sounds)
- [ ] Air brake hiss (release)
- [ ] Air brake apply
- [ ] Service brake squeal
- [ ] Handbrake ratchet
- [ ] Door open/close

### City Ambience (6 sounds)
- [ ] City day (horns, vendors, traffic)
- [ ] City night (crickets, distant traffic)
- [ ] Rain (light)
- [ ] Rain (heavy)
- [ ] Traffic jam (honking)
- [ ] Market (crowd, vendors)

### UI (10 sounds)
- [ ] Button click
- [ ] Button hover
- [ ] Menu open/close
- [ ] Notification ding
- [ ] Cash register (money)
- [ ] Error/fail
- [ ] Success/level up
- [ ] Purchase
- [ ] Warning beep
- [ ] Page swipe

### Music (3 sounds)
- [ ] Menu music loop (Indian fusion)
- [ ] Loading music (calm)
- [ ] Gameplay music (subtle, optional)

### Voice (5 sounds)
- [ ] "Next stop: [name]" (Hindi)
- [ ] "Ticket! Ticket!"
- [ ] "All seats full"
- [ ] "Mind the gap"
- [ ] "Thank you, come again"

---

## 🎙️ VOICE RECORDING

### DIY Voice (Free)
**Equipment:**
- Smartphone (good enough)
- Quiet room
- Free app: "Voice Recorder" or Audacity

**Record:**
```
"अगला स्टॉप: हावड़ा पुल" (Next stop: Howrah Bridge)
"टिकट! टिकट!" (Ticket! Ticket!)
"सब जगह भर है" (All seats full)
"धन्यवाद, फिर आइए" (Thank you, come again)
```

**Hire Voice Actor:**
- **Fiverr:** ₹500-2,000 for 5 lines
- **Upwork:** ₹1,000-5,000 for professional
- **Local:** Hindi voice artists on Instagram

---

## ⚡ QUICK START (Do This Today)

1. **Horns:** Use procedural system (already built) ✅
2. **Engine:** Download 2 loops from Freesound.org
3. **Air brake:** Search "air brake" on Freesound
4. **Ambience:** Download "india traffic" from Pixabay
5. **UI:** Download Kenney UI pack (free)
6. **Import** all to `Assets/Audio/`

**Estimated Time:** 2 hours
**Estimated Cost:** ₹0

---

*Sound Pack Sources Guide - Indian Bus Simulator* 🔊🇮🇳
