using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
  
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbogender.SelectedIndex = 0;
            cbocivilstatus.SelectedIndex = 0;
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            lbldisplayfullname.Text = txtname.Text;
        }

        private void btnincreasewidth_Click(object sender, EventArgs e)
        {
            this.Width = 1000;
        }

        private void btndecreasewidth_Click(object sender, EventArgs e)
        {
            this.Width = 450;
        }

        private void btncenterform_Click(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
