using Lab2_task3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab2_task3
{
    public partial class Main : Form
    {
        private Form2 form2; // задание 2
        private Form1 form1; // задание 3
        private Form3 form3; // задание 1
        public Main()
        {
            InitializeComponent();
            form2 = new Form2() { Visible = false };
            form1 = new Form1() { Visible = false };
            form3 = new Form3() { Visible = false };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            form3.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            form2.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            form1.Visible = true;
        }
    }
}
