using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RitualFlowerShop_V5
{
    public static class GameDatabase
    {
        private static readonly string assetFolder = Path.Combine(AppContext.BaseDirectory, "Assets");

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

        public static List<PlantDef> GetAllPlants()
        {
            string json = File.ReadAllText(Path.Combine(assetFolder, "Plants.json"));
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new ColorArrayConverter());
            return JsonSerializer.Deserialize<List<PlantDef>>(json, options);
        }

        public static List<SubItemDef> GetDefaultSubItems()
        {
            string json = File.ReadAllText(Path.Combine(assetFolder, "SubItems.json"));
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
            string json = File.ReadAllText(Path.Combine(assetFolder, "Speeches.json"));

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