using System.Windows.Forms;
using System;

namespace Lab2_task3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox pictureBoxOriginal;
        private PictureBox pictureBoxResult;
        private TrackBar trackBarHue;
        private TrackBar trackBarSaturation;
        private TrackBar trackBarValue;
        private Label labelHue;
        private Label labelSaturation;
        private Label labelValue;
        private Button buttonLoad;
        private Button buttonSave;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private Label labelHueValue;
        private Label labelSaturationValue;
        private Label labelValueValue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBoxOriginal = new PictureBox();
            this.pictureBoxResult = new PictureBox();
            this.trackBarHue = new TrackBar();
            this.trackBarSaturation = new TrackBar();
            this.trackBarValue = new TrackBar();
            this.labelHue = new Label();
            this.labelSaturation = new Label();
            this.labelValue = new Label();
            this.buttonLoad = new Button();
            this.buttonSave = new Button();
            this.openFileDialog = new OpenFileDialog();
            this.saveFileDialog = new SaveFileDialog();
            this.labelHueValue = new Label();
            this.labelSaturationValue = new Label();
            this.labelValueValue = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarHue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarValue)).BeginInit();

            // Form
            this.Text = "RGB to HSV Converter";
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBox для оригинального изображения
            this.pictureBoxOriginal.Location = new System.Drawing.Point(20, 20);
            this.pictureBoxOriginal.Size = new System.Drawing.Size(400, 300);
            this.pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;

            // PictureBox для результата
            this.pictureBoxResult.Location = new System.Drawing.Point(20, 330);
            this.pictureBoxResult.Size = new System.Drawing.Size(400, 300);
            this.pictureBoxResult.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxResult.BorderStyle = BorderStyle.FixedSingle;

            // Кнопка загрузки
            this.buttonLoad.Location = new System.Drawing.Point(450, 20);
            this.buttonLoad.Size = new System.Drawing.Size(150, 30);
            this.buttonLoad.Text = "Загрузить изображение";
            this.buttonLoad.Click += new EventHandler(this.buttonLoad_Click);

            // Кнопка сохранения
            this.buttonSave.Location = new System.Drawing.Point(450, 60);
            this.buttonSave.Size = new System.Drawing.Size(150, 30);
            this.buttonSave.Text = "Сохранить результат";
            this.buttonSave.Enabled = false;
            this.buttonSave.Click += new EventHandler(this.buttonSave_Click);

            // Настройки TrackBar для Hue
            this.trackBarHue.Location = new System.Drawing.Point(450, 130);
            this.trackBarHue.Size = new System.Drawing.Size(400, 45);
            this.trackBarHue.Minimum = -180;
            this.trackBarHue.Maximum = 180;
            this.trackBarHue.Value = 0;
            this.trackBarHue.TickFrequency = 30;
            this.trackBarHue.Scroll += new EventHandler(this.trackBar_Scroll);

            // Настройки TrackBar для Saturation
            this.trackBarSaturation.Location = new System.Drawing.Point(450, 230);
            this.trackBarSaturation.Size = new System.Drawing.Size(400, 45);
            this.trackBarSaturation.Minimum = -100;
            this.trackBarSaturation.Maximum = 100;
            this.trackBarSaturation.Value = 0;
            this.trackBarSaturation.TickFrequency = 20;
            this.trackBarSaturation.Scroll += new EventHandler(this.trackBar_Scroll);

            // Настройки TrackBar для Value
            this.trackBarValue.Location = new System.Drawing.Point(450, 330);
            this.trackBarValue.Size = new System.Drawing.Size(400, 45);
            this.trackBarValue.Minimum = -100;
            this.trackBarValue.Maximum = 100;
            this.trackBarValue.Value = 0;
            this.trackBarValue.TickFrequency = 20;
            this.trackBarValue.Scroll += new EventHandler(this.trackBar_Scroll);

            // Labels
            this.labelHue.Location = new System.Drawing.Point(450, 110);
            this.labelHue.Size = new System.Drawing.Size(100, 20);
            this.labelHue.Text = "Оттенок:";

            this.labelHueValue.Location = new System.Drawing.Point(750, 110);
            this.labelHueValue.Size = new System.Drawing.Size(100, 20);
            this.labelHueValue.Text = "0°";

            this.labelSaturation.Location = new System.Drawing.Point(450, 210);
            this.labelSaturation.Size = new System.Drawing.Size(100, 20);
            this.labelSaturation.Text = "Насыщенность:";

            this.labelSaturationValue.Location = new System.Drawing.Point(750, 210);
            this.labelSaturationValue.Size = new System.Drawing.Size(100, 20);
            this.labelSaturationValue.Text = "0%";

            this.labelValue.Location = new System.Drawing.Point(450, 310);
            this.labelValue.Size = new System.Drawing.Size(100, 20);
            this.labelValue.Text = "Яркость:";

            this.labelValueValue.Location = new System.Drawing.Point(750, 310);
            this.labelValueValue.Size = new System.Drawing.Size(100, 20);
            this.labelValueValue.Text = "0%";

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[] {
            this.pictureBoxOriginal,
            this.pictureBoxResult,
            this.trackBarHue,
            this.trackBarSaturation,
            this.trackBarValue,
            this.labelHue,
            this.labelSaturation,
            this.labelValue,
            this.buttonLoad,
            this.buttonSave,
            this.labelHueValue,
            this.labelSaturationValue,
            this.labelValueValue
        });

            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarHue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarValue)).EndInit();
        }
    }
}

