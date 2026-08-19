using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp_all
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            T1.Text = B1.Text + " " + B2.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int a1 = int.Parse(B1.Text);
            int b1 = int.Parse(B2.Text);
            double c1 = a1 + b1;
            T2.Text = c1.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int a2 = int.Parse(B1.Text);
            int b2 = int.Parse(B2.Text);
            double c2 = a2 - b2;
            T3.Text = c2.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int a3 = int.Parse(B1.Text);
            int b3 = int.Parse(B2.Text);
            double c3 = a3 * b3;
            T4.Text = c3.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int a4 = int.Parse(B1.Text);
            int b4 = int.Parse(B2.Text);
            double c4 = a4 / b4;
            T5.Text = c4.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int a5 = int.Parse(B1.Text);
            int b5 = int.Parse(B2.Text);
            double c5 = a5 % b5;
            T6.Text = c5.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int a6 = int.Parse(B1.Text);
            int c6 = a6 * a6;
            T7.Text = c6.ToString();
        }
    }
}
