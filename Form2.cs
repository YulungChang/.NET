using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 選餐機器
{
    public partial class Form2 : Form
    {
        Form3 f3;
        Form4 f4;
        public Form2()
        {
            InitializeComponent();
            f3 = new Form3();
            f4 = new Form4();
        }

        private void food_button_Click(object sender, EventArgs e)
        {
            f3.Visible = true;
            this.Close();
        }

        private void drink_button_Click(object sender, EventArgs e)
        {
            f4.Visible = true;
            this.Close();
        }
    }
}
