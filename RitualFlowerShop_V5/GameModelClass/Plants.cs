using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public enum DayPhase
    {
        PrepTime,
        CustomerWaiting,
        Testing5Sec,
        MerchantEvening
    }

    public class PlantDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Purpose { get; set; }
        public string LookDesc { get; set; }
        public string SmellDesc { get; set; }
        public string SoundDesc { get; set; }
        public string TouchDesc { get; set; }
        public System.Drawing.Color FlowerColor { get; set; }
        public string PotType { get; set; }
        public bool IsTextCorrupted { get; set; }
    }

    public class PottedInstance
    {
        public int SlotIndex { get; set; }
        public PlantDef Def { get; set; }
        public string PlayerNote { get; set; } = "";
    }

}