using System.Diagnostics;

namespace VoronoiStippling
{
    public partial class Form1 : Form
    {
        VoronoiStippling stippling;

        Image img;
        Image background;

        int n = 20_000;
        string path = "Lena.png";

        public Form1()
        {
            InitializeComponent();

            // Load background image and draw it onto the background bitmap
            background = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics gIn = Graphics.FromImage(background);
            Image inputImage = Bitmap.FromFile(path);
            gIn.DrawImage(inputImage, new Rectangle(-1, -1, background.Width, background.Height));

            // Create bitmap that will be displayed in the window
            img = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = img;

            // Create voronoi stippling class
            stippling = new VoronoiStippling(n, background, img);
            stippling.CreateInitialSetup();

            DrawVoronoi();
        }

        private void DrawVoronoi()
        {
            stippling.Draw();
            InvalidateCanvas();
        }

        private void InvalidateCanvas()
        {
            if (pictureBox1.InvokeRequired)
                pictureBox1.Invoke(InvalidateCanvas);
            else
                pictureBox1.Invalidate();
        }

        private void ButtonActive(Button bt, bool active)
        {
            if (bt.InvokeRequired)
                bt.Invoke(ButtonActive, bt, active);
            else
                bt.Enabled = active;
        }

        private async void stipplingBT_Click(object sender, EventArgs e)
        {
            Stopwatch s = new Stopwatch();

            double eps = 0.001;
            await Task.Run(() =>
            {
                ButtonActive(lloydBT, false);
                ButtonActive(bgBT, false);

                s.Start();
                stippling.Stipple(200, eps, DrawVoronoi);
                s.Stop();

                DrawVoronoi();
                ButtonActive(bgBT, true);
                ButtonActive(lloydBT, true);
            });
        }

        private async void bgBT_Click(object sender, EventArgs e)
        {
            stippling.SwapDisplay();

            await Task.Run(() =>
            {
                ButtonActive(bgBT, false);
                DrawVoronoi();
                ButtonActive(bgBT, true);
            });
        }
    }
}
