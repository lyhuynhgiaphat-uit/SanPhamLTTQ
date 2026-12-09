using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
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
}