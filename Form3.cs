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
    public partial class Form3 : Form
    {
        Form6 f6;
        Form7 f7;
        Form8 f8;
        Form9 f9;
        Form10 f10;
        Form11 f11;
        Form12 f12;
        Form13 f13;
        Form14 f14;
        Form15 f15;
        Form16 f16;
        Form17 f17;
        public Form3()
        {
            InitializeComponent();
            f6 = new Form6();
            f7 = new Form7();
            f8 = new Form8();
            f9 = new Form9();
            f10 = new Form10();
            f11 = new Form11();
            f12 = new Form12();
            f13 = new Form13();
            f14 = new Form14();
            f15 = new Form15();
            f16 = new Form16();
            f17 = new Form17();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (breakfast_checkBox.Checked & lunch_checkBox.Checked)
            {
                MessageBox.Show("無法同時選取兩類", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                egg_checkBox.Checked = false;
                toast_checkBox.Checked = false;
                noodle_checkBox.Checked = false;
                rice_checkBox.Checked = false;
                dumpling_checkBox.Checked = false;
                hotpot_checkBox.Checked = false;
                breakfast_checkBox.Checked = false;
                lunch_checkBox.Checked = false;
            }else if(breakfast_checkBox.Checked & egg_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(6, 8);
                switch (randomNumber)
                {
                    case 6:
                        f6.Visible = true;
                        break;
                    case 7:
                        f7.Visible = true;
                        break;
                }
            }else if(breakfast_checkBox.Checked & toast_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(8, 10);
                switch (randomNumber)
                {
                    case 8:
                        f8.Visible = true;
                        break;
                    case 9:
                        f9.Visible = true;
                        break;
                }
            }else if(lunch_checkBox.Checked & noodle_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(10, 12);
                switch (randomNumber)
                {
                    case 10:
                        f10.Visible = true;
                        break;
                    case 11:
                        f11.Visible = true;
                        break;
                }
            }else if (lunch_checkBox.Checked & rice_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(12, 14);
                switch (randomNumber)
                {
                    case 12:
                        f12.Visible = true;
                        break;
                    case 13:
                        f13.Visible = true;
                        break;
                }
            }else if (lunch_checkBox.Checked & dumpling_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(14, 16);
                switch (randomNumber)
                {
                    case 14:
                        f14.Visible = true;
                        break;
                    case 15:
                        f15.Visible = true;
                        break;
                }
            }else if (lunch_checkBox.Checked & hotpot_checkBox.Checked)
            {
                Random random = new Random();
                int randomNumber = random.Next(16, 18);
                switch (randomNumber)
                {
                    case 16:
                        f16.Visible = true;
                        break;
                    case 17:
                        f17.Visible = true;
                        break;
                }
            }
        }
    }
}
