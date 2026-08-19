using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_all;

namespace WindowsFormsApp_Flowchart_Pheeraphat
{
    public partial class MainBox : Form
    {
        public MainBox()
        {
            InitializeComponent();
        }

        private void so_Load(object sender, EventArgs e)
        {

        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void พนฐานการเขยนToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Menu1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void Menu2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void Menu3_Click(object sender, EventArgs e)
        {
            pheeraphat4 pheeraphat4 = new pheeraphat4();
            pheeraphat4.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ต้องการออกจากระบบหรือไม่", "ออกจากระบบ", MessageBoxButtons.OKCancel)
                == DialogResult.OK)
            {
                this.Close();
            }
    
        }

        private void หารเขยนอลกอรทมแบบดำ1ลำดบ2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pheeraphat5 pheeraphat5 = new pheeraphat5();
            pheeraphat5.Show();

        }

        private void การใชIfทางเดยวToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 Form4 = new Form4();
            Form4.Show();
        }

        private void การใชCaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 Form5 = new Form5();
            Form5.Show();
        }
    }
}
