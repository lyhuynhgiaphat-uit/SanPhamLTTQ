using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public class CustomerDef
    {
        public string Id { get; set; } 
        public string Sprite { get; set; } 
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
        public System.Drawing.Color CoatColor { get; set; }
    }
}