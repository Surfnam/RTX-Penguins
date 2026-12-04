using System.IO;
using UnityEditor;
using UnityEngine;

public static class RecolorPotionIcon
{
    [MenuItem("Tools/Create Red Health Potion Icon")]
    public static void CreateRedIcon()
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
            // Only convert blue/cyan pixels of the liquid to red, leave brown cork and white highlights alone
            if (c.a > 0.1f && c.b > c.r + 0.1f)
            {
                pixels[i] = new Color(0.95f, 0.2f, 0.2f, c.a);
            }
        }
        copy.SetPixels(pixels);
        copy.Apply();

        string outPath = "Assets/Resources/Inventory/HealthPotionIcon.png";
        File.WriteAllBytes(outPath, copy.EncodeToPNG());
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