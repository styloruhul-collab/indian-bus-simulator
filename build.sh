#!/bin/bash
# ============================================================
# INDIAN BUS SIMULATOR - Automated Build Script
# Builds APK and AAB for Android
# ============================================================

set -e

echo "🇮🇳 =============================================="
echo "   INDIAN BUS SIMULATOR - BUILD SCRIPT"
echo " =============================================="

# ---------- CONFIGURATION ----------
UNITY_VERSION="2022.3.45f1"
PROJECT_PATH="$(cd "$(dirname "$0")" && pwd)"
BUILD_PATH="$PROJECT_PATH/Builds"
VERSION=$(grep -oP 'bundleVersion:\s*\K.*' "$PROJECT_PATH/ProjectSettings/ProjectSettings.asset" 2>/dev/null || echo "1.0.0")

# Find Unity installation
UNITY_PATH=""
UNITY_PATHS=(
    "$HOME/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity"
    "/opt/unity/Editor/Unity"
    "/usr/local/unity/Editor/Unity"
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
    # Try to find any Unity installation
    UNITY_PATH=$(find /opt /usr/local "$HOME" -name "Unity" -type f 2>/dev/null | head -1)
fi

if [ -z "$UNITY_PATH" ]; then
    echo "❌ Unity not found!"
    echo ""
    echo "Install Unity $UNITY_VERSION from:"
    echo "  https://unity.com/download"
    echo ""
    echo "Or set UNITY_PATH environment variable:"
    echo "  export UNITY_PATH=/path/to/Unity"
    echo ""
    echo "Then run this script again."
    exit 1
fi

echo "📦 Unity: $UNITY_PATH"
echo "📁 Project: $PROJECT_PATH"
echo "🏷️  Version: $VERSION"
echo ""

# ---------- CLEAN ----------
if [ "$1" = "clean" ] || [ "$1" = "--clean" ]; then
    echo "🧹 Cleaning build folder..."
    rm -rf "$BUILD_PATH"
    rm -rf "$PROJECT_PATH/Library/ShaderCache"
    echo "✅ Clean complete"
    echo ""
fi

mkdir -p "$BUILD_PATH"

# ---------- BUILD APK ----------
echo "🔨 Building APK..."
"$UNITY_PATH" \
    -batchmode \
    -nographics \
    -quit \
    -projectPath "$PROJECT_PATH" \
    -buildTarget Android \
    -executeMethod BuildScript.BuildAndroid \
    -logFile "$BUILD_PATH/build_apk.log"

if [ $? -eq 0 ]; then
    echo "✅ APK build SUCCESS!"
    APK_FILE=$(find "$BUILD_PATH" -name "*.apk" -type f | head -1)
    if [ -n "$APK_FILE" ]; then
        APK_SIZE=$(du -h "$APK_FILE" | cut -f1)
        echo "📱 APK: $APK_FILE ($APK_SIZE)"
    fi
else
    echo "❌ APK build FAILED!"
    echo "📋 Check log: $BUILD_PATH/build_apk.log"
    exit 1
fi

echo ""

# ---------- BUILD AAB ----------
echo "🔨 Building AAB (Play Store)..."
"$UNITY_PATH" \
    -batchmode \
    -nographics \
    -quit \
    -projectPath "$PROJECT_PATH" \
    -buildTarget Android \
    -executeMethod BuildScript.BuildAndroidAAB \
    -logFile "$BUILD_PATH/build_aab.log"

if [ $? -eq 0 ]; then
    echo "✅ AAB build SUCCESS!"
    AAB_FILE=$(find "$BUILD_PATH" -name "*.aab" -type f | head -1)
    if [ -n "$AAB_FILE" ]; then
        AAB_SIZE=$(du -h "$AAB_FILE" | cut -f1)
        echo "📦 AAB: $AAB_FILE ($AAB_SIZE)"
    fi
else
    echo "⚠️  AAB build failed (non-critical for testing)"
    echo "📋 Check log: $BUILD_PATH/build_aab.log"
fi

echo ""
echo "🇮🇳 =============================================="
echo "   BUILD COMPLETE!"
echo " =============================================="
echo ""
echo "📱 APK (for testing): Builds/*.apk"
echo "📦 AAB (for Play Store): Builds/*.aab"
echo ""
echo "To install on phone:"
echo "  adb install Builds/IndianBusSimulator_v$VERSION.apk"
echo ""
echo "To upload to Play Store:"
echo "  Go to https://play.google.com/console"
echo "  Upload the .aab file"
echo ""
