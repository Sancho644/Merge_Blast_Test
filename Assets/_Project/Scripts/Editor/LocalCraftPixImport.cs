using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MergeBlast.Editor
{
    public static class LocalCraftPixImport
    {
        private const string Source = "_SourceAssets/Graphics/Merge Turrets/Png";
        private const string Destination = "Assets/ThirdParty/CraftPix";
        private const string Runtime = Destination + "/Resources/MergeBlast/CraftPix";
        private readonly struct Entry
        {
            public readonly string Source, Target;
            public readonly Vector2 Pivot;
            public readonly float PixelsPerUnit;
            public readonly int Size;
            public Entry(string source, string target, Vector2 pivot, float ppu, int size)
            {
                Source = source; Target = target; Pivot = pivot; PixelsPerUnit = ppu; Size = size;
            }
        }

        [MenuItem("Tools/Merge Blast/Import Local CraftPix Art")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Run the CraftPix import in Edit Mode.");

            var entries = BuildManifest();
            foreach (var entry in entries)
            {
                if (!File.Exists(entry.Source))
                    throw new FileNotFoundException("Missing CraftPix source PNG. Restore the extracted kit first.", entry.Source);
                if (File.Exists(entry.Target + ".meta") &&
                    !File.ReadLines(entry.Target + ".meta").Contains("guid: " + StableGuid(entry.Target)))
                    throw new InvalidOperationException("Existing local asset has a different GUID: " + entry.Target);
            }

            // Write the GUID before the first AssetDatabase refresh. Import and re-import preserve it.
            foreach (var entry in entries)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(entry.Target));
                if (!File.Exists(entry.Target) || !File.ReadAllBytes(entry.Source).SequenceEqual(File.ReadAllBytes(entry.Target)))
                    File.Copy(entry.Source, entry.Target, overwrite: true);
                string meta = entry.Target + ".meta";
                if (!File.Exists(meta))
                    File.WriteAllText(meta, "fileFormatVersion: 2\nguid: " + StableGuid(entry.Target) + "\n");
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var entry in entries)
                    Configure(entry);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            foreach (var entry in entries)
            {
                if (AssetDatabase.AssetPathToGUID(entry.Target) != StableGuid(entry.Target) ||
                    !AssetDatabase.LoadAssetAtPath<Sprite>(entry.Target))
                    throw new InvalidOperationException("Sprite import verification failed: " + entry.Target);
            }
            Debug.Log($"Imported {entries.Count} local CraftPix sprites.");
        }

        private static List<Entry> BuildManifest()
        {
            var entries = new List<Entry>(209);
            for (int level = 1; level <= 10; level++)
            {
                string folder = $"Turrets/T{level}";
                string stem = $"T{level}-Shoot_";
                var geometry = MeasureMuzzle($"{Source}/{folder}/{stem}00.png");
                Sequence(entries, folder, stem, 15, geometry.pivot, geometry.height / CraftPixArt.TurretHeight, 512);
            }
            for (int i = 1; i <= 3; i++)
                Add(entries, $"Projectile/Projectile{i}.png", Vector2.one * .5f, 100, 256);
            Sequence(entries, "Shoot Fx", "Shoot-animation_", 15, new Vector2(.5f, .20f), 100, 256);
            Sequence(entries, "Explosion 1", "ExplosionFx-fx7_", 20, Vector2.one * .5f, 100, 512);
            Sequence(entries, "Explosion 2", "ExplosionFx-Explossion_", 20, Vector2.one * .5f, 100, 512, runtime: false);
            Add(entries, "User Interfaces/MoneyIcon.png", Vector2.one * .5f, 100, 128);
            return entries;
        }

        private static void Sequence(List<Entry> entries, string folder, string stem, int count,
            Vector2 pivot, float ppu, int size, bool runtime = true)
        {
            for (int frame = 0; frame < count; frame++)
                Add(entries, $"{folder}/{stem}{frame:00}.png", pivot, ppu, size, runtime);
        }

        private static void Add(List<Entry> entries, string path, Vector2 pivot, float ppu, int size, bool runtime = true)
        {
            entries.Add(new Entry($"{Source}/{path}", $"{(runtime ? Runtime : Destination + "/Review")}/{path}", pivot, ppu, size));
        }

        private static (Vector2 pivot, float height) MeasureMuzzle(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Missing idle frame in the extracted kit.", path);
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!ImageConversion.LoadImage(image, File.ReadAllBytes(path)))
                    throw new InvalidOperationException("Cannot decode turret PNG: " + path);
                var pixels = image.GetPixels32();
                int top = -1, bottom = image.height;
                for (int y = 0; y < image.height; y++)
                for (int x = 0; x < image.width; x++)
                {
                    if (pixels[y * image.width + x].a < 160)
                        continue;
                    bottom = Mathf.Min(bottom, y);
                    if (x >= image.width * .40f && x < image.width * .60f)
                        top = Mathf.Max(top, y);
                }
                if (top <= bottom)
                    throw new InvalidOperationException("No valid muzzle or silhouette in " + path);
                int left = image.width, right = -1;
                for (int y = top - 4; y <= top; y++)
                for (int x = 0; x < image.width; x++)
                    if (pixels[y * image.width + x].a >= 160)
                    {
                        left = Mathf.Min(x, left);
                        right = Mathf.Max(x, right);
                    }
                return (new Vector2((left + right + 1f) / (2f * image.width), (top + 1f) / image.height), top - bottom + 1f);
            }
            finally { UnityEngine.Object.DestroyImmediate(image); }
        }

        private static string StableGuid(string path)
        {
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes("MergeBlast/P5.1/" + path.ToLowerInvariant()));
            return BitConverter.ToString(hash, 0, 16).Replace("-", "").ToLowerInvariant();
        }

        private static void Configure(Entry entry)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(entry.Target);
            importer.textureType = TextureImporterType.Sprite;
            importer.textureShape = TextureImporterShape.Texture2D;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.textureShape = TextureImporterShape.Texture2D;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = entry.Pivot;
            settings.spritePixelsPerUnit = entry.PixelsPerUnit;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.alphaIsTransparency = true;
            settings.mipmapEnabled = false;
            settings.readable = false;
            settings.npotScale = TextureImporterNPOTScale.None;
            settings.filterMode = FilterMode.Bilinear;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = entry.Size;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }
    }
}
