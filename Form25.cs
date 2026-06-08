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
    public partial class Form25 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form25()
        {
            InitializeComponent();
            f5 = new Form5();
            int total;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);
            int num3 = Convert.ToInt32(textBox3.Text);
            int total = 35 * num1 + 30 * num2 + 30 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?sca_esv=b92ff2ff420a2afa&sxsrf=ADLYWIIBuJP_Z8pwfMnBQgPRzjnDwbkHpg:1717229777722&q=%E9%A6%99%E5%BE%97%E7%BE%8E%E5%86%B0%E6%B2%99%E5%93%A5&source=lnms&uds=ADvngMh_SdoDdFiiNsnjtNRH_ukY6gvDaTDtj-Te7JawAF6c2s8dusSUwdjyJG-1Qoetm7I5632uEWQTA2gQmG20KFWPCX4pkC_sCXhCI8Kgi4Ps9DARZFCrUfDDIF2P2ijTFqLpCDX3mFCwBwVGZhj5xY0M5VbnUJDnXxQox8PJ5yTOEEytpMSyKBEPzyCUlGBiwG-gElEQLjtWaZo49ZTlKUUbGJX1IHdv9JUVNA8NvVetepsJ14UcQg54UcGU2B4KiQxTh4Qt14V76j4d_Wz1PN8kbNCY3w&sa=X&ved=2ahUKEwjeh5i3-7mGAxU1mFYBHUbnGhIQ0pQJegQIBxAB&biw=1396&bih=632&dpr=1.38";
            f5.url = url;
            address = "台中市南區工學路60號";
            f5.address = address;
            if (num1 > 0)
            {
                food = food + label2.Text + textBox1.Text + label5.Text;
            }
            if (num2 > 0)
            {
                food = food + "、" + label3.Text + textBox2.Text + label6.Text;
            }
            if (num3 > 0)
            {
                food = food + "、" + label4.Text + textBox3.Text + label7.Text;
            }
            f5.food = food;
            shop = label1.Text;
            f5.shop = shop;
            this.Close();
        }
    }
}
