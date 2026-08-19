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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            textBox1.Text = dateTimePicker1.Value.ToShortDateString();
            switch (dateTimePicker1.Value.Month)
            {
                case 1:
                    textBox2.Text = "มกราคม";
                    break;

                case 2:
                    textBox2.Text = "กุมภาพันธ์";
                    break;

                case 3:
                    textBox2.Text = "มีนาคม";
                    break;

                case 4:
                    textBox2.Text = "เมษายน";
                    break;

                case 5:
                    textBox2.Text = "พฤษภาคม";
                    break;

                case 6:
                    textBox2.Text = "มิถุนายน";
                    break;

                case 7:
                    textBox2.Text = "กรกฎาคม";
                    break;

                case 8:
                    textBox2.Text = "สิงหาคม";
                    break;

                case 9:
                    textBox2.Text = "กันยายน";
                    break;

                case 10:
                    textBox2.Text = "ตุลาคม";
                    break;

                case 11:
                    textBox2.Text = "พฤศจิกายน";
                    break;

                case 12:
                    textBox2.Text = "ธันวาคม";
                    break;

                default:
                    textBox2.Text = "ไม่มีเดือนนี้";
                    break;
            }
            textBox2.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ต้องการออกจากระบบหรือไม่", "ออกจากระบบ", MessageBoxButtons.OKCancel)
              == DialogResult.OK)
            {
                this.Close();
            }

        }
    }
}
