using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;

namespace Lab2_task2
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        private Bitmap redChannelImage;
        private Bitmap greenChannelImage;
        private Bitmap blueChannelImage;

        public Form1()
        {
            InitializeComponent();
            ConfigureChart();
        }

        private void ConfigureChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            // Создаем три области для графиков
            ChartArea redArea = new ChartArea("RedArea");
            ChartArea greenArea = new ChartArea("GreenArea");
            ChartArea blueArea = new ChartArea("BlueArea");

            chart1.ChartAreas.Add(redArea);
            chart1.ChartAreas.Add(greenArea);
            chart1.ChartAreas.Add(blueArea);

            // Настройка осей для каждой области
            foreach (ChartArea area in chart1.ChartAreas)
            {
                area.AxisX.Title = "Интенсивность";
                area.AxisX.Minimum = 0;
                area.AxisX.Maximum = 255;
                area.AxisY.Title = "Количество пикселей";
            }

            // Создаем серии для каждого канала
            Series redSeries = new Series("Красный");
            redSeries.ChartType = SeriesChartType.Column;
            redSeries.Color = Color.Red;
            redSeries.ChartArea = "RedArea";

            Series greenSeries = new Series("Зеленый");
            greenSeries.ChartType = SeriesChartType.Column;
            greenSeries.Color = Color.Green;
            greenSeries.ChartArea = "GreenArea";

            Series blueSeries = new Series("Синий");
            blueSeries.ChartType = SeriesChartType.Column;
            blueSeries.Color = Color.Blue;
            blueSeries.ChartArea = "BlueArea";

            chart1.Series.Add(redSeries);
            chart1.Series.Add(greenSeries);
            chart1.Series.Add(blueSeries);
        }

        private void ExtractColorChannels(Bitmap image)
        {
            redChannelImage = new Bitmap(image.Width, image.Height);
            greenChannelImage = new Bitmap(image.Width, image.Height);
            blueChannelImage = new Bitmap(image.Width, image.Height);

            BitmapData originalData = image.LockBits(new Rectangle(0, 0, image.Width, image.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            BitmapData redData = redChannelImage.LockBits(new Rectangle(0, 0, redChannelImage.Width, redChannelImage.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData greenData = greenChannelImage.LockBits(new Rectangle(0, 0, greenChannelImage.Width, greenChannelImage.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData blueData = blueChannelImage.LockBits(new Rectangle(0, 0, blueChannelImage.Width, blueChannelImage.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = originalData.Stride;

            byte[] originalBytes = new byte[stride * image.Height];
            byte[] redBytes = new byte[stride * image.Height];
            byte[] greenBytes = new byte[stride * image.Height];
            byte[] blueBytes = new byte[stride * image.Height];

            System.Runtime.InteropServices.Marshal.Copy(originalData.Scan0, originalBytes, 0, originalBytes.Length);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    int index = y * stride + x * 3;

                    byte b = originalBytes[index];
                    byte g = originalBytes[index + 1];
                    byte r = originalBytes[index + 2];

                    redBytes[index] = 0;       // B = 0
                    redBytes[index + 1] = 0;   // G = 0
                    redBytes[index + 2] = r;   // R = r

                    greenBytes[index] = 0;     // B = 0
                    greenBytes[index + 1] = g; // G = g
                    greenBytes[index + 2] = 0; // R = 0

                    blueBytes[index] = b;      // B = b
                    blueBytes[index + 1] = 0;  // G = 0
                    blueBytes[index + 2] = 0;  // R = 0
                }
            }

            System.Runtime.InteropServices.Marshal.Copy(redBytes, 0, redData.Scan0, redBytes.Length);
            System.Runtime.InteropServices.Marshal.Copy(greenBytes, 0, greenData.Scan0, greenBytes.Length);
            System.Runtime.InteropServices.Marshal.Copy(blueBytes, 0, blueData.Scan0, blueBytes.Length);

            image.UnlockBits(originalData);
            redChannelImage.UnlockBits(redData);
            greenChannelImage.UnlockBits(greenData);
            blueChannelImage.UnlockBits(blueData);
        }

        private void BuildHistograms(Bitmap image)
        {
            int[] redHistogram = new int[256];
            int[] greenHistogram = new int[256];
            int[] blueHistogram = new int[256];

            Array.Clear(redHistogram, 0, 256);
            Array.Clear(greenHistogram, 0, 256);
            Array.Clear(blueHistogram, 0, 256);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixelColor = image.GetPixel(x, y);
                    redHistogram[pixelColor.R]++;
                    greenHistogram[pixelColor.G]++;
                    blueHistogram[pixelColor.B]++;
                }
            }

            chart1.Series["Красный"].Points.Clear();
            chart1.Series["Зеленый"].Points.Clear();
            chart1.Series["Синий"].Points.Clear();

            for (int i = 0; i < 256; i++)
            {
                chart1.Series["Красный"].Points.AddXY(i, redHistogram[i]);
                chart1.Series["Зеленый"].Points.AddXY(i, greenHistogram[i]);
                chart1.Series["Синий"].Points.AddXY(i, blueHistogram[i]);
            }

            chart1.Invalidate();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    originalImage = new Bitmap(openFileDialog.FileName);
                    pictureBoxOriginal.Image = originalImage;

                    ExtractColorChannels(originalImage);

                    pictureBoxRed.Image = redChannelImage;
                    pictureBoxGreen.Image = greenChannelImage;
                    pictureBoxBlue.Image = blueChannelImage;

                    BuildHistograms(originalImage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки изображения: " + ex.Message);
                }
            }
        }
    }
}
