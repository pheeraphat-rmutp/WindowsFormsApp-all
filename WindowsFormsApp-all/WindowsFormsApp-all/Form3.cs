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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void pheeraphat_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Box4.Text = Box1.Text;
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Box4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Box5.Text = Box2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Box6.Text = Box3.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Box1.Text = string.Empty;
            Box2.Text = string.Empty;
            Box3.Text = string.Empty;
            Box4.Text = string.Empty;
            Box5.Text = string.Empty;
            Box6.Text = string.Empty;

        }
    }
}
