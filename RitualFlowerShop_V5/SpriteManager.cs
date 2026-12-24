using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;

namespace RitualFlowerShop_V5
{
    public static class SpriteManager
    {
        private static readonly string assetFolder = Path.Combine(AppContext.BaseDirectory, "Assets");
        private static readonly Dictionary<string, Image> PlantCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<int, Image> WitchCache = new Dictionary<int, Image>();
        private static readonly Dictionary<string, Image> CustomerCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> CustomerSpriteMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Image> BackgroundCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static readonly List<string> CustomerOrder = new List<string>();
        private static Image bookOutsideCache = null;
        private static Image bookInsideCache = null;
        private static Image shelfCache = null;
        private static bool initialized = false;

        private static readonly Dictionary<string, string> VietnameseNameToId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Bà Lão Bán Bánh", "Granny" },
            { "Anh Thợ Rèn", "Elder" },
            { "Người Phụ Nữ Áo Mưa", "HoodedLady" },
            { "Người Gác Đèn Biển", "HoodedGuest" },
            { "Cô Bé Đưa Thư", "Girl" },
            { "Ông Lão Chèo Đò", "Elder" },
            { "Kẻ Lữ Hành Che Mặt", "MaskedStranger" },
            { "Người Thợ Đồng Hồ", "Boy" }
        };

        private static Image LoadCapped(string path, int maxSize)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image temp = Image.FromStream(fs))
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
            string bookDir = Path.Combine(assetFolder, "Book");
            string[] candidates =
            {
                Path.Combine(bookDir, fileName),
                Path.Combine(bookDir, fileName.ToLowerInvariant()),
                Path.Combine(assetFolder, fileName),
                Path.Combine(assetFolder, fileName.ToLowerInvariant())
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }

        private static string ResolveShelfAssetPath(string fileName = "sprt_Shelf.png")
        {
            string[] candidates =
            {
                Path.Combine(assetFolder, "Plants", fileName),
                Path.Combine(assetFolder, "Plants", fileName.ToLowerInvariant()),
                Path.Combine(assetFolder, "Shelf", fileName),
                Path.Combine(assetFolder, "UI", fileName),
                Path.Combine(assetFolder, fileName)
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }

        public static void EnsureLoaded()
        {
            if (initialized) return;
            initialized = true;

            BackgroundCache.Clear();
            string bgDir = Path.Combine(assetFolder, "BG");
            if (Directory.Exists(bgDir))
            {
                foreach (string file in Directory.GetFiles(bgDir, "*.png"))
                {
                    string nameNoExt = Path.GetFileNameWithoutExtension(file);
                    Image img = LoadCapped(file, 1920);
                    BackgroundCache[nameNoExt] = img;
                    if (nameNoExt.StartsWith("sprt_", StringComparison.OrdinalIgnoreCase))
                        BackgroundCache[nameNoExt.Substring(5)] = img;
                }
            }

            string shelfPath = ResolveShelfAssetPath();
            if (!string.IsNullOrEmpty(shelfPath) && shelfCache == null)
                shelfCache = LoadCapped(shelfPath, 1024);

            string plantsDir = Path.Combine(assetFolder, "Plants");
            if (Directory.Exists(plantsDir))
            {
                foreach (string file in Directory.GetFiles(plantsDir, "sprt_*.png"))
                {
                    string nameNoExt = Path.GetFileNameWithoutExtension(file);
                    if (nameNoExt.Equals("sprt_Shelf", StringComparison.OrdinalIgnoreCase))
                        continue;

                    Image img = LoadCapped(file, 256);
                    PlantCache[nameNoExt] = img;
                    string normKey = NormalizePlantKey(nameNoExt);
                    if (!string.IsNullOrEmpty(normKey))
                        PlantCache[normKey] = img;
                }
            }

            string witchDir = Path.Combine(assetFolder, "Witch");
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
                        WitchCache[phase] = LoadCapped(path, 512);
                        break;
                    }
                }
            }

            string customersDir = Path.Combine(assetFolder, "Customers");
            string customersJson = Path.Combine(assetFolder, "Customers.json");
            CustomerSpriteMap.Clear();
            CustomerOrder.Clear();

            if (File.Exists(customersJson) && Directory.Exists(customersDir))
            {
                try
                {
                    string json = File.ReadAllText(customersJson);
                    var items = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (items != null)
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            var item = items[i];
                            if (item == null) continue;

                            item.TryGetValue("Id", out string id);
                            item.TryGetValue("Name", out string name);
                            item.TryGetValue("Sprite", out string spriteFile);

                            if (string.IsNullOrWhiteSpace(id)) continue;
                            if (string.IsNullOrWhiteSpace(spriteFile)) spriteFile = $"sprt_{id}.png";

                            string rel = spriteFile.Replace('\\', '/').TrimStart('/');
                            if (rel.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                                rel = rel.Substring("Assets/".Length);
                            if (rel.StartsWith("Customers/", StringComparison.OrdinalIgnoreCase))
                                rel = rel.Substring("Customers/".Length);

                            string path = Path.Combine(customersDir, rel);
                            if (!File.Exists(path)) continue;

                            if (!CustomerCache.ContainsKey(id))
                                CustomerCache[id] = LoadCapped(path, 384);

                            CustomerSpriteMap[id] = id;
                            if (!string.IsNullOrWhiteSpace(name))
                                CustomerSpriteMap[name] = id;

                            if (!CustomerOrder.Contains(id))
                                CustomerOrder.Add(id);
                        }
                    }
                }
                catch { }
            }

            if (Directory.Exists(customersDir))
            {
                foreach (string file in Directory.GetFiles(customersDir, "*.png"))
                {
                    string nameNoExt = Path.GetFileNameWithoutExtension(file);
                    string id = nameNoExt.StartsWith("sprt_", StringComparison.OrdinalIgnoreCase)
                        ? nameNoExt.Substring(5)
                        : nameNoExt;

                    if (!CustomerCache.ContainsKey(id))
                        CustomerCache[id] = LoadCapped(file, 384);

                    if (!CustomerCache.ContainsKey(nameNoExt))
                        CustomerCache[nameNoExt] = CustomerCache[id];

                    if (!CustomerSpriteMap.ContainsKey(id))
                        CustomerSpriteMap[id] = id;

                    if (!CustomerOrder.Contains(id))
                        CustomerOrder.Add(id);
                }
            }

            foreach (var kv in VietnameseNameToId)
            {
                if (CustomerCache.ContainsKey(kv.Value) && !CustomerSpriteMap.ContainsKey(kv.Key))
                    CustomerSpriteMap[kv.Key] = kv.Value;
            }
        }

        public static bool TryGetBackground(string key, out Image img)
        {
            EnsureLoaded();
            img = null;
            if (string.IsNullOrWhiteSpace(key)) return false;
            string k = key.Trim();
            if (BackgroundCache.TryGetValue(k, out img) && img != null) return true;
            if (!k.StartsWith("sprt_", StringComparison.OrdinalIgnoreCase) &&
                BackgroundCache.TryGetValue("sprt_" + k, out img) && img != null) return true;
            return false;
        }

        public static bool TryGetEndingBackground(int endingIndex, out Image img)
        {
            return TryGetBackground($"sprt_bgEnding{endingIndex}", out img);
        }

        public static bool TryGetShelfSprite(out Image img, string fileName = "sprt_Shelf.png")
        {
            EnsureLoaded();
            if (shelfCache == null)
            {
                string path = ResolveShelfAssetPath(fileName);
                if (!string.IsNullOrEmpty(path))
                    shelfCache = LoadCapped(path, 1024);
            }

            img = shelfCache;
            return img != null;
        }

        public static bool TryGetPlantSprite(string id, out Image img)
        {
            EnsureLoaded();
            img = null;
            if (string.IsNullOrWhiteSpace(id)) return false;
            if (PlantCache.TryGetValue(id, out img) && img != null) return true;
            string normKey = NormalizePlantKey(id);
            return PlantCache.TryGetValue(normKey, out img) && img != null;
        }

        public static bool TryGetWitchPhase(int phase, out Image img)
        {
            EnsureLoaded();
            if (WitchCache.TryGetValue(phase, out img))
                return img != null;
            img = null;
            return false;
        }

        public static bool TryGetBookOutside(out Image img, string fileName = "sprt_BookOutside.png")
        {
            if (bookOutsideCache == null)
            {
                string path = ResolveBookAssetPath(fileName);
                if (!string.IsNullOrEmpty(path))
                    bookOutsideCache = LoadCapped(path, 768);
            }

            img = bookOutsideCache;
            return img != null;
        }

        public static bool TryGetBookInside(out Image img, string fileName = "sprt_BookInside.png")
        {
            if (bookInsideCache == null)
            {
                string path = ResolveBookAssetPath(fileName);
                if (!string.IsNullOrEmpty(path))
                    bookInsideCache = LoadCapped(path, 768);
            }

            img = bookInsideCache;
            return img != null;
        }

        public static bool TryGetCustomerSprite(string idOrName, int fallbackIndex, out Image img)
        {
            EnsureLoaded();
            img = null;

            if (!string.IsNullOrWhiteSpace(idOrName))
            {
                string key = idOrName.Trim();
                if (CustomerCache.TryGetValue(key, out img) && img != null)
                    return true;

                if (CustomerSpriteMap.TryGetValue(key, out string mappedId) &&
                    CustomerCache.TryGetValue(mappedId, out img) && img != null)
                    return true;

                if (VietnameseNameToId.TryGetValue(key, out string vnMappedId) &&
                    CustomerCache.TryGetValue(vnMappedId, out img) && img != null)
                    return true;
            }

            if (CustomerOrder.Count > 0)
            {
                int idx = Math.Abs(fallbackIndex) % CustomerOrder.Count;
                string fallbackId = CustomerOrder[idx];
                if (CustomerCache.TryGetValue(fallbackId, out img) && img != null)
                    return true;
            }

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

        public static void DisposeAll()
        {
            var unique = new HashSet<Image>();
            foreach (var pair in BackgroundCache) if (pair.Value != null) unique.Add(pair.Value);
            foreach (var pair in PlantCache) if (pair.Value != null) unique.Add(pair.Value);
            foreach (var pair in WitchCache) if (pair.Value != null) unique.Add(pair.Value);
            foreach (var pair in CustomerCache) if (pair.Value != null) unique.Add(pair.Value);
            if (bookOutsideCache != null) unique.Add(bookOutsideCache);
            if (bookInsideCache != null) unique.Add(bookInsideCache);
            if (shelfCache != null) unique.Add(shelfCache);

            foreach (var img in unique)
                img.Dispose();

            BackgroundCache.Clear();
            PlantCache.Clear();
            WitchCache.Clear();
            CustomerCache.Clear();
            CustomerSpriteMap.Clear();
            CustomerOrder.Clear();
            bookOutsideCache = null;
            bookInsideCache = null;
            shelfCache = null;
            initialized = false;
        }
    }
}