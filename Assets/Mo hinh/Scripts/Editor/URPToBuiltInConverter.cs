using UnityEngine;
using UnityEditor;

public class URPToBuiltInConverter : EditorWindow
{
    [MenuItem("Tools/Convert URP Materials to Standard")]
    public static void ConvertMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");

        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat != null && mat.shader != null)
            {
                string shaderName = mat.shader.name;

                // Kiểm tra shader URP phổ biến
                if (shaderName.Contains("Universal Render Pipeline/Lit") ||
                    shaderName.Contains("Universal Render Pipeline/Simple Lit") ||
                    shaderName.Contains("Universal Render Pipeline/Unlit"))
                {
                    mat.shader = Shader.Find("Standard");
                    count++;
                }
            }
        }

        Debug.Log($"Converted {count} materials to Standard Shader!");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
