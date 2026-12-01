using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceshipWar
{
    public struct Position2D
    {
        public float x;
        public float y;
    }

    public struct HalfSize2D
    {
        public float x;
        public float y;
    }

     abstract public class Shape
    {
        protected Position2D pos;
        protected HalfSize2D hsize;

        public Shape()
        {

        }

        public Shape(float x,float y,float sx,float sy)
        {
            this.pos.x = x;
            this.pos.y = y;
            this.hsize.x = sx / 2;
            this.hsize.y = sy / 2;
        }

        public void SetPosition(float x, float y)
        {
            this.pos.x = x;
            this.pos.y = y;
        }

        public void SetPositionFromOffset(int x,int y)
        {
            this.pos.x = x + hsize.x;
            this.pos.y = y + hsize.y;
        }

        public void SetSize(float x, float y)
        {
            hsize.x = Math.Abs(x) / 2;
            hsize.y = Math.Abs(y) / 2;
        }
        public void GetRanges(out int minX, out int minY, out int maxX, out int maxY)
        {
            minX = (int)(pos.x - hsize.x);
            minY = (int)(pos.y - hsize.x);
            maxX = (int)(pos.x + hsize.x);
            maxY = (int)(pos.y + hsize.y);
        }
        static public bool Intersect(Shape a , Shape b)
        {
            return Math.Abs(a.pos.x - b.pos.x) <= Math.Abs(a.hsize.x + b.hsize.x)  &&
                   Math.Abs(a.pos.y - b.pos.y) <= Math.Abs(a.hsize.y + b.hsize.y) ;
        }
        
        static public Position2D CenterPoint(Shape a,Shape b)
        {
            Position2D pos = new Position2D();
            pos.x = (a.pos.x +b.pos.x) / 2;
            pos.y = (a.pos.y + b.pos.y) / 2;
            return pos;
        }

    }
}
