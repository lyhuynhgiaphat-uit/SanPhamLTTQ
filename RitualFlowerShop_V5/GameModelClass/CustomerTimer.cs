using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
    public class CustomerTimer 
    {
        Graphics graphic;
        private float setTime = 5;
        private float timeleft ;   
        private float radius = 10;
        private bool looped = false;
        private bool enabled = true;
        private float delta_ms = 16;
        private bool pause = false;
        private float increment;

        public float X { get ; set ; }
        public float Y{ get; set; }
        public float Radius { get => radius; set => radius = value; }
        public bool Looped { get => looped; set => looped = value; }
        public bool Enabled { get => enabled;  set=>enabled = value; }
        public float Delta_ms { get => delta_ms;  }
        public bool Pause { get => pause; set => pause = value; }

        public CustomerTimer() {
            increment = delta_ms / 1000;
        }
        public CustomerTimer(float x, float y, int t=5, float ra=10)
        {
            X = x;
            Y = y;
            timeleft = t;
            radius = ra;
            increment = delta_ms / 1000;
        }

        public void ResetTimer()
        {
            timeleft = setTime;
        }

        public void SetCurrentTime(float time)
        {
            if(time>= 0 && time<=setTime)
            {
                timeleft = time;
            }
        }

        public void SetTime(float  time)
        {
            timeleft = setTime = (time>=0 ? time :-time);

        }

        public void SetDelta(float delta)
        {
            delta_ms = delta;
            increment = delta_ms / 1000;
        }
        public void OnPaint(object sender,PaintEventArgs e)
        {
            if (!Enabled) { return; }

            graphic = e.Graphics;
            float angle =360 -  360 * (timeleft / setTime);
            graphic.FillPie(Brushes.Yellow, X, Y, Radius, Radius, -90,angle);

            if(timeleft<=0)
            {
                if (Looped) ResetTimer();
            }
            else
            {
                if (!Pause)
                {
                    timeleft -= delta_ms/1000;
                }
            }

        }
    }
}