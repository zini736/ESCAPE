using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

internal static class EndingDescriptionFontSetup
{
    private const string SourcePath = "Assets/Fonts/NotoSansCJKsc-Regular.otf";
    private const string AssetPath = "Assets/Fonts/Noto Sans SC SDF.asset";

    [MenuItem("Tools/Ending Description/Apply Noto Sans SC")]
    private static void Apply()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null || EditorUtility.IsPersistent(selected) ||
            !selected.scene.IsValid() || selected.name != "EndingDescription" ||
            selected.transform.parent?.name != "CapturedPanel" ||
            selected.transform.parent.parent?.name != "Canvas" ||
            !selected.TryGetComponent(out TextMeshProUGUI description))
        {
            Debug.LogError("Select Canvas > CapturedPanel > EndingDescription in the Hierarchy.");
            return;
        }

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Exit Play Mode before applying the font.");
            return;
        }

        Font source = AssetDatabase.LoadAssetAtPath<Font>(SourcePath);
        if (source == null)
        {
            Debug.LogError($"Missing source font at {SourcePath}.");
            return;
        }

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
        if (font == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(AssetPath) != null)
            {
                Debug.LogError($"The destination is already in use: {AssetPath}.");
                return;
            }

            font = TMP_FontAsset.CreateFontAsset(source, 64, 8, GlyphRenderMode.SDFAA,
                1024, 1024, AtlasPopulationMode.Dynamic, true);
            if (font == null)
            {
                Debug.LogError("TextMeshPro could not create the dynamic font asset.");
                return;
            }

            font.name = "Noto Sans SC SDF";
            font.material.name = font.name + " Material";
            font.atlasTexture.name = font.name + " Atlas";
            AssetDatabase.CreateAsset(font, AssetPath);
            AssetDatabase.AddObjectToAsset(font.material, font);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssetIfDirty(font);
        }

        if (font.atlasPopulationMode != AtlasPopulationMode.Dynamic ||
            font.sourceFontFile != source)
        {
            Debug.LogError($"The existing font asset at {AssetPath} has a different source or atlas mode.");
            return;
        }

        if (!font.TryAddCharacters("中文显示测试，。", out string missingCharacters))
        {
            Debug.LogError($"TextMeshPro could not add these test glyphs: {missingCharacters}", selected);
            return;
        }

        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssetIfDirty(font);
        Undo.RecordObject(description, "Apply Noto Sans SC to EndingDescription");
        description.font = font;
        description.fontSharedMaterial = font.material;
        PrefabUtility.RecordPrefabInstancePropertyModifications(description);
        EditorSceneManager.MarkSceneDirty(selected.scene);
        Debug.Log("Applied Noto Sans SC. Preview CapturedPanel in Game view and save the scene.", selected);
    }
}
