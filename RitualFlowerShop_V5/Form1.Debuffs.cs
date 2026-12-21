using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public partial  class Form1
    {
        private void DebuffPopUp(float second)
        {
            SetSaturation(0);
            int maxtime = (int) (1000 * second);
            int current = 0;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 100;
            timer.Tick += (sender, e) => { current += timer.Interval;
                if (current >= maxtime)
                {
                    timer.Stop();
                    SetSaturation(1);
                }
            };
            timer.Start();
           
        }
    }
}
