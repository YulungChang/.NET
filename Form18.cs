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
    public partial class Form18 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form18()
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
            int total = 60 * num1 + 60 * num2 + 70 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E4%BA%94%E5%8D%81%E5%B5%90%E7%BE%8E%E6%9D%91%E5%8D%97&sca_esv=d0fa906fcf5ed962&sxsrf=ADLYWIIAiBOMPkL2gmdkQiB7iJOlVeU_7w%3A1717226067856&ei=U8paZtHoM5Xh2roP9f6cwA4&gs_ssp=eJzj4tVP1zc0TEoqyjYyy8s2YLRSNagwNjGzNE5OszBPTDJMTjUwtzKoSDE1NzNMNklJMUsyNU4yMPcSerJrytPexqdbJzzf1_ds7sSnvdMBTK8b-Q&oq=%E4%BA%94%E5%8D%81%E5%B5%90&gs_lp=Egxnd3Mtd2l6LXNlcnAiCeS6lOWNgeW1kCoCCAAyEBAuGLADGMcBGCcYjgUYrwEyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyChAAGLADGNYEGEcyDhAAGIAEGLADGLEDGIMBMhQQLhiABBiwAxjRAxjHARjIA9gBATIOEC4YgAQYsAMYyAPYAQEyDhAuGIAEGLADGMgD2AEBMg4QLhiABBiwAxjIA9gBATIOEC4YgAQYsAMYyAPYAQFI2QVQAFgAcAF4AJABAJgBUKABUKoBATG4AQHIAQCYAgGgAgeYAwCIBgGQBhG6BgYIARABGAiSBwExoAeoFw&sclient=gws-wiz-serp";
            f5.url = url;
            address = "台中市南區美村南路235號";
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
