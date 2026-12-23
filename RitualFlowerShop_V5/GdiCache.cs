using System.Drawing;
using System.Drawing.Drawing2D;

namespace RitualFlowerShop_V5
{
    public static class GdiCache
    {
        public static readonly Font Title27 = new Font("Consolas", 27f, FontStyle.Bold);
        public static readonly Font SubItalic115 = new Font("Segoe UI", 11.5f, FontStyle.Italic);
        public static readonly Font Consolas145Bold = new Font("Consolas", 14.5f, FontStyle.Bold);
        public static readonly Font Consolas14Bold = new Font("Consolas", 14f, FontStyle.Bold);
        public static readonly Font Consolas14Italic = new Font("Consolas", 14f, FontStyle.Italic);
        public static readonly Font Consolas13Bold = new Font("Consolas", 13f, FontStyle.Bold);
        public static readonly Font Consolas115Bold = new Font("Consolas", 11.5f, FontStyle.Bold);
        public static readonly Font Consolas11Bold = new Font("Consolas", 11f, FontStyle.Bold);
        public static readonly Font Consolas105Bold = new Font("Consolas", 10.5f, FontStyle.Bold);
        public static readonly Font Consolas10Bold = new Font("Consolas", 10f, FontStyle.Bold);
        public static readonly Font Consolas95Bold = new Font("Consolas", 9.5f, FontStyle.Bold);
        public static readonly Font Consolas95Regular = new Font("Consolas", 9.5f, FontStyle.Regular);
        public static readonly Font Consolas95Italic = new Font("Consolas", 9.5f, FontStyle.Italic);
        public static readonly Font Consolas9Bold = new Font("Consolas", 9f, FontStyle.Bold);
        public static readonly Font Consolas9Regular = new Font("Consolas", 9f, FontStyle.Regular);
        public static readonly Font Consolas9Italic = new Font("Consolas", 9f, FontStyle.Italic);
        public static readonly Font Consolas85Bold = new Font("Consolas", 8.5f, FontStyle.Bold);
        public static readonly Font Consolas85Regular = new Font("Consolas", 8.5f, FontStyle.Regular);
        public static readonly Font Consolas85Italic = new Font("Consolas", 8.5f, FontStyle.Italic);
        public static readonly Font Consolas8Bold = new Font("Consolas", 8f, FontStyle.Bold);
        public static readonly Font Consolas8Regular = new Font("Consolas", 8f, FontStyle.Regular);
        public static readonly Font Consolas75Regular = new Font("Consolas", 7.5f, FontStyle.Regular);

        public static readonly Font Segoe95Italic = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        public static readonly Font Segoe9Bold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font Segoe9Regular = new Font("Segoe UI", 9f, FontStyle.Regular);
        public static readonly Font Segoe88Bold = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        public static readonly Font Segoe86Bold = new Font("Segoe UI", 8.6f, FontStyle.Bold);
        public static readonly Font Segoe85Italic = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        public static readonly Font Segoe85Regular = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font Segoe81Regular = new Font("Segoe UI", 8.1f, FontStyle.Regular);
        public static readonly Font Segoe8Bold = new Font("Segoe UI", 8f, FontStyle.Bold);
        public static readonly Font Segoe8Italic = new Font("Segoe UI", 8f, FontStyle.Italic);

        public static readonly SolidBrush BgDark26 = new SolidBrush(System.Drawing.Color.FromArgb(26, 22, 28));
        public static readonly SolidBrush Parchment232 = new SolidBrush(System.Drawing.Color.FromArgb(232, 220, 194));
        public static readonly SolidBrush Parchment226 = new SolidBrush(System.Drawing.Color.FromArgb(226, 213, 186));
        public static readonly SolidBrush Parchment218 = new SolidBrush(System.Drawing.Color.FromArgb(218, 204, 174));
        public static readonly SolidBrush Parchment212 = new SolidBrush(System.Drawing.Color.FromArgb(212, 195, 160));
        public static readonly SolidBrush NotePaper = new SolidBrush(System.Drawing.Color.FromArgb(236, 226, 202));
        public static readonly SolidBrush ClothBrush = new SolidBrush(System.Drawing.Color.FromArgb(124, 118, 112));
        public static readonly SolidBrush Shadow90 = new SolidBrush(System.Drawing.Color.FromArgb(90, 0, 0, 0));
        public static readonly SolidBrush InkDark = new SolidBrush(System.Drawing.Color.FromArgb(30, 22, 18));
        public static readonly SolidBrush SpeechFill = new SolidBrush(System.Drawing.Color.FromArgb(246, 241, 232));
        public static readonly SolidBrush MerchantSpeechFill = new SolidBrush(System.Drawing.Color.FromArgb(245, 238, 222));

        public static readonly Pen BorderGold25 = new Pen(System.Drawing.Color.FromArgb(135, 102, 58), 2.5f);
        public static readonly Pen BorderGold1 = new Pen(System.Drawing.Color.FromArgb(75, 58, 38), 1f);
        public static readonly Pen DividerGold15 = new Pen(System.Drawing.Color.FromArgb(145, 112, 65), 1.5f);
        public static readonly Pen BookFramePen = new Pen(System.Drawing.Color.FromArgb(85, 58, 38), 3f);
        public static readonly Pen MirrorFramePen = new Pen(System.Drawing.Color.FromArgb(145, 112, 72), 3.5f);
        public static readonly Pen WoodMullionPen = new Pen(System.Drawing.Color.FromArgb(34, 22, 16), 6f);
        public static readonly Pen SillEdgePen = new Pen(System.Drawing.Color.FromArgb(88, 58, 38), 3f);
        public static readonly Pen CoinBoxPen = new Pen(System.Drawing.Color.FromArgb(195, 150, 65), 2f);
        public static readonly Pen ClothBorderPen = new Pen(System.Drawing.Color.FromArgb(72, 68, 62), 2.5f);
        public static readonly Pen ClothStitchPen = new Pen(System.Drawing.Color.FromArgb(88, 82, 76), 1f) { DashStyle = DashStyle.Dash };
    }
}