using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calccccccc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void button15_Click(object sender, EventArgs e)
        {
            Output.Text = "10 / 2 = " + (10 / 2);
        }

        
        private void label1_Click(object sender, EventArgs e)
        {

        }
        public static void Calculate()
            {

            }

        private void buttonX_Click(object sender, EventArgs e)
        {
            Output.Text = "8 * 8 = " + (8 * 8);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Output.Text = "312 + 64 = " + (312 + 64);
        }

        private void buttonSubtract_Click(object sender, EventArgs e)
        {
            Output.Text = "13 - 12 = " + (13 - 12);
        }
    }
}
