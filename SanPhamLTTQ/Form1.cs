namespace SanPhamLTTQ
{
    public partial class Form1 : Form
    {
        int frameInterval = 16;
        int time = 10;
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        TimerAnimation t;
        public Form1()
        {
            InitializeComponent();
            t = new TimerAnimation(time, frameInterval, 100, 200, 200);
            t.Looped = true;
        }

        private void Run(object sender,EventArgs e)
        {
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            t.Render(e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DoubleBuffered = true;
            timer.Interval = frameInterval;
            timer.Enabled = true;
            timer.Tick += Run;
            timer.Start();
        }
    }
}
