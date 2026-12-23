using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
namespace RitualFlowerShop_V5
{
    public class BookPage
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsCorrupted { get; set; }
    }

    public class Book
    {
        public string OutsideSpriteFile { get; set; } = "sprt_BookOutside.png";
        public string InsideSpriteFile { get; set; } = "sprt_BookInside.png";
        public bool IsOpen { get; set; }
        public int CurrentSpread { get; set; }
        public int MaxSpread { get; set; } = 7;

        public Image OutsideSprite { get; set; }
        public Image InsideSprite { get; set; }
    }
}
