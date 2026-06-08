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
    public partial class Form1 : Form
    {

        Form2 f2;
        public Form1()
        {
            InitializeComponent();
            f2 = new Form2();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (account_textBox.Text == "中山醫" & password_textBox.Text == "1234")
            {
                f2.Visible = true;
            }
            else
            {
                MessageBox.Show("密碼輸入錯誤，請重新輸入", "密碼錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                account_textBox.Text = "";
                password_textBox.Text = "";
            }
        }
    }
}
