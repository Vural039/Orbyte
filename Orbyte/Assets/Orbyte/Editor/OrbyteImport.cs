using UnityEditor;
using UnityEngine;

public class OrbyteImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Orbyte/Resources/Sprites/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.spritePixelsPerUnit = 100;
        t.mipmapEnabled = true;
        t.alphaIsTransparency = true;
        t.npotScale = TextureImporterNPOTScale.None;
        t.wrapMode = TextureWrapMode.Clamp;
        t.maxTextureSize = 4096;
        t.textureCompression = TextureImporterCompression.CompressedHQ;
    }

    public override uint GetVersion() => 1;
}
