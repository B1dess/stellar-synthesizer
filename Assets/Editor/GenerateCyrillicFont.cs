using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// One-shot editor utility: generates a Noto Sans SDF font asset with Latin + Cyrillic glyphs
/// and sets it as the TMP default font.  Run via menu: Tools ► Generate Cyrillic Font.
/// </summary>
public static class GenerateCyrillicFont
{
    [MenuItem("Tools/Generate Cyrillic Font")]
    public static void Generate()
    {
        // 1. Load the source .ttf
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/NotoSans-Regular.ttf");
        if (font == null)
        {
            Debug.LogError("[GenerateCyrillicFont] NotoSans-Regular.ttf not found at Assets/Fonts/");
            return;
        }

        // 2. Build character set from unicode ranges (Latin + Cyrillic)
        // Latin + Cyrillic + Greek (for α β γ δ etc.)
        string characters = BuildCharacterString("0020-007E,00A0-00FF,0370-03FF,0400-04FF,0500-052F,2014-2014,25A1-25A1");

        // 3. Create the font asset
        string outputPath = "Assets/Fonts/NotoSans SDF.asset";
        var fontAsset = TMP_FontAsset.CreateFontAsset(font, 44, 5,
            GlyphRenderMode.SDFAA, 2048, 2048);

        if (fontAsset == null)
        {
            Debug.LogError("[GenerateCyrillicFont] Failed to create font asset.");
            return;
        }

        // 4. Add all Latin + Cyrillic characters
        fontAsset.TryAddCharacters(characters, out string missing);
        if (!string.IsNullOrEmpty(missing))
            Debug.LogWarning($"[GenerateCyrillicFont] {missing.Length} chars could not be added (usually fine).");

        // 5. Save asset
        AssetDatabase.CreateAsset(fontAsset, outputPath);

        // Save material as sub-asset
        if (fontAsset.material != null)
        {
            fontAsset.material.name = fontAsset.name + " Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, outputPath);
        }
        if (fontAsset.atlasTexture != null)
        {
            fontAsset.atlasTexture.name = fontAsset.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, outputPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 6. Set as TMP default font
        var tmpSettings = Resources.Load<TMP_Settings>("TMP Settings");
        if (tmpSettings != null)
        {
            var so = new SerializedObject(tmpSettings);
            var prop = so.FindProperty("m_defaultFontAsset");
            if (prop != null)
            {
                prop.objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(outputPath);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(tmpSettings);
                AssetDatabase.SaveAssets();
                Debug.Log("[GenerateCyrillicFont] Set as TMP default font.");
            }
        }
        else
        {
            Debug.LogWarning("[GenerateCyrillicFont] TMP Settings not found. Set the default font manually in Project Settings > TextMeshPro.");
        }

        Debug.Log($"[GenerateCyrillicFont] Done! Font asset saved at {outputPath}");
    }

    private static string BuildCharacterString(string ranges)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var range in ranges.Split(','))
        {
            var parts = range.Trim().Split('-');
            int start = System.Convert.ToInt32(parts[0], 16);
            int end = parts.Length > 1 ? System.Convert.ToInt32(parts[1], 16) : start;
            for (int i = start; i <= end; i++)
                sb.Append((char)i);
        }
        return sb.ToString();
    }
}
