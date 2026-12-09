using System.Drawing;
using System.Windows.Forms;

namespace RitualFlowerShop_V5
{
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
        public CustomerTimer(float x, float y, int t=5, float ra=10)
        {
            this.x = x;
            this.y = y;
            time_s = t;
            radius = ra;
            UpdateAnglePerFrame();
        }

        public void ResetTimer()
        {
            currentAngle = 0;
        }
        public void Render(object sender,PaintEventArgs e)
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