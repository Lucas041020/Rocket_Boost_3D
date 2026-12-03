using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RocketBoost.Editor
{
    internal sealed class PaletteTexture : IDisposable
    {
        internal sealed class Region
        {
            public readonly List<int> Pixels = new();
            public Color32 Original;
            public RectInt Bounds;
        }

        internal readonly struct Edit
        {
            public readonly Color32 Color;
            public readonly bool Emissive;
            public readonly Color Emission;
            public readonly float Intensity;

            public Edit(Color32 color, bool emissive, Color emission, float intensity)
            {
                Color = color;
                Emissive = emissive;
                Emission = emission;
                Intensity = intensity;
            }
        }

        private readonly Texture2D source;
        private readonly TextureImporter importer;
        private readonly Color32[] original;
        private readonly Region[] regions;
        private readonly Stack<(Region region, Edit? previous)> undo = new();
        private readonly Dictionary<Region, Edit> edits = new();
        private Texture2D emission;

        public Texture2D BaseMap { get; }
        public int Width => BaseMap.width;
        public int Height => BaseMap.height;
        public bool HasEdits => edits.Count > 0;
        private bool HasEmission => emission != null;

        public static bool Supports(Texture2D texture)
        {
            return texture != null &&
                AssetDatabase.GetAssetPath(texture).EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        }

        public PaletteTexture(Texture2D texture)
        {
            source = texture;
            string path = AssetDatabase.GetAssetPath(source);
            importer = (TextureImporter)AssetImporter.GetAtPath(path);
            BaseMap = new Texture2D(2, 2, TextureFormat.RGBA32, importer.mipmapEnabled, !importer.sRGBTexture)
            {
                hideFlags = HideFlags.HideAndDontSave,
                name = source.name + " (vista previa)"
            };

            try
            {
                if (!BaseMap.LoadImage(File.ReadAllBytes(path)))
                    throw new InvalidDataException("Unity no pudo leer la paleta PNG.");
                CopySampling(BaseMap);
                original = BaseMap.GetPixels32();
                regions = new Region[original.Length];
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(BaseMap);
                throw;
            }
        }

        public Region AtUV(Vector2 uv)
        {
            float u = Wrap(uv.x, source.wrapModeU);
            float v = Wrap(uv.y, source.wrapModeV);
            return AtPixel(Mathf.FloorToInt(u * Width), Mathf.FloorToInt(v * Height));
        }

        public Region AtPixel(int x, int y)
        {
            int seed = Mathf.Clamp(x, 0, Width - 1) + Mathf.Clamp(y, 0, Height - 1) * Width;
            if (regions[seed] != null)
                return regions[seed];

            // The Sci-Fi atlas has unequal swatches and disconnected swatches with identical RGB.
            var region = new Region { Original = original[seed] };
            int minX = Width, minY = Height, maxX = 0, maxY = 0;
            Add(seed);
            for (int i = 0; i < region.Pixels.Count; i++)
            {
                int pixel = region.Pixels[i];
                int px = pixel % Width;
                int py = pixel / Width;
                minX = Mathf.Min(minX, px);
                minY = Mathf.Min(minY, py);
                maxX = Mathf.Max(maxX, px);
                maxY = Mathf.Max(maxY, py);

                if (px > 0) Add(pixel - 1);
                if (px < Width - 1) Add(pixel + 1);
                if (py > 0) Add(pixel - Width);
                if (py < Height - 1) Add(pixel + Width);
            }

            region.Bounds = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
            return region;

            void Add(int pixel)
            {
                Color32 color = original[pixel];
                if (regions[pixel] != null || color.r != region.Original.r ||
                    color.g != region.Original.g || color.b != region.Original.b)
                    return;

                regions[pixel] = region;
                region.Pixels.Add(pixel);
            }
        }

        public Edit GetEdit(Region region) =>
            edits.TryGetValue(region, out Edit edit) ? edit : new Edit(region.Original, false, Color.white, 1f);

        public void SetEdit(Region region, Edit edit)
        {
            if (edit.Equals(GetEdit(region)))
                return;

            undo.Push((region, edits.TryGetValue(region, out Edit previous) ? previous : null));
            if (!edit.Emissive && edit.Color.Equals(region.Original))
                edits.Remove(region);
            else
                edits[region] = edit;

            UpdateMaps();
        }

        public Region Undo()
        {
            if (!undo.TryPop(out var entry))
                return null;

            if (entry.previous.HasValue)
                edits[entry.region] = entry.previous.Value;
            else
                edits.Remove(entry.region);

            UpdateMaps();
            return entry.region;
        }

        public bool CanUndo => undo.Count > 0;

        public void Reset()
        {
            undo.Clear();
            edits.Clear();
            UpdateMaps();
        }

        public void SetMaps(Material material, Texture2D baseMap, Texture2D emissionMap)
        {
            material.SetTexture("_BaseMap", baseMap);
            if (material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", baseMap);

            if (emissionMap != null)
            {
                material.SetTexture("_EmissionMap", emissionMap);
                material.SetColor("_EmissionColor", Color.white);
                // URP/Lit rebuilds the keyword from these flags when the material is imported.
                material.globalIlluminationFlags =
                    (material.globalIlluminationFlags | MaterialGlobalIlluminationFlags.BakedEmissive) &
                    ~MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                material.EnableKeyword("_EMISSION");
            }
        }

        public void Preview(Material material) => SetMaps(material, BaseMap, emission);

        public Material Save(Material from, string materialFolder, string textureFolder, string name)
        {
            string materialPath = AssetDatabase.GenerateUniqueAssetPath($"{materialFolder}/{name}.mat");
            string stem = Path.GetFileNameWithoutExtension(materialPath);
            string basePath = AssetDatabase.GenerateUniqueAssetPath($"{textureFolder}/{stem}_BaseMap.png");
            string emissionPath = HasEmission
                ? AssetDatabase.GenerateUniqueAssetPath($"{textureFolder}/{stem}_Emission.exr")
                : null;
            var material = new Material(from) { name = stem };
            try
            {
                Texture2D baseAsset = Import(basePath, BaseMap.EncodeToPNG(), false);
                Texture2D emissionAsset = HasEmission
                    ? Import(emissionPath, emission.EncodeToEXR(Texture2D.EXRFlags.CompressZIP), true)
                    : null;
                SetMaps(material, baseAsset, emissionAsset);
                AssetDatabase.CreateAsset(material, materialPath);
                AssetDatabase.SaveAssetIfDirty(material);
                return material;
            }
            catch
            {
                if (AssetDatabase.Contains(material))
                    AssetDatabase.DeleteAsset(materialPath);
                else
                    UnityEngine.Object.DestroyImmediate(material);
                RemoveIncompleteImport(basePath);
                if (emissionPath != null)
                    RemoveIncompleteImport(emissionPath);
                throw;
            }
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(BaseMap);
            if (emission != null)
                UnityEngine.Object.DestroyImmediate(emission);
        }

        private static void RemoveIncompleteImport(string path)
        {
            if (!AssetDatabase.DeleteAsset(path) && File.Exists(path))
                File.Delete(path);
        }

        private Texture2D Import(string path, byte[] bytes, bool emissive)
        {
            File.WriteAllBytes(path, bytes);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var destination = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            destination.SetTextureSettings(settings);
            destination.streamingMipmaps = importer.streamingMipmaps;
            destination.streamingMipmapsPriority = importer.streamingMipmapsPriority;

            var defaults = importer.GetDefaultPlatformTextureSettings();
            if (emissive)
            {
                destination.sRGBTexture = false;
                destination.alphaSource = TextureImporterAlphaSource.None;
                destination.alphaIsTransparency = false;
                defaults.format = TextureImporterFormat.RGBAHalf;
                defaults.textureCompression = TextureImporterCompression.Uncompressed;
                defaults.crunchedCompression = false;
            }
            destination.SetPlatformTextureSettings(defaults);

            foreach (string platform in new[] { "Standalone", "Android", "iPhone", "WebGL", "Windows Store Apps" })
            {
                var platformSettings = importer.GetPlatformTextureSettings(platform);
                if (!platformSettings.overridden)
                    continue;

                if (emissive)
                {
                    platformSettings.format = TextureImporterFormat.RGBAHalf;
                    platformSettings.textureCompression = TextureImporterCompression.Uncompressed;
                    platformSettings.crunchedCompression = false;
                }
                destination.SetPlatformTextureSettings(platformSettings);
            }

            destination.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path)
                ?? throw new IOException("Unity no pudo importar " + path);
        }

        private void UpdateMaps()
        {
            var colors = (Color32[])original.Clone();
            Color[] glow = null;
            foreach (var (region, edit) in edits)
            {
                Color32 color = edit.Color;
                if (edit.Emissive)
                    glow ??= new Color[original.Length];

                Color light = edit.Emission.linear * edit.Intensity;
                foreach (int pixel in region.Pixels)
                {
                    color.a = original[pixel].a;
                    colors[pixel] = color;
                    if (edit.Emissive)
                        glow[pixel] = light;
                }
            }

            BaseMap.SetPixels32(colors);
            BaseMap.Apply();

            if (glow != null)
            {
                if (emission == null)
                {
                    emission = new Texture2D(Width, Height, TextureFormat.RGBAHalf, importer.mipmapEnabled, true)
                    {
                        hideFlags = HideFlags.HideAndDontSave
                    };
                    CopySampling(emission);
                }
                emission.SetPixels(glow);
                emission.Apply();
            }
            else if (emission != null)
            {
                UnityEngine.Object.DestroyImmediate(emission);
                emission = null;
            }
        }

        private void CopySampling(Texture2D texture)
        {
            texture.filterMode = source.filterMode;
            texture.anisoLevel = source.anisoLevel;
            texture.wrapModeU = source.wrapModeU;
            texture.wrapModeV = source.wrapModeV;
            texture.mipMapBias = source.mipMapBias;
        }

        private static float Wrap(float coordinate, TextureWrapMode mode) => mode switch
        {
            TextureWrapMode.Repeat => Mathf.Repeat(coordinate, 1f),
            TextureWrapMode.Mirror => Mathf.PingPong(coordinate, 1f),
            TextureWrapMode.MirrorOnce => Mathf.Clamp01(Mathf.Abs(coordinate)),
            _ => Mathf.Clamp01(coordinate)
        };
    }
}
