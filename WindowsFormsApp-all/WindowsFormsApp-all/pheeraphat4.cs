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
    public partial class pheeraphat4 : Form
    {
        public pheeraphat4()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);


            int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
            int ogy = (int)Math.Pow(NY, 2) + ofx;
            int ogx = (int)Math.Pow(NX, 2) - ogy + 1;

            int fgPi = (int)Math.Pow(NX, 3) + 2 * (int)Math.Pow(NX, 2) - NX + 3;
            int fgMi = (int)Math.Pow(NX, 2) + NX + 1;
            int fgMu = (int)Math.Pow(NX, 5) + 3 * (int)Math.Pow(NX, 2) - 2 * NX + 2;

            FX.Text = ofx.ToString();
            GY.Text = ogx.ToString();
            GX.Text =  ogy.ToString();

            OPA.Text = fgPi.ToString();
            OPB.Text = fgMi.ToString();
            OPC.Text = fgMu.ToString();

            //--------------
            //int NX = int.Parse(X.Text);
            //int NY = int.Parse(Y.Text);

            //int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
            //int ogy = (int)Math.Pow(NY, 2) + ofx;
            //int ogx = (int)Math.Pow(NX, 2) - ogy + 1;


            //int fgPi = ofx + ogx;
            //int fgMi = ofx - ogx;
            //int fgMu = ofx * ogx;


            //FX.Text = ofx.ToString();
            //GY.Text = ogy.ToString();
            //GX.Text = ogx.ToString();

            //OPA.Text = fgPi.ToString();
            //OPB.Text = fgMi.ToString();
            //OPC.Text = fgMu.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void X_Enter(object sender, EventArgs e)
        {

        }
    }
}
