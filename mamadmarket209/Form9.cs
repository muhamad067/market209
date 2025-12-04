using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mamadmarket209
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form11 insideForm = new Form11();
            insideForm.TopLevel = false;
            this.Controls.Add(insideForm);
            insideForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 insideForm = new Form12();
            insideForm.TopLevel = false;
            this.Controls.Add(insideForm);
            insideForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form13 insideForm = new Form13();
            insideForm.TopLevel = false;
            this.Controls.Add(insideForm);
            insideForm.Show();
        }
    }
}
