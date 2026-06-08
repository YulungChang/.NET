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
    public partial class Form9 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form9()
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
            int total = 50 * num1 + 45 * num2 + 40 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?q=%E6%BC%A2%E5%A0%A1%E5%A4%A7%E5%B8%AB&oq=%E6%BC%A2%E5%A0%A1%E5%A4%A7%E5%B8%AB&gs_lcrp=EgZjaHJvbWUyDggAEEUYJxg5GIAEGIoFMgcIARAuGIAEMgcIAhAAGIAEMgcIAxAAGIAEMg0IBBAuGK8BGMcBGIAEMgcIBRAAGIAEMg0IBhAuGK8BGMcBGIAEMgcIBxAAGIAEMgcICBAAGIAEMgcICRAAGIAE0gEJNTg1OWowajE1qAIIsAIB&sourceid=chrome&ie=UTF-8&lqi=CgzmvKLloKHlpKfluKsiA4gBAUj0neWen6qAgAhaFxAAEAEYABgBIg3mvKLloKEg5aSn5birkgEUYnJlYWtmYXN0X3Jlc3RhdXJhbnSqAUgQASoRIg3mvKLloKEg5aSn5birKEUyHhABIho4JdWFv5iXAaQyXuL7eSvUbhEUFA__p9dLxTIREAIiDea8ouWgoSDlpKfluKs#rlimm=13470892779218870502";
            f5.url = url;
            address = "台中市南區工學六街82號";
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
