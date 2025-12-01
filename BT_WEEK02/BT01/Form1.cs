using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormCalc fc = new FormCalc(txtNumber1.Text, txtNumber2.Text);
            if (fc.ShowDialog() == DialogResult.OK)
            {
                txtAnswer.Text = fc.Result;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormNumber fn = new FormNumber();
            if (fn.ShowDialog() == DialogResult.OK)
            {
                if (fn.SelectedNumber == "")
                {
                    // Delete All 
                    txtNumber1.Text = "";
                    txtNumber2.Text = "";
                    txtAnswer.Text = "";
                }
                else
                {
                    // điền vào ô trống
                    if (txtNumber1.Text == "")
                        txtNumber1.Text = fn.SelectedNumber;
                    else
                        txtNumber2.Text = fn.SelectedNumber;
                }
            }
        }
    }
}
