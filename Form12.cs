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
    public partial class Form12 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form12()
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
            int total = 65 * num1 + 55 * num2 + 50 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E8%93%8B%E5%9C%A8%E9%80%99%E8%A3%A1&sca_esv=87931902054ff09b&sxsrf=ADLYWIKIF7SJUUnZNBDc-T31NphOx28Cqg%3A1717225375117&ei=n8daZs3uBpibvr0P2YKpwAI&ved=0ahUKEwiNuu6D67mGAxWYja8BHVlBCigQ4dUDCBA&uact=5&oq=%E8%93%8B%E5%9C%A8%E9%80%99%E8%A3%A1&gs_lp=Egxnd3Mtd2l6LXNlcnAiDOiTi-WcqOmAmeijoTIKECMYgAQYJxiKBTIOEC4YgAQYxwEYjgUYrwEyBRAAGIAEMgQQABgeMgQQABgeMgYQABgeGA8yBhAAGAUYHjICECYyHRAuGIAEGMcBGI4FGK8BGJcFGNwEGN4EGOAE2AECSOsiUOUJWK4gcAF4AZABAJgBxQGgAagJqgEDNy41uAEDyAEA-AEBmAINoALuCagCFMICBxAjGCcY6gLCAhAQLhjHARgnGOoCGI4FGK8BwgIHEC4YJxjqAsICFBAAGIAEGOMEGLQCGOkEGOoC2AEBwgIdEC4YgAQY4wQYtAIYxwEY6QQY6gIYjgUYrwHYAQHCAhQQABjjBBi0AhiJBRjpBBjqAtgBAcICCBAAGAUYHhgPwgILEC4YgAQYxwEYrwHCAg4QLhiABBixAxjHARivAcICCxAuGIAEGLEDGIMBwgIIEAAYgAQYsQPCAg4QABiABBixAxiDARiKBcICCxAuGIAEGNEDGMcBwgIIEAAYgAQYogTCAggQABiiBBiJBZgDDLoGBggBEAEYAboGBggCEAEYFJIHBTguNC4xoAf-MA&sclient=gws-wiz-serp";
            f5.url = url;
            address = "台中市南區大慶街二段6-16巷9號";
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
