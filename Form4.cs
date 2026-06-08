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
    public partial class Form4 : Form
    {
        Form18 f18;
        Form19 f19;
        Form20 f20;
        Form21 f21;
        Form22 f22;
        Form23 f23;
        Form24 f24;
        Form25 f25;
        Form26 f26;
        Form27 f27;
        public Form4()
        {
            InitializeComponent();
            f18 = new Form18();
            f19 = new Form19();
            f20 = new Form20();
            f21 = new Form21();
            f22 = new Form22();
            f23 = new Form23();
            f24 = new Form24();
            f25 = new Form25();
            f26 = new Form26();
            f27 = new Form27();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (milk_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(18, 20);
                switch (randomNumber)
                {
                    case 18:
                        f18.Visible = true;
                        break;
                    case 19:
                        f19.Visible = true;
                        break;
                }
            }else if (tea_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(20, 22);
                switch (randomNumber)
                {
                    case 20:
                        f20.Visible = true;
                        break;
                    case 21:
                        f21.Visible = true;
                        break;
                }
            }else if (juice_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(22, 24);
                switch (randomNumber)
                {
                    case 22:
                        f22.Visible = true;
                        break;
                    case 23:
                        f23.Visible = true;
                        break;
                }
            }else if (smoothie_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(24, 26);
                switch (randomNumber)
                {
                    case 24:
                        f24.Visible = true;
                        break;
                    case 25:
                        f25.Visible = true;
                        break;
                }
            }else if (cake_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(26, 28);
                switch (randomNumber)
                {
                    case 26:
                        f26.Visible = true;
                        break;
                    case 27:
                        f27.Visible = true;
                        break;
                }
            }
        }
    }
}