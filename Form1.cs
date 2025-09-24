using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace lab2
{
    public partial class Form1 : Form
    {
        int[] pixels, pixels2;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog { Filter = "Images|*.bmp;*.jpg;*.jpeg;*.png" })
            {
                if (openDialog.ShowDialog() != DialogResult.OK) return;

                var bmp = new Bitmap(openDialog.FileName);
                pictureBox1.Image = bmp;

                var bmp1 = (Bitmap)bmp.Clone();
                var bmp2 = (Bitmap)bmp.Clone();

                pixels = new int[256];
                pixels2 = new int[256];

                ProcessGray(bmp1, AverageGray, pixels, pictureBox2);
                ProcessGray(bmp2, WeightedGray, pixels2, pictureBox3);

                ImageDifference_Amplify(bmp1, bmp2);
                UpdateHistogram();
            }
        }

        private void ProcessGray(Bitmap bmp, Func<Color, int> grayFunc, int[] hist, PictureBox targetBox)
        {
            int w = bmp.Width, h = bmp.Height;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    int g = grayFunc(c);
                    hist[g]++;
                    bmp.SetPixel(x, y, Color.FromArgb(g, g, g));
                }
            }
            targetBox.Image = bmp;
        }

        private int AverageGray(Color c) => (c.R + c.G + c.B) / 3;
        private int WeightedGray(Color c) => (int)(0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B);

        private void ImageDifference_Amplify(Bitmap a, Bitmap b, int factor = 4)
        {
            int w = Math.Min(a.Width, b.Width);
            int h = Math.Min(a.Height, b.Height);
            var outBmp = new Bitmap(w, h);

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int ga = a.GetPixel(x, y).R;
                    int gb = b.GetPixel(x, y).R;
                    int d = Math.Min(255, Math.Abs(ga - gb) * factor);
                    outBmp.SetPixel(x, y, Color.FromArgb(d, d, d));
                }

            pictureBox4.Image = outBmp;
        }


        private void UpdateHistogram()
        {
            var s1 = chart1.Series["equalG"];
            var s2 = chart1.Series["differentG"];
            s1.Points.Clear();
            s2.Points.Clear();

            for (int i = 0; i < 256; i++)
            {
                s1.Points.AddY(pixels[i]);
                s2.Points.AddY(pixels2[i]);
            }
            chart1.Update();
        }
    }
}
