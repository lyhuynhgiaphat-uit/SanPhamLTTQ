using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RitualFlowerShop_V03
{
    public partial class Form1
    {
        private void DrawDetailedPlant(Graphics g, PlantDef p, int cx, int baseY, bool desaturated)
        {
            Color fCol = desaturated ? Color.FromArgb(135, 135, 142) : p.FlowerColor;
            g.FillRectangle(new SolidBrush(desaturated ? Color.FromArgb(75, 82, 75) : Color.FromArgb(52, 98, 48)), cx - 5, baseY - 82, 10, 82);
            using (SolidBrush fb = new SolidBrush(fCol))
            {
                g.FillEllipse(fb, cx - 28, baseY - 115, 56, 44);
                g.DrawEllipse(new Pen(Color.Black, 2), cx - 28, baseY - 115, 56, 44);
            }
            Color potCol = p.PotType == "porcelain" ? Color.SlateGray : (p.PotType == "stone" ? Color.FromArgb(55, 58, 64) : Color.Sienna);
            g.FillRectangle(new SolidBrush(potCol), cx - 32, baseY, 64, 52);
            g.DrawRectangle(new Pen(Color.Black, 2), cx - 32, baseY, 64, 52);
            g.FillRectangle(new SolidBrush(potCol), cx - 38, baseY - 10, 76, 12);
            g.DrawRectangle(new Pen(Color.Black, 2), cx - 38, baseY - 10, 76, 12);
        }

        private void DrawMiniPotOnShelf(Graphics g, int slotIdx, int w, int h)
        {
            if (slotIdx >= DailyShelfPlants.Count) return;
            var p = DailyShelfPlants[slotIdx].Def;
            int cx = w / 2, baseY = 62;
            g.FillRectangle(new SolidBrush(Color.FromArgb(52, 98, 48)), cx - 3, baseY - 36, 6, 36);
            using (SolidBrush fb = new SolidBrush(p.FlowerColor))
            {
                g.FillEllipse(fb, cx - 14, baseY - 52, 28, 22);
                g.DrawEllipse(Pens.Black, cx - 14, baseY - 52, 28, 22);
            }
            Color potCol = p.PotType == "porcelain" ? Color.SlateGray : (p.PotType == "stone" ? Color.FromArgb(55, 58, 64) : Color.Sienna);
            g.FillRectangle(new SolidBrush(potCol), cx - 16, baseY, 32, 24);
            g.DrawRectangle(Pens.Black, cx - 16, baseY, 32, 24);
        }

    }
}
