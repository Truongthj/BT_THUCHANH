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
    public partial class FormCalc : Form
    {
        private double a, b;
        public string Result { get; private set; }
        public FormCalc(string number1, string number2)
        {
            InitializeComponent();
            double.TryParse(number1, out a);
            double.TryParse(number2, out b);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Result = (a + b).ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            Result = (a - b).ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            Result = (a * b).ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (b == 0)
                Result = "Không chia được cho 0";
            else
                Result = (a / b).ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
