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
    public partial class FormNumber : Form
    {
        public string SelectedNumber { get; private set; }
        public FormNumber()
        {
            InitializeComponent();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            SelectedNumber = btn.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            SelectedNumber = "";  // Gán rỗng
            this.DialogResult = DialogResult.OK; // Quay về Form1
            this.Close();
        }
    }
}
