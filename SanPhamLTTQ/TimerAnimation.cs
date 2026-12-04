using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SanPhamLTTQ
{
    public class TimerAnimation
    {
        float time;
        float tickAngle;
        float currentAngle = 0;
        float x, y;
        float size;
        bool looped = false;
        bool enabled = true;

        Graphics g;

        public event Action Finished;
     
        public float Time { get => time; }
        public bool Looped  { get => looped; set => looped = value; }

        public TimerAnimation()
        {

        }

        public TimerAnimation(float time,float frameInterval,float s,float x,float y)
        {
            this.size = s;
            this.x = x;
            this.y = y;
            this.time = time;
            tickAngle =360/( time *(1000/frameInterval));
        }

        public void Render(PaintEventArgs e)
        {
            g = e.Graphics;
            g.FillPie(Brushes.Yellow, x, y, size, size, -90, currentAngle);
            currentAngle += tickAngle;
            if(currentAngle >=360 && enabled)
            {
                if (looped) 
                { 
                    currentAngle = 0;
                }
                else
                {
                    enabled = false;
                }
                Finished?.Invoke();
            }
        }
    }
}
