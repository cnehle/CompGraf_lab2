using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Lab2_task3
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        private Bitmap currentResultImage;

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    originalImage = new Bitmap(openFileDialog.FileName);
                    pictureBoxOriginal.Image = originalImage;

                    // Применяем текущие настройки к новому изображению
                    ApplyHSVAdjustments();
                    buttonSave.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (currentResultImage != null)
            {
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|BMP Image|*.bmp";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImageFormat format = ImageFormat.Jpeg;
                        switch (System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower())
                        {
                            case ".png": format = ImageFormat.Png; break;
                            case ".bmp": format = ImageFormat.Bmp; break;
                        }

                        currentResultImage.Save(saveFileDialog.FileName, format);
                        MessageBox.Show("Изображение успешно сохранено!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                    }
                }
            }
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            // Обновляем значения labels
            labelHueValue.Text = $"{trackBarHue.Value}°";
            labelSaturationValue.Text = $"{trackBarSaturation.Value}%";
            labelValueValue.Text = $"{trackBarValue.Value}%";

            if (originalImage != null)
            {
                ApplyHSVAdjustments();
            }
        }

        private void ApplyHSVAdjustments()
        {
            if (originalImage == null) return;

            try
            {
                currentResultImage = AdjustHSV(originalImage,
                    trackBarHue.Value,
                    trackBarSaturation.Value,
                    trackBarValue.Value);

                pictureBoxResult.Image = currentResultImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обработки изображения: {ex.Message}");
            }
        }

        private Bitmap AdjustHSV(Bitmap original, int hueAdjust, int saturationAdjust, int valueAdjust)
        {
            Bitmap result = new Bitmap(original.Width, original.Height);

            // Преобразуем проценты в коэффициенты
            float saturationFactor = 1 + saturationAdjust / 100.0f;
            float valueFactor = 1 + valueAdjust / 100.0f;

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);

                    // Конвертируем RGB в HSV
                    ColorHsv hsv = RgbToHsv(originalColor);

                    // Применяем корректировки
                    hsv.H = (hsv.H + hueAdjust + 360) % 360; // Корректировка оттенка
                    hsv.S = Math.Max(0, Math.Min(1, hsv.S * saturationFactor)); // Корректировка насыщенности
                    hsv.V = Math.Max(0, Math.Min(1, hsv.V * valueFactor)); // Корректировка яркости

                    // Конвертируем обратно в RGB
                    Color adjustedColor = HsvToRgb(hsv);
                    result.SetPixel(x, y, adjustedColor);
                }
            }

            return result;
        }

        // Структура для представления цвета в HSV
        public struct ColorHsv
        {
            public double H; // Оттенок (0-360)
            public double S; // Насыщенность (0-1)
            public double V; // Яркость (0-1)
        }

        // Конвертация RGB в HSV
        private ColorHsv RgbToHsv(Color color)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            ColorHsv hsv = new ColorHsv();

            // Вычисление оттенка
            if (delta == 0)
            {
                hsv.H = 0;
            }
            else if (max == r)
            {
                hsv.H = 60 * (((g - b) / delta) % 6);
            }
            else if (max == g)
            {
                hsv.H = 60 * (((b - r) / delta) + 2);
            }
            else if (max == b)
            {
                hsv.H = 60 * (((r - g) / delta) + 4);
            }

            if (hsv.H < 0) hsv.H += 360;

            // Вычисление насыщенности
            hsv.S = max == 0 ? 0 : delta / max;

            // Вычисление яркости
            hsv.V = max;

            return hsv;
        }

        // Конвертация HSV в RGB
        private Color HsvToRgb(ColorHsv hsv)
        {
            double h = hsv.H;
            double s = hsv.S;
            double v = hsv.V;

            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = v - c;

            double r = 0, g = 0, b = 0;

            if (h >= 0 && h < 60)
            {
                r = c; g = x; b = 0;
            }
            else if (h >= 60 && h < 120)
            {
                r = x; g = c; b = 0;
            }
            else if (h >= 120 && h < 180)
            {
                r = 0; g = c; b = x;
            }
            else if (h >= 180 && h < 240)
            {
                r = 0; g = x; b = c;
            }
            else if (h >= 240 && h < 300)
            {
                r = x; g = 0; b = c;
            }
            else if (h >= 300 && h < 360)
            {
                r = c; g = 0; b = x;
            }

            return Color.FromArgb(
                (int)((r + m) * 255),
                (int)((g + m) * 255),
                (int)((b + m) * 255)
            );
        }
    }
}