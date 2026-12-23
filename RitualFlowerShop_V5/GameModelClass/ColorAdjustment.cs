using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace RitualFlowerShop_V5
{
    public class ColorAdjustment

    {
        public static ColorMatrix MakeSaturationMatrix(float s)
        {
            const float lr = 0.3086f, lg = 0.6094f, lb = 0.0820f;
            float sr = (1 - s) * lr, sg = (1 - s) * lg, sb = (1 - s) * lb;
            return new ColorMatrix(new float[][]
            {
            new float[] { sr + s, sr,     sr,     0, 0 },
            new float[] { sg,     sg + s, sg,     0, 0 },
            new float[] { sb,     sb,     sb + s, 0, 0 },
            new float[] { 0,      0,      0,      1, 0 },
            new float[] { 0,      0,      0,      0, 1 }
            });
        }

    }
}
