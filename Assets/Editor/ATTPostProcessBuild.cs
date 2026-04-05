#if UNITY_IOS
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

public static class ATTPostProcessBuild
{
    [PostProcessBuild(999)]
    private static void OnPostProcessBuild(BuildTarget buildTarget, string buildPath)
    {
        if (buildTarget != BuildTarget.iOS)
            return;

        Debug.Log("[ATTPostProcessBuild] Start: " + buildPath);

        AddInfoPlistValues(buildPath);
        AddLocalizedInfoPlistStrings(buildPath);
        AddATTFramework(buildPath);

        Debug.Log("[ATTPostProcessBuild] Finished");
    }

    private static void AddInfoPlistValues(string buildPath)
    {
        string infoPlistPath = Path.Combine(buildPath, "Info.plist");
        Debug.Log("[ATTPostProcessBuild] Info.plist path: " + infoPlistPath);

        var infoPlist = new PlistDocument();
        infoPlist.ReadFromFile(infoPlistPath);

        var root = infoPlist.root;
        root.SetString("CFBundleDisplayName", "Demon Slayer");
        root.SetString(
            "NSUserTrackingUsageDescription",
            "This identifier will be used to deliver ads tailored to your interests."
        );

        infoPlist.WriteToFile(infoPlistPath);
        Debug.Log("[ATTPostProcessBuild] Info.plist updated");
    }

    private static void AddLocalizedInfoPlistStrings(string buildPath)
    {
        string jaContent =
            "CFBundleDisplayName = \"無双鬼斬り\";\n" +
            "NSUserTrackingUsageDescription = \"あなたの好みに合わせた広告を表示するために使用されます\";\n";

        string enContent =
            "CFBundleDisplayName = \"Demon Slayer\";\n" +
            "NSUserTrackingUsageDescription = \"This identifier will be used to deliver ads tailored to your interests.\";\n";

        string jaFilePath = WriteInfoPlistStrings(buildPath, "ja", jaContent);
        string enFilePath = WriteInfoPlistStrings(buildPath, "en", enContent);

        AddLocalizedFileToXcodeProject(buildPath, "ja", jaFilePath);
        AddLocalizedFileToXcodeProject(buildPath, "en", enFilePath);
    }

    private static string WriteInfoPlistStrings(string buildPath, string languageCode, string content)
    {
        string lprojFolderName = languageCode + ".lproj";
        string lprojFolderPath = Path.Combine(buildPath, lprojFolderName);

        if (!Directory.Exists(lprojFolderPath))
        {
            Directory.CreateDirectory(lprojFolderPath);
            Debug.Log("[ATTPostProcessBuild] Created folder: " + lprojFolderPath);
        }

        string filePath = Path.Combine(lprojFolderPath, "InfoPlist.strings");
        File.WriteAllText(filePath, content, new UTF8Encoding(false));

        Debug.Log("[ATTPostProcessBuild] Wrote file: " + filePath);
        Debug.Log("[ATTPostProcessBuild] Exists? " + File.Exists(filePath));

        return lprojFolderName + "/InfoPlist.strings";
    }

    private static void AddLocalizedFileToXcodeProject(string buildPath, string languageCode, string relativePath)
    {
        string pbxProjectPath = PBXProject.GetPBXProjectPath(buildPath);

        var pbxProject = new PBXProject();
        pbxProject.ReadFromFile(pbxProjectPath);

        string mainTargetGuid = pbxProject.GetUnityMainTargetGuid();

        pbxProject.AddKnownRegion(languageCode);

        string fileGuid = pbxProject.FindFileGuidByProjectPath(relativePath);
        if (string.IsNullOrEmpty(fileGuid))
        {
            fileGuid = pbxProject.AddFile(relativePath, relativePath, PBXSourceTree.Source);
            Debug.Log("[ATTPostProcessBuild] Added file to project: " + relativePath);
        }

        pbxProject.AddFileToBuild(mainTargetGuid, fileGuid);
        pbxProject.WriteToFile(pbxProjectPath);

        Debug.Log("[ATTPostProcessBuild] Added file to build: " + relativePath);
    }

    private static void AddATTFramework(string buildPath)
    {
        string pbxProjectPath = PBXProject.GetPBXProjectPath(buildPath);

        var pbxProject = new PBXProject();
        pbxProject.ReadFromFile(pbxProjectPath);

        string mainTargetGuid = pbxProject.GetUnityMainTargetGuid();
        string frameworkTargetGuid = pbxProject.GetUnityFrameworkTargetGuid();

        pbxProject.AddFrameworkToProject(mainTargetGuid, "AppTrackingTransparency.framework", false);
        pbxProject.AddFrameworkToProject(frameworkTargetGuid, "AppTrackingTransparency.framework", false);

        pbxProject.WriteToFile(pbxProjectPath);
        Debug.Log("[ATTPostProcessBuild] Added ATT framework");
    }
}
#endif