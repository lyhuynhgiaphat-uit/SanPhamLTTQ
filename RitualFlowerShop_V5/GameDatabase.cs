using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RitualFlowerShop_V5
{
    public static class GameDatabase
    {
        private static readonly string assetfolder = Path.Combine(AppContext.BaseDirectory, "Assets");
        private static readonly Dictionary<string, Image> PlantSpriteCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<int, Image> WitchPhaseCache = new Dictionary<int, Image>();
        private static readonly Dictionary<string, Image> CustomerSpriteCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static Book BookAsset = new Book();
        private static bool spritesLoaded = false;

        public class ColorArrayConverter : JsonConverter<System.Drawing.Color>
        {
            public override System.Drawing.Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var v = JsonSerializer.Deserialize<int[]>(ref reader, options);
                if (v == null || v.Length != 3)
                    throw new JsonException("Color must be an array of 3 numbers");
                return System.Drawing.Color.FromArgb(v[0], v[1], v[2]);
            }

            public override void Write(Utf8JsonWriter writer, System.Drawing.Color value, JsonSerializerOptions options)
            {
                writer.WriteStartArray();
                writer.WriteNumberValue(value.R);
                writer.WriteNumberValue(value.G);
                writer.WriteNumberValue(value.B);
                writer.WriteEndArray();
            }
        }

        private static string NormalizePlantKey(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string k = raw.Trim();
            if (k.StartsWith("sprt_", StringComparison.OrdinalIgnoreCase))
                k = k.Substring(5);
            if (k.StartsWith("Hoa", StringComparison.OrdinalIgnoreCase) && k.Length > 3)
                k = k.Substring(3);
            return k.ToLowerInvariant();
        }

        private static string ResolveBookAssetPath(string fileName)
        {
            string bookDir = Path.Combine(assetfolder, "Book");
            string[] candidates =
            {
                Path.Combine(bookDir, fileName),
                Path.Combine(assetfolder, fileName)
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }

        public static void EnsureSpritesLoaded()
        {
            if (spritesLoaded) return;
            spritesLoaded = true;

            string plantsDir = Path.Combine(assetfolder, "Plants");
            if (Directory.Exists(plantsDir))
            {
                foreach (string file in Directory.GetFiles(plantsDir, "sprt_*.png"))
                {
                    string nameNoExt = Path.GetFileNameWithoutExtension(file);
                    string normKey = NormalizePlantKey(nameNoExt);
                    Image img = LoadImageUnlocked(file, 256);

                    PlantSpriteCache[nameNoExt] = img;
                    if (!string.IsNullOrEmpty(normKey))
                        PlantSpriteCache[normKey] = img;
                }
            }

            string witchDir = Path.Combine(assetfolder, "Witch");
            for (int phase = 1; phase <= 4; phase++)
            {
                string[] candidates =
                {
                    Path.Combine(witchDir, $"witch_phase{phase}.png"),
                    Path.Combine(witchDir, $"sprt_Phase{phase}.png"),
                    Path.Combine(witchDir, $"sprt_phase{phase}.png")
                };

                foreach (string path in candidates)
                {
                    if (File.Exists(path))
                    {
                        WitchPhaseCache[phase] = LoadImageUnlocked(path, 512);
                        break;
                    }
                }
            }

            string outsidePath = ResolveBookAssetPath(BookAsset.OutsideSpriteFile);
            if (!string.IsNullOrEmpty(outsidePath))
                BookAsset.OutsideSprite = LoadImageUnlocked(outsidePath, 768);

            string insidePath = ResolveBookAssetPath(BookAsset.InsideSpriteFile);
            if (!string.IsNullOrEmpty(insidePath))
                BookAsset.InsideSprite = LoadImageUnlocked(insidePath, 768);

            string customersDir = Path.Combine(assetfolder, "Customers");
            string customersJson = Path.Combine(assetfolder, "Customers.json");
            if (File.Exists(customersJson))
            {
                string json = File.ReadAllText(customersJson);
                try
                {
                    var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                    if (map != null)
                    {
                        foreach (var kv in map)
                        {
                            string fullPath = Path.IsPathRooted(kv.Value)
                                ? kv.Value
                                : Path.Combine(assetfolder, kv.Value.Replace('/', Path.DirectorySeparatorChar));
                            if (File.Exists(fullPath))
                                CustomerSpriteCache[kv.Key] = LoadImageUnlocked(fullPath, 384);
                        }
                    }
                }
                catch
                {
                    try
                    {
                        var items = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(
                            json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (items != null)
                        {
                            foreach (var item in items)
                            {
                                if (item == null) continue;
                                item.TryGetValue("Id", out string id);
                                item.TryGetValue("Name", out string name);
                                item.TryGetValue("Sprite", out string spriteFile);
                                if (string.IsNullOrWhiteSpace(id) && string.IsNullOrWhiteSpace(spriteFile)) continue;
                                if (string.IsNullOrWhiteSpace(spriteFile)) spriteFile = $"sprt_{id}.png";

                                string fullPath = Path.Combine(customersDir, spriteFile);
                                if (!File.Exists(fullPath)) continue;

                                Image img = LoadImageUnlocked(fullPath, 384);
                                if (!string.IsNullOrWhiteSpace(id)) CustomerSpriteCache[id] = img;
                                if (!string.IsNullOrWhiteSpace(name)) CustomerSpriteCache[name] = img;
                            }
                        }
                    }
                    catch { }
                }
            }

            if (Directory.Exists(customersDir))
            {
                foreach (string file in Directory.GetFiles(customersDir, "*.png"))
                {
                    string key = Path.GetFileNameWithoutExtension(file);
                    if (!CustomerSpriteCache.ContainsKey(key))
                        CustomerSpriteCache[key] = LoadImageUnlocked(file, 384);
                }
                if (CustomerSpriteCache.TryGetValue("sprt_Merchant", out Image merchantImg) && merchantImg != null)
                {
                    if (!CustomerSpriteCache.ContainsKey("Merchant"))
                        CustomerSpriteCache["Merchant"] = merchantImg;
                    if (!CustomerSpriteCache.ContainsKey("Lão Thương Nhân"))
                        CustomerSpriteCache["Lão Thương Nhân"] = merchantImg;
                }
            }
        }

        private static Image LoadImageUnlocked(string path, int maxSize = 256)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var temp = Image.FromStream(fs))
            {
                if (temp.Width <= maxSize && temp.Height <= maxSize)
                    return new Bitmap(temp);

                float ratio = Math.Min((float)maxSize / temp.Width, (float)maxSize / temp.Height);
                int w = Math.Max(1, (int)(temp.Width * ratio));
                int h = Math.Max(1, (int)(temp.Height * ratio));

                Bitmap resized = new Bitmap(w, h);
                using (Graphics g = Graphics.FromImage(resized))
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.SmoothingMode = SmoothingMode.None;
                    g.DrawImage(temp, 0, 0, w, h);
                }
                return resized;
            }
        }

        public static bool TryGetPlantSprite(string id, out Image img)
        {
            EnsureSpritesLoaded();
            img = null;
            if (string.IsNullOrWhiteSpace(id)) return false;

            if (PlantSpriteCache.TryGetValue(id, out img) && img != null)
                return true;

            string normKey = NormalizePlantKey(id);
            return PlantSpriteCache.TryGetValue(normKey, out img) && img != null;
        }

        public static bool TryGetWitchPhase(int phase, out Image img)
        {
            EnsureSpritesLoaded();
            if (WitchPhaseCache.TryGetValue(phase, out img))
                return img != null;
            img = null;
            return false;
        }

        public static bool TryGetBookOutside(out Image img)
        {
            EnsureSpritesLoaded();
            if (BookAsset.OutsideSprite == null)
            {
                string path = ResolveBookAssetPath(BookAsset.OutsideSpriteFile);
                if (!string.IsNullOrEmpty(path))
                    BookAsset.OutsideSprite = LoadImageUnlocked(path, 768);
            }

            img = BookAsset.OutsideSprite;
            return img != null;
        }

        public static bool TryGetBookInside(out Image img)
        {
            EnsureSpritesLoaded();
            if (BookAsset.InsideSprite == null)
            {
                string path = ResolveBookAssetPath(BookAsset.InsideSpriteFile);
                if (!string.IsNullOrEmpty(path))
                    BookAsset.InsideSprite = LoadImageUnlocked(path, 768);
            }

            img = BookAsset.InsideSprite;
            return img != null;
        }

        public static bool TryGetCustomerSprite(string key, int fallbackIndex, out Image img)
        {
            EnsureSpritesLoaded();
            img = null;

            if (!string.IsNullOrWhiteSpace(key) && CustomerSpriteCache.TryGetValue(key.Trim(), out img) && img != null)
                return true;

            string fallbackKey = $"Customer_{fallbackIndex + 1}";
            if (CustomerSpriteCache.TryGetValue(fallbackKey, out img) && img != null)
                return true;

            return false;
        }

        public static void DrawPixelImage(Graphics g, Image img, Rectangle destRect, ImageAttributes attr = null)
        {
            if (img == null) return;
            InterpolationMode oldInterp = g.InterpolationMode;
            PixelOffsetMode oldOffset = g.PixelOffsetMode;
            SmoothingMode oldSmooth = g.SmoothingMode;

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;

            g.DrawImage(img, destRect, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, attr);

            g.InterpolationMode = oldInterp;
            g.PixelOffsetMode = oldOffset;
            g.SmoothingMode = oldSmooth;
        }

        public static void DisposeSprites()
        {
            var uniqueImages = new HashSet<Image>();
            foreach (var img in PlantSpriteCache.Values) if (img != null) uniqueImages.Add(img);
            foreach (var img in WitchPhaseCache.Values) if (img != null) uniqueImages.Add(img);
            foreach (var img in CustomerSpriteCache.Values) if (img != null) uniqueImages.Add(img);
            if (BookAsset.OutsideSprite != null) uniqueImages.Add(BookAsset.OutsideSprite);
            if (BookAsset.InsideSprite != null) uniqueImages.Add(BookAsset.InsideSprite);

            foreach (var img in uniqueImages)
                img.Dispose();

            PlantSpriteCache.Clear();
            WitchPhaseCache.Clear();
            CustomerSpriteCache.Clear();
            BookAsset.OutsideSprite = null;
            BookAsset.InsideSprite = null;
            spritesLoaded = false;
        }

        public static List<PlantDef> GetAllPlants()
        {
            string file = "Plants.json";
            string json = File.ReadAllText(Path.Combine(assetfolder, file));
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new ColorArrayConverter());

            return JsonSerializer.Deserialize<List<PlantDef>>(json, options);
        }

        public static List<SubItemDef> GetDefaultSubItems()
        {
            string file = "SubItems.json";
            string json = File.ReadAllText(Path.Combine(assetfolder, file));

            return JsonSerializer.Deserialize<List<SubItemDef>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        private static JsonElement ResolveSpeechEntry(Dictionary<string, JsonElement> speech, string plantId)
        {
            if (speech == null || speech.Count == 0)
                return default;

            if (!string.IsNullOrWhiteSpace(plantId))
            {
                if (speech.TryGetValue(plantId, out var direct))
                    return direct;

                foreach (var kv in speech)
                {
                    if (string.Equals(kv.Key, plantId, StringComparison.OrdinalIgnoreCase))
                        return kv.Value;
                }

                string[] suffixes = { "Bac", "Doc", "Thao", "Do", "Rung" };
                for (int i = 0; i < suffixes.Length; i++)
                {
                    string s = suffixes[i];
                    if (plantId.EndsWith(s, StringComparison.OrdinalIgnoreCase))
                    {
                        string shortId = plantId.Substring(0, plantId.Length - s.Length);
                        if (speech.TryGetValue(shortId, out var shortEntry))
                            return shortEntry;
                    }
                }

                foreach (var kv in speech)
                {
                    if (plantId.StartsWith(kv.Key, StringComparison.OrdinalIgnoreCase) ||
                        kv.Key.StartsWith(plantId, StringComparison.OrdinalIgnoreCase))
                        return kv.Value;
                }
            }

            foreach (var kv in speech)
                return kv.Value;

            return default;
        }

        private static string GetSpeechProp(JsonElement entry, string propName, string fallback)
        {
            if (entry.ValueKind == JsonValueKind.Object && entry.TryGetProperty(propName, out var prop))
                return prop.ToString();
            return fallback;
        }

        public static CustomerDef CreateCustomer(string name, PlantDef targetPlant, System.Drawing.Color coat)
        {
            string file = "Speeches.json";
            string json = File.ReadAllText(Path.Combine(assetfolder, file));

            var rawSpeech = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            var speech = rawSpeech != null
                ? new Dictionary<string, JsonElement>(rawSpeech, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

            string plantId = targetPlant != null ? targetPlant.Id : "";
            JsonElement entry = ResolveSpeechEntry(speech, plantId);

            return new CustomerDef
            {
                Id = name,
                Name = name,
                RequiredPlantId = plantId,
                HintPurpose = targetPlant != null ? targetPlant.Purpose : "",
                FullDialogue = GetSpeechProp(entry, "naturalSpeech", "..."),
                CorruptedDialogue = GetSpeechProp(entry, "corruptedSpeech", "..."),
                RestoredChimeDialogue = GetSpeechProp(entry, "chimeDirectSpeech", "..."),
                IsDialogueCorrupted = false,
                InspectStatus = GetSpeechProp(entry, "statusDesc", ""),
                CarriedItem = GetSpeechProp(entry, "itemDesc", ""),
                CoatColor = coat
            };
        }
    }
}