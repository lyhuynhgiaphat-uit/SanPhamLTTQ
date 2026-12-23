using System;
using System.Drawing;
using System.Windows.Forms;

public class AlphaPanel : Panel
{

    public AlphaPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor |
             ControlStyles.UserPaint |
             ControlStyles.AllPaintingInWmPaint, true);
        SetStyle(ControlStyles.OptimizedDoubleBuffer, false);
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }  // paint nothing

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x20; // WS_EX_TRANSPARENT
            return cp;
        }
    }
}