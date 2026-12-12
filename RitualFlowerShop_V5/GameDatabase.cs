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
        static private string assetfolder = Path.Combine(AppContext.BaseDirectory,"Assets");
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
            public static List<PlantDef> GetAllPlants()
        {
            string file = "Plants.json";
            string json = File.ReadAllText(Path.Combine(assetfolder,file));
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

        public static CustomerDef CreateCustomer(string name, PlantDef targetPlant, Color coat)
        {
            string file = "Speeches.json";
            string json = File.ReadAllText(Path.Combine(assetfolder, file));

            var speech = JsonSerializer.Deserialize<Dictionary<string,JsonElement>>(json);

            return new CustomerDef
            {
                Name = name,
                RequiredPlantId = targetPlant.Id,
                HintPurpose = targetPlant.Purpose,
                FullDialogue = speech[targetPlant.Id].GetProperty("naturalSpeech").ToString(),
                CorruptedDialogue = speech[targetPlant.Id].GetProperty("corruptedSpeech").ToString(),
                RestoredChimeDialogue = speech[targetPlant.Id].GetProperty("chimeDirectSpeech").ToString(),
                IsDialogueCorrupted = false,
                InspectStatus = speech[targetPlant.Id].GetProperty("statusDesc").ToString(),
                CarriedItem = speech[targetPlant.Id].GetProperty("itemDesc").ToString(),
                CoatColor = coat
            };
        }
    }
}