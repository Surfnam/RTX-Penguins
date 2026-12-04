using System.IO;
using UnityEditor;
using UnityEngine;

public static class RecolorPotionIcon
{
    [MenuItem("Tools/Create Red Health Potion Icon")]
    public static void CreateRedIcon()
    {
        GenerateVariant("Assets/Resources/Inventory/HealthPotionIcon.png", c => new Color(0.95f, 0.2f, 0.2f, c.a));
    }

    [MenuItem("Tools/Create Pink Invisibility Potion Icon")]
    public static void CreatePinkIcon()
    {
        // Pale pastel pink with ~55% alpha so the liquid looks translucent
        GenerateVariant("Assets/Resources/Inventory/InvisibilityPotionIcon.png", c => new Color(0.98f, 0.72f, 0.85f, c.a * 0.55f));
    }

    private static void GenerateVariant(string outPath, System.Func<Color, Color> recolorLiquid)
    {
        Sprite src = Resources.Load<Sprite>("Inventory/JumpPotionIcon");
        if (src == null)
        {
            Debug.LogError("Could not find Resources/Inventory/JumpPotionIcon");
            return;
        }

        Texture2D tex = src.texture;
        RenderTexture rt = RenderTexture.GetTemporary(tex.width, tex.height);
        Graphics.Blit(tex, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color[] pixels = copy.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];
            if (c.a > 0.1f && c.b > c.r + 0.1f)
            {
                pixels[i] = recolorLiquid(c);
            }
        }
        copy.SetPixels(pixels);
        copy.Apply();

        File.WriteAllBytes(outPath, copy.EncodeToPNG());
        Object.DestroyImmediate(copy);
        AssetDatabase.Refresh();

        TextureImporter importer = AssetImporter.GetAtPath(outPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        Debug.Log("Created " + outPath);
    }
}