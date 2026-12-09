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
        public Color FlowerColor { get; set; }
        public string PotType { get; set; }
        public bool IsTextCorrupted { get; set; }
    }

    public class PottedInstance
    {
        public int SlotIndex { get; set; }
        public PlantDef Def { get; set; }
        public string PlayerNote { get; set; } = "";
    }

    public class CustomerDef
    {
        public string Name { get; set; }
        public string RequiredPlantId { get; set; }
        public string HintPurpose { get; set; }
        public string FullDialogue { get; set; }
        public string CorruptedDialogue { get; set; }
        public string RestoredChimeDialogue { get; set; }
        public bool IsDialogueCorrupted { get; set; }
        public bool IsDialogueRestored { get; set; }
        public string InspectStatus { get; set; }
        public string CarriedItem { get; set; }
        public Color CoatColor { get; set; }
    }

    public class SavedLetter
    {
        public string ShortLabel { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }

    public class SubItemDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string HoverShortTip { get; set; }
        public string MerchantPitch { get; set; }
        public int Price { get; set; }
        public bool IsOwned { get; set; }
        public bool IsConsumable { get; set; }
        public int StockCount { get; set; }
        public int CooldownMax { get; set; }
        public int CurrentCooldown { get; set; }
        public int DailyChargesMax { get; set; }
        public int DailyChargesLeft { get; set; }
    }

    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }
    }

    public class CustomerTimer
    {
        public float Time { get ; set; }
        public bool Looped { get ; set; }
        public bool Enabled { get; set; }
        public int IncrementPerFrame { get; set; }

        private float currentTime = 0;
    }
}