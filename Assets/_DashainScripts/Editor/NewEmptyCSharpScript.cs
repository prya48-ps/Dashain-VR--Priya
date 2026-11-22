using UnityEditor;
using UnityEngine;

public class ConvertMaterialsToStandard
{
    [MenuItem("Tools/Convert URP Materials to Standard")]
    public static void Convert()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            // Check if this is a material variant (has a parent)
            SerializedObject so = new SerializedObject(mat);
            SerializedProperty parentProp = so.FindProperty("m_Parent");
            if (parentProp != null && parentProp.objectReferenceValue != null)
            {
                Debug.Log($"⏭️ Skipping Material Variant: {path}");
                continue;
            }

            if (mat.shader.name.Contains("Universal Render Pipeline"))
            {
                mat.shader = Shader.Find("Standard");
                Debug.Log($"✅ Converted: {path}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("🎉 Finished converting URP materials to Standard (excluding variants).");
    }
}
