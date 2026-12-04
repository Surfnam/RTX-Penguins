using System.IO;
using UnityEditor;
using UnityEngine;

public static class HeartIconGenerator
{
    private static readonly string[] Pattern =
    {
        "................",
        "................",
        "..OOOO....OOOO..",
        ".OFFFFO..OFFFFO.",
        "OFFFFFFOOFFFFFFO",
        "OFFFFFFFFFFFFFFO",
        "OFFFFFFFFFFFFFFO",
        ".OFFFFFFFFFFFFO.",
        "..OFFFFFFFFFFO..",
        "...OFFFFFFFFO...",
        "....OFFFFFFO....",
        ".....OFFFFO.....",
        "......OFFO......",
        ".......OO.......",
        "................",
        "................"
    };

    [MenuItem("Tools/Potions/Create Pixel Heart Icons")]
    public static void CreateHearts()
    {
        SaveHeart("HeartFullIcon.png", new Color(0.95f, 0.22f, 0.28f, 1f), new Color(0.06f, 0.09f, 0.15f, 1f));
        SaveHeart("HeartEmptyIcon.png", new Color(0.14f, 0.22f, 0.34f, 1f), new Color(0.06f, 0.09f, 0.15f, 1f));
    }

    private static void SaveHeart(string fileName, Color fill, Color outline)
    {
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        for (int y = 0; y < 16; y++)
        {
            string row = Pattern[15 - y];
            for (int x = 0; x < 16; x++)
            {
                char c = row[x];
                Color col = c == 'O' ? outline : (c == 'F' ? fill : Color.clear);
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();

        string outPath = $"Assets/Resources/Inventory/{fileName}";
        File.WriteAllBytes(outPath, tex.EncodeToPNG());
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
    }
}