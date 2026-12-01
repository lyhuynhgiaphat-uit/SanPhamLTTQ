using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace SpaceshipWar
{
  
    abstract public class Entity :Shape
    {
        protected Graphics g;
        protected string texture ;
        bool Visible = true;

        protected void UseSizeOfTexture()
        {
            Image txt = TextureManager.GetTexture(texture);
            this.hsize.y = txt.Height/2;
            this.hsize.x = txt.Width/2;
        }

        virtual public  void Render(PaintEventArgs e)
        {
            g = e.Graphics;
            float renderx = this.pos.x - this.hsize.x ;
            float rendery = this.pos.y - this.hsize.y;
             g.DrawImage(TextureManager.GetTexture(texture), renderx, rendery,hsize.x*2,hsize.y*2); 
        }

        virtual public void RenderHitbox(PaintEventArgs e)
        {
            g = e.Graphics;
            float renderx = this.pos.x - this.hsize.x;
            float rendery = this.pos.y - this.hsize.y;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
            {
                g.FillRectangle(brush, renderx, rendery, hsize.x * 2, hsize.y * 2);
            }
        }
    }
}
