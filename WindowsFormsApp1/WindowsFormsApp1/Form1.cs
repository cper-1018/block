using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //for (int i = 0; i < 10; i+=1)
            //{
            //    textBox1.Text += "Hello" + Environment.NewLine;
            //}
            for (int i = 0; i < 8; i += 1)
            {
                for (int j = 0; j < 12; j += 1)
                {
                    textBox1.Text += "■";
                }
                textBox1.Text+= Environment.NewLine;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
