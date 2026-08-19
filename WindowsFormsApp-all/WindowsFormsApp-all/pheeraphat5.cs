using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp_all
{
    public partial class pheeraphat5 : Form
    {
        public pheeraphat5()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            X.Text = "0";
            Y.Text = "0";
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

           
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void X_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Enter(object sender, EventArgs e)
        {

        }

        private void Y_TextChanged(object sender, EventArgs e)
        {
         
        }


        private void Y_Enter(object sender, EventArgs e)
        {

        }

        private void GX_Enter(object sender, EventArgs e)
        {
   
        }

        private void GY_Enter(object sender, EventArgs e)
        {

        }

        private void GY_TextChanged(object sender, EventArgs e)
        {

        }

        private void FX_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
            FX.Text = ofx.ToString();
        }

        private void GY_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
            int ogy = (int)Math.Pow(NY, 2) + ofx;
            int ogx = (int)Math.Pow(NX, 2) - ogy + 1;
            GX.Text = ogy.ToString();
        }

        private void GX_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
            int ogy = (int)Math.Pow(NY, 2) + ofx;
            int ogx = (int)Math.Pow(NX, 2) - ogy + 1;
         
            GY.Text = ogx.ToString();
        }

        private void FXGX_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int fgPi = (int)Math.Pow(NX, 3) + 2 * (int)Math.Pow(NX, 2) - NX + 3;
            OPA.Text = fgPi.ToString();
        }

        private void FX_GX_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int fgMi = (int)Math.Pow(NX, 2) + NX + 1;
            OPB.Text = fgMi.ToString();
        }

        private void FXxGX_ENTER(object sender, EventArgs e)
        {
            int NX = int.Parse(X.Text);
            int NY = int.Parse(Y.Text);
            int fgMu = (int)Math.Pow(NX, 5) + 3 * (int)Math.Pow(NX, 2) - 2 * NX + 2;
            OPC.Text = fgMu.ToString();
        }
    }
}

//int NX = int.Parse(X.Text);
//int NY = int.Parse(Y.Text);


//int ofx = (int)Math.Pow(NX, 3) + (int)Math.Pow(NX, 2) + 2;
//int ogy = (int)Math.Pow(NY, 2) + ofx;
//int ogx = (int)Math.Pow(NX, 2) - ogy + 1;

//int fgPi = (int)Math.Pow(NX, 3) + 2 * (int)Math.Pow(NX, 2) - NX + 3;
//int fgMi = (int)Math.Pow(NX, 2) + NX + 1;
//int fgMu = (int)Math.Pow(NX, 5) + 3 * (int)Math.Pow(NX, 2) - 2 * NX + 2;

//FX.Text = ofx.ToString();
//GY.Text = ogx.ToString();
//GX.Text = ogy.ToString();

//OPA.Text = fgPi.ToString();
//OPB.Text = fgMi.ToString();
//OPC.Text = fgMu.ToString();