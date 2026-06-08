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
    public partial class Form13 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form13()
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
            int total = 100 * num1 + 100 * num2 + 100 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E7%82%92%E9%A3%AF%E8%B6%85%E4%BA%BA&sca_esv=87931902054ff09b&sxsrf=ADLYWIJDgkpz6pUL3qz730NLlARwpnpQjw%3A1717225462600&ei=9sdaZvOvJJ3i1e8PiOHTiA0&ved=0ahUKEwjzgsqt67mGAxUdcfUHHYjwFNEQ4dUDCBA&uact=5&oq=%E7%82%92%E9%A3%AF%E8%B6%85%E4%BA%BA&gs_lp=Egxnd3Mtd2l6LXNlcnAiDOeCkumjr-i2heS6ujIKECMYgAQYJxiKBTIOEC4YgAQYxwEYjgUYrwEyDhAuGIAEGMcBGI4FGK8BMgUQABiABDIOEC4YgAQYxwEYjgUYrwEyDhAuGIAEGMcBGI4FGK8BMg4QLhiABBjHARiOBRivATIOEC4YgAQYxwEYjgUYrwEyDhAuGIAEGMcBGI4FGK8BMg4QLhiABBjHARiOBRivAUizKFDYCVjtJXABeACQAQCYAZkBoAGxCaoBAzguNLgBA8gBAPgBAZgCDaAC7wmoAgrCAgcQIxgnGOoCwgIQEC4YxwEYJxjqAhiOBRivAcICBxAuGCcY6gLCAgUQLhiABMICHRAuGIAEGMcBGI4FGK8BGJcFGNwEGN4EGOAE2AEBwgIGEAAYHhgPwgIGEAAYBRgewgIIEAAYBRgeGA_CAggQABiABBixA8ICCxAAGIAEGLEDGIMBwgIIEC4YgAQYsQPCAggQABiABBiiBMICCBAAGKIEGIkFmAMKugYGCAEQARgUkgcDOC41oAfjcw&sclient=gws-wiz-serp&lqi=CgzngpLpo6_otoXkurpIz5DNw-yqgIAIWhcQABABGAAYASIN54KS6aOvIOi2heS6upIBFHRhaXdhbmVzZV9yZXN0YXVyYW50mgEjQ2haRFNVaE5NRzluUzBWSlEwRm5TVU5TTWxCTU1sWlJFQUWqATUQATIeEAEiGjiRuHsU-3LNceN7rUp_GVkfbvfK7gb1mugkMhEQAiIN54KS6aOvIOi2heS6ug#rlimm=13311095457663508798";
            f5.url = url;
            address = "台中市南區工學路51號";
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
