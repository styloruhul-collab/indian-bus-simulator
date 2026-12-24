#!/bin/bash
# ============================================================
# INDIAN BUS SIMULATOR - COMPLETE SETUP & BUILD SCRIPT
# One-command setup: installs Unity, creates project, builds APK
# ============================================================

set -e

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${CYAN}"
echo "╔══════════════════════════════════════════════════════════╗"
echo "║       🇮🇳 INDIAN BUS SIMULATOR - SETUP & BUILD          ║"
echo "║          Complete One-Command Installation               ║"
echo "╚══════════════════════════════════════════════════════════╝"
echo -e "${NC}"

# ---------- CONFIGURATION ----------
UNITY_VERSION="2022.3.45f1"
PROJECT_DIR="$(cd "$(dirname "$0")" && pwd)"
BUILD_DIR="$PROJECT_DIR/Builds"
INSTALL_DIR="$HOME/Unity"

# Detect OS
OS="unknown"
if [[ "$OSTYPE" == "linux-gnu"* ]]; then
    OS="linux"
elif [[ "$OSTYPE" == "darwin"* ]]; then
    OS="macos"
elif [[ "$OSTYPE" == "msys" ]] || [[ "$OSTYPE" == "cygwin" ]]; then
    OS="windows"
fi

echo -e "${BLUE}📋 System: $OS${NC}"
echo -e "${BLUE}📁 Project: $PROJECT_DIR${NC}"
echo ""

# ---------- STEP 1: CHECK PREREQUISITES ----------
echo -e "${YELLOW}━━━ STEP 1: Checking Prerequisites ━━━${NC}"

check_command() {
    if command -v "$1" &> /dev/null; then
        echo -e "  ${GREEN}✅ $1 found${NC} ($(command -v $1))"
        return 0
    else
        echo -e "  ${RED}❌ $1 not found${NC}"
        return 1
    fi
}

MISSING=0

check_command "git" || MISSING=1
check_command "wget" || MISSING=1 || check_command "curl" || MISSING=1

if [ $MISSING -eq 1 ]; then
    echo ""
    echo -e "${RED}Missing prerequisites!${NC}"
    echo "Install with:"
    echo "  Ubuntu/Debian: sudo apt-get install git wget curl"
    echo "  macOS: brew install git wget curl"
    echo "  Windows: Install from https://git-scm.com"
    exit 1
fi

echo -e "${GREEN}✅ All prerequisites met!${NC}"
echo ""

# ---------- STEP 2: INSTALL UNITY ----------
echo -e "${YELLOW}━━━ STEP 2: Checking Unity Installation ━━━${NC}"

UNITY_PATH=""
UNITY_PATHS=(
    "$INSTALL_DIR/Hub/Editor/$UNITY_VERSION/Editor/Unity"
    "$HOME/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity"
    "/opt/unity/Editor/Unity"
    "/Applications/Unity/Hub/Editor/$UNITY_VERSION/Unity.app/Contents/MacOS/Unity"
    "C:/Program Files/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity.exe"
)

for path in "${UNITY_PATHS[@]}"; do
    if [ -f "$path" ]; then
        UNITY_PATH="$path"
        break
    fi
done

if [ -z "$UNITY_PATH" ]; then
    echo -e "${RED}Unity $UNITY_VERSION not found!${NC}"
    echo ""
    echo -e "${CYAN}Option A: Install Unity Hub (Recommended)${NC}"
    echo "  1. Download: https://unity.com/download"
    echo "  2. Install Unity Hub"
    echo "  3. Open Unity Hub → Install → $UNITY_VERSION"
    echo "  4. Check: Android Build Support + Android SDK & NDK"
    echo "  5. Run this script again"
    echo ""
    echo -e "${CYAN}Option B: Install via command line${NC}"

    if [ "$OS" = "linux" ]; then
        echo "  wget https://hub.unity3d.com/linux/repos/deb/pool/main/u/unity-editor/unity-editor_${UNITY_VERSION}_amd64.deb"
        echo "  sudo dpkg -i unity-editor_*.deb"
    elif [ "$OS" = "macos" ]; then
        echo "  Download from: https://unity.com/download"
    fi

    echo ""
    read -p "Press Enter after installing Unity, or Ctrl+C to quit..."
    echo ""

    # Re-check
    for path in "${UNITY_PATHS[@]}"; do
        if [ -f "$path" ]; then
            UNITY_PATH="$path"
            break
        fi
    done

    if [ -z "$UNITY_PATH" ]; then
        echo -e "${RED}Unity still not found. Please install and try again.${NC}"
        exit 1
    fi
fi

echo -e "${GREEN}✅ Unity found: $UNITY_PATH${NC}"
echo ""

# ---------- STEP 3: VERIFY PROJECT STRUCTURE ----------
echo -e "${YELLOW}━━━ STEP 3: Verifying Project Structure ━━━${NC}"

REQUIRED_FILES=(
    "Assets/Scripts/Vehicle/BusController.cs"
    "Assets/Scripts/Core/GameManager.cs"
    "Assets/Scripts/UI/BusUIController.cs"
    "Assets/Scripts/Editor/BuildScript.cs"
    "ProjectSettings/ProjectSettings.asset"
    "Packages/manifest.json"
)

ALL_OK=true
for file in "${REQUIRED_FILES[@]}"; do
    if [ -f "$PROJECT_DIR/$file" ]; then
        echo -e "  ${GREEN}✅ $file${NC}"
    else
        echo -e "  ${RED}❌ $file${NC}"
        ALL_OK=false
    fi
done

if [ "$ALL_OK" = false ]; then
    echo -e "${RED}Project structure incomplete!${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Project structure complete!${NC}"
echo ""

# ---------- STEP 4: CREATE SCENES (if missing) ----------
echo -e "${YELLOW}━━━ STEP 4: Creating Scene Placeholders ━━━${NC}"

SCENES=(
    "Assets/Scenes/Menu/MainMenu.unity"
    "Assets/Scenes/Cities/City_Delhi.unity"
    "Assets/Scenes/Cities/City_Mumbai.unity"
    "Assets/Scenes/Cities/City_Kolkata.unity"
    "Assets/Scenes/Cities/City_Bangalore.unity"
    "Assets/Scenes/Cities/City_Chennai.unity"
    "Assets/Scenes/Cities/City_Hyderabad.unity"
)

for scene in "${SCENES[@]}"; do
    mkdir -p "$(dirname "$PROJECT_DIR/$scene")"
    if [ ! -f "$PROJECT_DIR/$scene" ]; then
        # Create minimal Unity scene file
        cat > "$PROJECT_DIR/$scene" << 'SCENE_EOF'
%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!29 &1
OcclusionCullingSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 2
  m_OcclusionBakeSettings:
    smallestOccluder: 5
    smallestHole: 0.25
    backfaceThreshold: 100
  m_SceneGUID: 00000000000000000000000000000000
  m_OcclusionCullingData: {fileID: 0}
--- !u!104 &2
RenderSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 9
  m_Fog: 0
  m_FogColor: {r: 0.5, g: 0.5, b: 0.5, a: 1}
  m_FogMode: 3
  m_FogDensity: 0.01
  m_LinearFogStart: 0
  m_LinearFogEnd: 300
  m_AmbientSkyColor: {r: 0.212, g: 0.227, b: 0.259, a: 1}
  m_AmbientEquatorColor: {r: 0.114, g: 0.125, b: 0.133, a: 1}
  m_AmbientGroundColor: {r: 0.047, g: 0.043, b: 0.035, a: 1}
  m_AmbientIntensity: 1
  m_AmbientMode: 0
  m_SubtractiveShadowColor: {r: 0.42, g: 0.478, b: 0.627, a: 1}
  m_SkyboxMaterial: {fileID: 10304, guid: 0000000000000000f000000000000000, type: 0}
  m_HaloStrength: 0.5
  m_FlareStrength: 1
  m_FlareFadeSpeed: 3
  m_HaloTexture: {fileID: 0}
  m_SpotCookie: {fileID: 10001, guid: 0000000000000000e000000000000000, type: 0}
  m_DefaultReflectionMode: 0
  m_DefaultReflectionResolution: 128
  m_ReflectionBounces: 1
  m_ReflectionIntensity: 1
  m_CustomReflection: {fileID: 0}
  m_Sun: {fileID: 0}
  m_IndirectSpecularColor: {r: 0, g: 0, b: 0, a: 1}
  m_UseRadianceAmbientProbe: 0
--- !u!157 &3
LightmapSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 12
  m_GIWorkflowMode: 1
  m_GISettings:
    serializedVersion: 2
    m_BounceScale: 1
    m_IndirectOutputScale: 1
    m_AlbedoBoost: 1
    m_EnvironmentLightingMode: 0
    m_EnableBakedLightmaps: 1
    m_EnableRealtimeLightmaps: 0
  m_LightmapEditorSettings:
    serializedVersion: 12
    m_Resolution: 2
    m_BakeResolution: 40
    m_AtlasSize: 1024
    m_AO: 0
    m_AOMaxDistance: 1
    m_CompAOExponent: 1
    m_CompAOExponentDirect: 0
    m_ExtractAmbientOcclusion: 0
    m_Padding: 2
    m_LightmapParameters: {fileID: 0}
    m_LightmapsBakeMode: 1
    m_TextureCompression: 1
    m_FinalGather: 0
    m_FinalGatherFiltering: 1
    m_FinalGatherRayCount: 256
    m_ReflectionCompression: 2
    m_MixedBakeMode: 2
    m_BakeBackend: 1
    m_PVRSampling: 1
    m_PVRDirectSampleCount: 32
    m_PVRSampleCount: 512
    m_PVRBounces: 2
    m_PVREnvironmentSampleCount: 256
    m_PVREnvironmentReferencePointCount: 2048
    m_PVRFilteringMode: 1
    m_PVRDenoiserTypeDirect: 1
    m_PVRDenoiserTypeIndirect: 1
    m_PVRDenoiserTypeAO: 1
    m_PVRFilterTypeDirect: 0
    m_PVRFilterTypeIndirect: 0
    m_PVRFilterTypeAO: 0
    m_PVREnvironmentMIS: 1
    m_PVRCulling: 1
    m_PVRFilteringGaussRadiusDirect: 1
    m_PVRFilteringGaussRadiusIndirect: 5
    m_PVRFilteringGaussRadiusAO: 2
    m_PVRFilteringAtrousPositionSigmaDirect: 0.5
    m_PVRFilteringAtrousPositionSigmaIndirect: 2
    m_PVRFilteringAtrousPositionSigmaAO: 1
    m_ExportTrainingData: 0
    m_TrainingDataDestination: TrainingData
    m_LightProbeSampleCountMultiplier: 4
  m_LightingDataAsset: {fileID: 0}
  m_LightingSettings: {fileID: 0}
--- !u!196 &4
NavMeshSettings:
  serializedVersion: 2
  m_ObjectHideFlags: 0
  m_BuildSettings:
    serializedVersion: 3
    agentTypeID: 0
    agentRadius: 0.5
    agentHeight: 2
    agentSlope: 45
    agentClimb: 0.4
    ledgeDropHeight: 0
    maxJumpAcrossDistance: 0
    minRegionArea: 2
    manualCellSize: 0
    cellSize: 0.16666667
    manualTileSize: 0
    tileSize: 256
    buildHeightMesh: 0
    maxJobWorkers: 0
    preserveTilesOutsideBounds: 0
    debug:
      m_Flags: 0
  m_NavMeshData: {fileID: 0}
--- !u!1 &100
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 101}
  - component: {fileID: 102}
  m_Layer: 0
  m_Name: Main Camera
  m_TagString: MainCamera
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &101
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 100}
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 1, z: -10}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_RootOrder: 0
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!20 &102
Camera:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 100}
  m_Enabled: 1
  serializedVersion: 2
  m_ClearFlags: 1
  m_BackGroundColor: {r: 0.19215687, g: 0.3019608, b: 0.4745098, a: 0}
  m_projectionMatrixMode: 1
  m_GateFitMode: 2
  m_FOVAxisMode: 0
  m_Iso: 200
  m_ShutterSpeed: 0.005
  m_Aperture: 16
  m_FocusDistance: 10
  m_FocalLength: 50
  m_BladeCount: 5
  m_Curvature: {x: 2, y: 11}
  m_BarrelClipping: 0.25
  m_Anamorphism: 0
  m_SensorSize: {x: 36, y: 24}
  m_LensShift: {x: 0, y: 0}
  m_NormalizedViewPortRect:
    serializedVersion: 2
    x: 0
    y: 0
    width: 1
    height: 1
  near clip plane: 0.3
  far clip plane: 1000
  field of view: 60
  orthographic: 0
  orthographic size: 5
  m_Depth: -1
  m_CullingMask:
    serializedVersion: 2
    m_Bits: 4294967295
  m_RenderingPath: -1
  m_TargetTexture: {fileID: 0}
  m_TargetDisplay: 0
  m_TargetEye: 3
  m_HDR: 1
  m_AllowMSAA: 1
  m_AllowDynamicResolution: 0
  m_ForceIntoRT: 0
  m_OcclusionCulling: 1
  m_StereoConvergence: 10
  m_StereoSeparation: 0.022
--- !u!1 &200
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 201}
  - component: {fileID: 202}
  m_Layer: 0
  m_Name: Directional Light
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &201
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 200}
  m_LocalRotation: {x: 0.40821788, y: -0.23456968, z: 0.10938163, w: 0.8754261}
  m_LocalPosition: {x: 0, y: 3, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_RootOrder: 1
  m_LocalEulerAnglesHint: {x: 50, y: -30, z: 0}
--- !u!108 &202
Light:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 200}
  m_Enabled: 1
  serializedVersion: 10
  m_Type: 1
  m_Shape: 0
  m_Color: {r: 1, g: 0.95686275, b: 0.8392157, a: 1}
  m_Intensity: 1.2
  m_Range: 10
  m_SpotAngle: 30
  m_InnerSpotAngle: 21.80208
  m_CookieSize: 10
  m_Shadows:
    m_Type: 2
    m_Resolution: -1
    m_CustomResolution: -1
    m_Strength: 1
    m_Bias: 0.05
    m_NormalBias: 0.4
    m_NearPlane: 0.2
    m_CullingMatrixOverride:
      e00: 1
      e01: 0
      e02: 0
      e03: 0
      e10: 0
      e11: 1
      e12: 0
      e13: 0
      e20: 0
      e21: 0
      e22: 1
      e23: 0
      e30: 0
      e31: 0
      e32: 0
      e33: 1
    m_UseCullingMatrixOverride: 0
  m_Cookie: {fileID: 0}
  m_DrawHalo: 0
  m_Flare: {fileID: 0}
  m_RenderMode: 0
  m_CullingMask:
    serializedVersion: 2
    m_Bits: 4294967295
  m_RenderingLayerMask: 1
  m_Lightmapping: 4
  m_LightShadowCasterMode: 0
  m_AreaSize: {x: 1, y: 1}
  m_BounceIntensity: 1
  m_ColorTemperature: 6570
  m_UseColorTemperature: 0
  m_BoundingSphereOverride: {x: 0, y: 0, z: 0, w: 0}
  m_UseBoundingSphereOverride: 0
  m_UseViewFrustumForShadowCasterCull: 1
  m_ShadowRadius: 0
  m_ShadowAngle: 0
SCENE_EOF
        echo -e "  ${GREEN}✅ Created $scene${NC}"
    else
        echo -e "  ${BLUE}⏭️  $scene exists${NC}"
    fi
done

echo ""

# ---------- STEP 5: BUILD APK ----------
echo -e "${YELLOW}━━━ STEP 5: Building APK ━━━${NC}"
echo ""
echo -e "${CYAN}Building Android APK... (this may take 10-30 minutes)${NC}"
echo ""

mkdir -p "$BUILD_DIR"

# Run Unity build
"$UNITY_PATH" \
    -batchmode \
    -nographics \
    -quit \
    -projectPath "$PROJECT_DIR" \
    -buildTarget Android \
    -executeMethod BuildScript.BuildAndroid \
    -logFile "$BUILD_DIR/build.log" \
    2>&1 | tee "$BUILD_DIR/build_console.log"

BUILD_EXIT=$?

if [ $BUILD_EXIT -eq 0 ]; then
    echo ""
    echo -e "${GREEN}╔══════════════════════════════════════════════════════════╗"
    echo -e "║           ✅ BUILD SUCCESSFUL!                           ║"
    echo -e "╚══════════════════════════════════════════════════════════╝${NC}"
    echo ""

    # Find APK
    APK_FILE=$(find "$BUILD_DIR" -name "*.apk" -type f 2>/dev/null | head -1)
    if [ -n "$APK_FILE" ]; then
        APK_SIZE=$(du -h "$APK_FILE" | cut -f1)
        echo -e "${GREEN}📱 APK Built:${NC} $APK_FILE ($APK_SIZE)"
        echo ""
        echo -e "${CYAN}To install on phone:${NC}"
        echo "  adb install \"$APK_FILE\""
        echo ""
        echo -e "${CYAN}Or transfer to phone and tap to install${NC}"
    fi

    # Find AAB
    AAB_FILE=$(find "$BUILD_DIR" -name "*.aab" -type f 2>/dev/null | head -1)
    if [ -n "$AAB_FILE" ]; then
        AAB_SIZE=$(du -h "$AAB_FILE" | cut -f1)
        echo -e "${GREEN}📦 AAB Built:${NC} $AAB_FILE ($AAB_SIZE)"
        echo -e "  Upload to Play Store: https://play.google.com/console"
    fi

    echo ""
    echo -e "${CYAN}📋 Build log:${NC} $BUILD_DIR/build.log"
    echo ""

else
    echo ""
    echo -e "${RED}╔══════════════════════════════════════════════════════════╗"
    echo -e "║           ❌ BUILD FAILED                               ║"
    echo -e "╚══════════════════════════════════════════════════════════╝${NC}"
    echo ""
    echo -e "${YELLOW}Check log:${NC} $BUILD_DIR/build.log"
    echo ""
    echo -e "${CYAN}Common fixes:${NC}"
    echo "  1. Open project in Unity Editor first (File → Open)"
    echo "  2. Let Unity import all assets (wait 5-10 minutes)"
    echo "  3. File → Build Settings → Switch to Android"
    echo "  4. Edit → Preferences → Android SDK path set correctly"
    echo "  5. Run this script again"
    echo ""
    exit 1
fi

echo -e "${CYAN}🇮🇳 Indian Bus Simulator - Build Complete!${NC}"
