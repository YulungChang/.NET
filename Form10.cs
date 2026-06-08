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
    public partial class Form10 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form10()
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
            int total = 70 * num1 + 85 * num2 + 90 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E6%B5%B7%E5%A4%A9%E7%B2%A5%E5%93%81%E9%8D%8B%E7%87%92%E6%84%8F%E9%BA%B5&sca_esv=87931902054ff09b&sxsrf=ADLYWIKSmqnPGXP79gLLQ48sT8-3fZXI1A%3A1717225167657&ei=z8ZaZrjeJ6eevr0Pyo6kwAo&ved=0ahUKEwj4gfig6rmGAxUnj68BHUoHCagQ4dUDCBA&uact=5&oq=%E6%B5%B7%E5%A4%A9%E7%B2%A5%E5%93%81%E9%8D%8B%E7%87%92%E6%84%8F%E9%BA%B5&gs_lp=Egxnd3Mtd2l6LXNlcnAiGOa1t-WkqeeypeWTgemNi-eHkuaEj-m6tTIIEAAYogQYiQUyCBAAGIAEGKIEMggQABiABBiiBDIIEAAYgAQYogQyCBAAGIAEGKIESJOUAVC0C1iFkQFwAXgBkAEAmAHjAqABphiqAQgxNi45LjEuMbgBA8gBAPgBAZgCGqACyBaoAhPCAgcQIxgnGOoCwgIQEC4YxwEYJxjqAhiOBRivAcICBxAuGCcY6gLCAhQQABiABBjjBBi0AhjpBBjqAtgBAcICBRAAGIAEwgIFEC4YgATCAgsQABiABBixAxiDAcICDhAuGIAEGLEDGNEDGMcBwgIIEAAYgAQYsQPCAgsQLhiABBixAxiDAcICHRAuGIAEGLEDGNEDGMcBGJcFGNwEGN4EGOAE2AECwgIOEC4YgAQYsQMYxwEYrwHCAgsQLhiABBjHARivAcICFBAuGIAEGLEDGIMBGMcBGI4FGK8BwgIIEC4YgAQYsQPCAh0QLhiABBixAxjHARivARiXBRjcBBjeBBjgBNgBAsICDhAuGIAEGMcBGI4FGK8BwgIEEAAYHsICAhAmwgIHEAAYgAQYDcICEBAuGIAEGMcBGA0YjgUYrwHCAh0QLhiABBjHARiOBRivARiXBRjcBBjeBBjgBNgBAsICHxAuGIAEGMcBGA0YjgUYrwEYlwUY3AQY3gQY4ATYAQKYAwy6BgYIARABGAG6BgYIAhABGBSSBwkxMy4xMS4xLjGgB8pt&sclient=gws-wiz-serp";
            f5.url = url;
            address = "台中市南區高工路180號";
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
