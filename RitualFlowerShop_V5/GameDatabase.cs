using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        private static bool spritesLoaded = false;

        public class ColorArrayConverter : JsonConverter<Color>
        {
            public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var v = JsonSerializer.Deserialize<int[]>(ref reader, options);
                if (v == null || v.Length != 3)
                    throw new JsonException("Color must be an array of 3 numbers");
                return Color.FromArgb(v[0], v[1], v[2]);
            }

            public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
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
                string path = Path.Combine(witchDir, $"witch_phase{phase}.png");
                if (File.Exists(path))
                    WitchPhaseCache[phase] = LoadImageUnlocked(path, 512);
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

        public static void DrawPixelImage(Graphics g, Image img, Rectangle destRect)
        {
            if (img == null) return;
            InterpolationMode oldInterp = g.InterpolationMode;
            PixelOffsetMode oldOffset = g.PixelOffsetMode;
            SmoothingMode oldSmooth = g.SmoothingMode;

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;

            g.DrawImage(img, destRect);

            g.InterpolationMode = oldInterp;
            g.PixelOffsetMode = oldOffset;
            g.SmoothingMode = oldSmooth;
        }

        public static void DisposeSprites()
        {
            foreach (var img in new HashSet<Image>(PlantSpriteCache.Values))
                img?.Dispose();
            PlantSpriteCache.Clear();

            foreach (var pair in WitchPhaseCache)
                pair.Value?.Dispose();
            WitchPhaseCache.Clear();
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

        public static CustomerDef CreateCustomer(string name, PlantDef targetPlant, Color coat)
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