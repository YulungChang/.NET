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
    public partial class Form22 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form22()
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
            int total = 55 * num1 + 50 * num2 + 50 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E4%B8%AD%E5%B1%B1%E9%86%AB%E5%AD%B8%E5%A4%A7%E5%AD%B8%E9%99%84%E8%BF%91%E6%9E%9C%E6%B1%81%E5%BA%97&sca_esv=d0fa906fcf5ed962&biw=1396&bih=632&sxsrf=ADLYWIL7FKJIU6EWXks-LV-W8Tm8xveUZw%3A1717228028925&ei=_NFaZr_7N-K-vr0P3oG6wAY&ved=0ahUKEwi_6aX19LmGAxVin68BHd6ADmgQ4dUDCBA&uact=5&oq=%E4%B8%AD%E5%B1%B1%E9%86%AB%E5%AD%B8%E5%A4%A7%E5%AD%B8%E9%99%84%E8%BF%91%E6%9E%9C%E6%B1%81%E5%BA%97&gs_lp=Egxnd3Mtd2l6LXNlcnAiIeS4reWxsemGq-WtuOWkp-WtuOmZhOi_keaenOaxgeW6l0gAUABYAHAAeACQAQCYAQCgAQCqAQC4AQPIAQCYAgCgAgCYAwCSBwCgBwA&sclient=gws-wiz-serp&lqi=CiHkuK3lsbHphqvlrbjlpKflrbjpmYTov5HmnpzmsYHlupdIv_n0hYirgIAIWjAQBBAFGAQYBSIm5Lit5bGxIOmGq-WtuCDlpKflrbgg6ZmE6L-RIOaenOaxgSDlupeSAQpqdWljZV9zaG9wmgEkQ2hkRFNVaE5NRzluUzBWSlEwRm5TVU5YY2psdVV6WlJSUkFCqgFrCgovbS8wMXoxa2R3EAEqDiIK5p6c5rGBIOW6lyhFMh8QASIbGHQ2Zm0z16erdhm0X0PDVcXefCn_L6DpN_PEMioQAiIm5Lit5bGxIOmGq-WtuCDlpKflrbgg6ZmE6L-RIOaenOaxgSDlupc#rlimm=5480387431396127133";
            f5.url = url;
            address = "台中市南區大慶街二段12-9號";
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
