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
    public partial class Form11 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form11()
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
            int total = 70 * num1 + 75 * num2 + 90 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E5%A4%A7%E6%85%B6%E9%BA%B5%E5%BA%97&oq=&gs_lcrp=EgZjaHJvbWUqCQgAECMYJxjqAjIJCAAQIxgnGOoCMgkIARAjGCcY6gIyCQgCECMYJxjqAjIJCAMQIxgnGOoCMgkIBBAjGCcY6gIyCQgFECMYJxjqAjISCAYQLhgnGK8BGMcBGOoCGI4FMgkIBxAjGCcY6gLSAQg2NDdqMGoxNagCCLACAQ&sourceid=chrome&ie=UTF-8&lqi=CgzlpKfmhbbpurXlupdI1tKyvuaAgIAIWhwQABABEAIYABgBGAIiDuWkp-aFtiDpurUg5bqXkgEZY2hpbmVzZV9ub29kbGVfcmVzdGF1cmFudJoBI0NoWkRTVWhOTUc5blMwVkpRMEZuU1VOcU1qbDZTRkpCRUFFqgFKEAEqEiIO5aSn5oW2IOm6tSDlupcoRTIeEAEiGmJhGSnfRDuV8OaHXU1-VEruVHe4QAuW_3BAMhIQAiIO5aSn5oW2IOm6tSDlupc#rlimm=1790569769619622799";
            f5.url = url;
            address = "台中市南區大慶街二段6之16巷1號";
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
