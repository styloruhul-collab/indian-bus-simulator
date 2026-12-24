@echo off
REM ============================================================
REM INDIAN BUS SIMULATOR - Build Script (Windows)
REM ============================================================

echo ==============================================
echo    INDIAN BUS SIMULATOR - BUILD SCRIPT
echo ==============================================
echo.

REM ---------- CONFIGURATION ----------
set UNITY_VERSION=2022.3.45f1
set PROJECT_PATH=%~dp0
set BUILD_PATH=%PROJECT_PATH%Builds

REM Find Unity
set UNITY_PATH=
if exist "C:\Program Files\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe" (
    set UNITY_PATH=C:\Program Files\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe
)
if exist "C:\Program Files\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe" (
    if "%UNITY_PATH%"=="" set UNITY_PATH=C:\Program Files\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe
)

REM Also check other common locations
if "%UNITY_PATH%"=="" (
    if exist "%USERPROFILE%\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe" (
        set UNITY_PATH=%USERPROFILE%\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe
    )
)

if "%UNITY_PATH%"=="" (
    echo ❌ Unity %UNITY_VERSION% not found!
    echo.
    echo Install from: https://unity.com/download
    echo Or set UNITY_PATH manually in this script.
    pause
    exit /b 1
)

echo 📦 Unity: %UNITY_PATH%
echo 📁 Project: %PROJECT_PATH%
echo.

REM ---------- CREATE BUILD FOLDER ----------
if not exist "%BUILD_PATH%" mkdir "%BUILD_PATH%"

REM ---------- BUILD APK ----------
echo 🔨 Building APK...
"%UNITY_PATH%" ^
    -batchmode ^
    -nographics ^
    -quit ^
    -projectPath "%PROJECT_PATH%" ^
    -buildTarget Android ^
    -executeMethod BuildScript.BuildAndroid ^
    -logFile "%BUILD_PATH%\build_apk.log"

if %ERRORLEVEL% EQU 0 (
    echo ✅ APK build SUCCESS!
) else (
    echo ❌ APK build FAILED!
    echo 📋 Check log: %BUILD_PATH%\build_apk.log
    pause
    exit /b 1
)

echo.

REM ---------- BUILD AAB ----------
echo 🔨 Building AAB (Play Store)...
"%UNITY_PATH%" ^
    -batchmode ^
    -nographics ^
    -quit ^
    -projectPath "%PROJECT_PATH%" ^
    -buildTarget Android ^
    -executeMethod BuildScript.BuildAndroidAAB ^
    -logFile "%BUILD_PATH%\build_aab.log"

if %ERRORLEVEL% EQU 0 (
    echo ✅ AAB build SUCCESS!
) else (
    echo ⚠️  AAB build failed (non-critical)
)

echo.
echo ==============================================
echo    BUILD COMPLETE!
echo ==============================================
echo.
echo 📱 APK: %BUILD_PATH%\*.apk
echo 📦 AAB: %BUILD_PATH%\*.aab
echo.
echo Install on phone: adb install Builds\IndianBusSimulator.apk
echo.
pause
