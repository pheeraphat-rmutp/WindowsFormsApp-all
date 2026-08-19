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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                double mid, final, total;
                string grade = "";

                mid = Convert.ToDouble(textBox1.Text);
                final = Convert.ToDouble(textBox2.Text);
                total = mid + final;

                if (total >= 80)
                { grade = "A"; }
                else if ((total >= 70) && (total  <= 79))
                { grade = "B"; }
                else if ((total >= 60) && (total <= 69))
                { grade = "C"; }
                else if ((total >= 50) && (total <= 59))
                { grade = "D"; }
                else if (total <= 49)
                { grade = "F"; }

                textBox3.Text = grade;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                double mid, final, total;
                string grade = "";

                mid = Convert.ToDouble(textBox1.Text);
                final = Convert.ToDouble(textBox2.Text);
                total = mid + final;
                if (total >= 80)
                    { grade = "A"; }
                    else 
                    {if (total >= 70 && total <= 79)
                    { grade = "B"; }
                        else 
                        {if (total >= 60 && total <= 69)
                        { grade = "C"; }
                            else 
                            {if (total >= 50 && total <= 59)
                            { grade = "D"; }
                                else 
                                { grade = "F"; }
                              
                            }
                        }
                    }
                   textBox4.Text = grade;
                //double mid, final, total;
                //string grade = "";

                //mid = Convert.ToDouble(textBox1.Text);
                //final = Convert.ToDouble(textBox2.Text);
                //total = mid + final;

                //if (total <= 49)
                //{ grade = "F"; }
                //else if ((total >= 50) && (total <= 59))
                //{ grade = "D"; }
                //else if ((total >= 60) && (total <= 69))
                //{ grade = "C"; }
                //else if ((total >= 70) && (total <= 79))
                //{ grade = "B"; }
                //else if (total >= 80)
                //{ grade = "A"; }

                //textBox4.Text = grade;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                double mid, final, total;
                string grade = "";

                mid = Convert.ToDouble(textBox1.Text);
                final = Convert.ToDouble(textBox2.Text);
                total = mid + final;
                if (total > 100)
                    { MessageBox.Show("คะแนนไม่ถูกต้อง"); }
                else
                {
                    if (total >= 80)
                    { grade = "A"; }
                    else if (total >= 70)
                    { grade = "B"; }
                    else if (total >= 60)
                    { grade = "C"; }
                    else if (total >= 50)
                    { grade = "D"; }
                    else
                    { grade = "F"; }

                    textBox5.Text = grade;
                }
               
            }
        }
    }
}
