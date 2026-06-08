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
    public partial class Form6 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form6()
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
            total = 80 * num1 + 70 * num2 + 65 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?gs_ssp=eJzj4tVP1zc0TM8tTzfKs8wzYLRSMagwNjGzNE4xTbFMtbRITDWwtDKoSDYyNrC0NDAxNjMzNk4x8OJ_Nn3Xs_lbnk1f-WJ298slrQDXRxkL&q=%E6%97%BA%E6%9F%B4%E6%97%A9%E8%9B%8B%E9%A4%85&oq=%E6%9C%9B%E6%9F%B4%E6%97%A9&gs_lcrp=EgZjaHJvbWUqEggBEC4YDRivARjHARiABBiOBTIGCAAQRRg5MhIIARAuGA0YrwEYxwEYgAQYjgUyCggCEAAYgAQYogQyCggDEAAYogQYiQXSAQoxNDI0NWowajE1qAIAsAIA&sourceid=chrome&ie=UTF-8";
            f5.url = url;
            address = "台中市南區大慶街一段275號";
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
