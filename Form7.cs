using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 選餐機器
{
    public partial class Form7 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form7()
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
            int total = 55 * num1 + 65 * num2 + 45 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E5%B0%8F%E6%99%82%E5%80%99%E8%9B%8B%E9%A4%85&sca_esv=1cc85152d2d92d69&sxsrf=ADLYWIL7sQHvswgMTlQfM_rqTb3Ks0X-Aw%3A1717222840003&ei=t71aZq3xPN6kvr0P1cy_8AU&ved=0ahUKEwjtqIPL4bmGAxVekq8BHVXmD14Q4dUDCBA&uact=5&oq=%E5%B0%8F%E6%99%82%E5%80%99%E8%9B%8B%E9%A4%85&gs_lp=Egxnd3Mtd2l6LXNlcnAiD-Wwj-aZguWAmeibi-mkhTIKECMYgAQYJxiKBTIFEAAYgAQyDhAuGIAEGMcBGI4FGK8BMgUQABiABDIFEAAYgAQyBRAAGIAEMgUQABiABDIFEAAYgAQyBRAAGIAEMgUQABiABEjFngFQsAVYg5wBcAp4AJABAJgBvAOgAcUWqgEKMTEuOC4xLjEuMbgBA8gBAPgBAZgCGaACgg7CAhEQLhiABBiwAxjHARiOBRivAcICCxAAGIAEGLADGKIEwgILEAAYsAMYogQYiQXCAgIQJsICCBAAGIAEGKIEwgIIEAAYogQYiQXCAh0QLhiABBjHARiOBRivARiXBRjcBBjeBBjgBNgBAcICBhAAGAcYHsICChAAGIAEGEMYigXCAhAQLhiABBhDGMcBGIoFGK8BmAMAiAYBkAYEugYGCAEQARgUkgcGMTcuNy4xoAefQw&sclient=gws-wiz-serp&lqi=Cg_lsI_mmYLlgJnom4vppIVIzYPA97iwgIAIWiMQABABEAIYABgBGAIiEeWwj-aZguWAmSDom4sg6aSFKgIIApIBFGJyZWFrZmFzdF9yZXN0YXVyYW50qgE6EAEyHxABIhsXkFv2Y3VW8vu8salm30NJn-RcvBnND2n7A3gyFRACIhHlsI_mmYLlgJkg6JuLIOmkhQ#rlimm=7424981069605022388";
            f5.url = url;
            address = "台中市南區高工路140號";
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
