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
        Graphics graphic;
        private float x;
        private float y;
        private float time_s = 5;
        private float currentAngle = 0;
        private float radius = 10;
        private bool looped = false;
        private bool enabled = true;
        private float delta_ms = 16;


        public float Time { get ; set; }
        public float X { get => x; set => x = value; }
        public float Y{ get=>y; set=>y = value; }
        public float Time_s { get => time_s; set => time_s = value; }
        public float CurrentAngle { get => currentAngle; set => currentAngle = value; }
        public float Radius { get => radius; set => radius = value; }
        public bool Looped { get => looped; set => looped = value; }
        public bool Enabled { get => enabled; set => enabled = value; }
        public float Delta_ms { get => delta_ms; set => delta_ms = value; }

        void UpdateAnglePerFrame()
        {

        }
        public CustomerTimer() {
          
        }
        public CustomerTimer(int t,float ra,float x, float y)
        {
            this.x = x;
            this.y = y;
            time_s = t;
            radius = ra;
            UpdateAnglePerFrame();
        }
        void Render(PaintEventArgs e)
        {
            if (!Enabled) { return; }

            graphic = e.Graphics;
            graphic.FillPie(Brushes.Yellow, X, Y, Radius, Radius, -90,CurrentAngle);
            

            if(CurrentAngle>=360)
            {
                if (Looped) CurrentAngle = 0;
            }
            else
            {
                CurrentAngle += 360 / (time_s*(1000/Delta_ms));
            }

        }
    }
}