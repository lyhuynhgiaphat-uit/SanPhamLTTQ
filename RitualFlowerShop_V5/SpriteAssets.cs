using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace RitualFlowerShop_V5
{
    public static class SpriteAssets
    {
        private static readonly Dictionary<string, Image> PlantCache = new Dictionary<string, Image>();
        private static readonly Dictionary<int, Image> WitchCache = new Dictionary<int, Image>();
        private static bool initialized = false;

        public static void EnsureLoaded()
        {
            if (initialized) return;
            initialized = true;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] plantIds =
            {
                "DangTieu", "ChuongMu", "NgaiTro", "TuyetMu",
                "GaiMatMeo", "HongDai", "VongUu", "LeBiec",
                "ThuyTinh", "BangTam", "TanTro", "HuyetDu"
            };

            for (int i = 0; i < plantIds.Length; i++)
            {
                string id = plantIds[i];
                string path = Path.Combine(baseDir, "Assets", "Plants", $"sprt_{id}.png");
                if (File.Exists(path))
                {
                    PlantCache[id] = Image.FromFile(path);
                }
            }

            for (int phase = 1; phase <= 4; phase++)
            {
                string path = Path.Combine(baseDir, "Assets", "Witch", $"witch_phase{phase}.png");
                if (File.Exists(path))
                {
                    WitchCache[phase] = Image.FromFile(path);
                }
            }
        }

        public static bool TryGetPlantSprite(string id, out Image img)
        {
            EnsureLoaded();
            if (!string.IsNullOrEmpty(id) && PlantCache.TryGetValue(id, out img))
            {
                return img != null;
            }
            img = null;
            return false;
        }

        public static bool TryGetWitchPhase(int phase, out Image img)
        {
            EnsureLoaded();
            if (WitchCache.TryGetValue(phase, out img))
            {
                return img != null;
            }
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

        public static void DisposeAll()
        {
            foreach (var pair in PlantCache)
            {
                pair.Value?.Dispose();
            }
            PlantCache.Clear();

            foreach (var pair in WitchCache)
            {
                pair.Value?.Dispose();
            }
            WitchCache.Clear();
            initialized = false;
        }
    }
}