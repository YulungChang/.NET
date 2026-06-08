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
    public partial class Form21 : Form
    {
        public int total;
        public string url;
        public string address;
        public string food;
        public string shop;
        Form5 f5;
        public Form21()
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
            int total = 55 * num1 + 69 * num2 + 35 * num3;
            f5.Visible = true;
            f5.Total = total;
            url = "https://www.google.com/search?sca_esv=d0fa906fcf5ed962&sxsrf=ADLYWIJygM5vWfEGPRJn5EGWozHeYdtPBw:1717227727143&q=%E5%A4%A7%E8%8C%97&source=lnms&uds=ADvngMg56oHTv53WHmtoXL0DcsuK2yY1Iacf5reYFD6y542m5HYG0uLT6DCG1EXZEPDgnc83NG1yvrDTLd89_OxKAgJ8IvcH5lbSkE7TkjpILokAj1cUj3PvdJpz1T8J9yVbEKoxSWuKMN-M470eyNJ9CSOx7R7TvcfQbK3qawCLODcUCe5kr9O9URGw66qsAbzpHBSHgX_dgcNF8KXicCgbGdMtTG-0h4kt5guGCVYs_NRewLF14NrPkwYv-XcAUHPVmulvbxgm&sa=X&ved=2ahUKEwjvzbLl87mGAxXwsFYBHVuPCIEQ0pQJegQIERAB&biw=1396&bih=632&dpr=1.38&lqi=CgblpKfojJdIrbyi34u5gIAIWhEQABABGAAYASIH5aSnIOiMl5IBGGljZV9jcmVhbV9hbmRfZHJpbmtfc2hvcKoBPRABKgsiB-WkpyDojJcoRTIfEAEiG3ea5zHy6vNncWS5jRA-xsuhuRHzNREugabUEDILEAIiB-WkpyDojJc#rlimm=18277451637287870344";
            f5.url = url;
            address = "台中市南區美村南路140號";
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
