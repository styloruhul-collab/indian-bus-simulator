using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System;
using System.IO;
using System.Linq;

/// <summary>
/// INDIAN BUS SIMULATOR - Automated Build Script
/// Builds APK and AAB for Android
/// Run via: Unity -executeMethod BuildScript.BuildAndroid
/// </summary>
public class BuildScript
{
    // Build output paths
    private const string APK_PATH = "Builds/IndianBusSimulator_v";
    private const string AAB_PATH = "Builds/IndianBusSimulator_v";

    /// <summary>
    /// Build APK for testing
    /// </summary>
    public static void BuildAndroid()
    {
        string version = PlayerSettings.bundleVersion;
        string apkPath = $"{APK_PATH}{version}.apk";

        Debug.Log($"[Build] Starting Android APK build: {apkPath}");
        Debug.Log($"[Build] Version: {version}");

        // Configure build options
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = GetBuildScenes(),
            locationPathName = apkPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        // Configure Android settings
        ConfigureAndroidSettings();

        // Build
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] ✅ APK build SUCCESS!");
            Debug.Log($"[Build] Size: {summary.totalSize / (1024 * 1024)} MB");
            Debug.Log($"[Build] Time: {summary.totalTime}");
            Debug.Log($"[Build] Path: {apkPath}");

            // Copy to project root for easy access
            string rootPath = Path.Combine(Application.dataPath, "..", apkPath);
            string fullPath = Path.GetFullPath(rootPath);
            Debug.Log($"[Build] Full path: {fullPath}");
        }
        else
        {
            Debug.LogError($"[Build] ❌ APK build FAILED: {summary.result}");
            foreach (var error in report.steps.SelectMany(s => s.messages.Where(m => m.type == LogType.Error)))
            {
                Debug.LogError($"[Build] {error.content}");
            }
            EditorApplication.Exit(1);
        }
    }

    /// <summary>
    /// Build AAB for Play Store upload
    /// </summary>
    public static void BuildAndroidAAB()
    {
        string version = PlayerSettings.bundleVersion;
        string aabPath = $"{AAB_PATH}{version}.aab";

        Debug.Log($"[Build] Starting Android AAB build: {aabPath}");

        // Switch to AAB
        EditorUserBuildSettings.buildAppBundle = true;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = GetBuildScenes(),
            locationPathName = aabPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        ConfigureAndroidSettings();

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] ✅ AAB build SUCCESS!");
            Debug.Log($"[Build] Size: {summary.totalSize / (1024 * 1024)} MB");
        }
        else
        {
            Debug.LogError($"[Build] ❌ AAB build FAILED: {summary.result}");
            EditorApplication.Exit(1);
        }

        // Reset to APK mode
        EditorUserBuildSettings.buildAppBundle = false;
    }

    /// <summary>
    /// Build both APK and AAB
    /// </summary>
    public static void BuildAll()
    {
        Debug.Log("[Build] Building APK + AAB...");
        BuildAndroid();
        BuildAndroidAAB();
        Debug.Log("[Build] ✅ All builds complete!");
    }

    /// <summary>
    /// Clean build folder
    /// </summary>
    public static void CleanBuild()
    {
        string buildsPath = Path.Combine(Application.dataPath, "..", "Builds");
        if (Directory.Exists(buildsPath))
        {
            Directory.Delete(buildsPath, true);
            Debug.Log("[Build] Builds folder cleaned");
        }
        Directory.CreateDirectory(buildsPath);
    }

    // ========== CONFIGURATION ==========
    static string[] GetBuildScenes()
    {
        // Get all scenes from EditorBuildSettings
        return EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
    }

    static void ConfigureAndroidSettings()
    {
        Debug.Log("[Build] Configuring Android settings...");

        // Minimum API level (Android 10)
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;

        // Target API level (Android 14)
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

        // Scripting Backend: IL2CPP
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

        // ARM64 (required for Play Store)
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Graphics APIs: Vulkan primary, OpenGLES3 fallback
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
        {
            UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
        });

        // Orientation: Landscape
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        // Internet access required
        PlayerSettings.Android.forceInternetPermission = true;

        // APK expansion files (for large games)
        PlayerSettings.Android.useAPKExpansionFiles = false;

        // Managed stripping
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

        // Bundle identifier
        PlayerSettings.applicationIdentifier = "com.indianbussimulator.game";

        // Product name
        PlayerSettings.productName = "Indian Bus Simulator";
        PlayerSettings.companyName = "Indian Bus Simulator";

        Debug.Log("[Build] ✅ Android settings configured");
    }
}
