using System.IO;
using UnityEditor;
using UnityEngine;


public class FileResourceController
{
    public static void SaveStringToFile(string content, string filename)
    {
        string path = Path.Combine(GetResourcePath(), filename + ".txt");
        File.WriteAllText(path, content);
        AssetDatabase.Refresh();
    }

    public static string LoadStringFromFile(string filename)
    {
        TextAsset json = Resources.Load<TextAsset>(filename);
        if (json != null)
        {
            return json.text;
        }

        Debug.LogWarning("There is no Json config. It will be created after closing the node editor window");
        return string.Empty;
    }

    private static string GetResourcePath()
    {
        string[] resourceFolders = AssetDatabase.FindAssets("t:folder", new[] { "Assets" });
        foreach (string folder in resourceFolders)
        {
            string path = AssetDatabase.GUIDToAssetPath(folder);
            if (Path.GetFileName(path) == "Resources")
            {
                return path;
            }
        }

        return null;
    }
}