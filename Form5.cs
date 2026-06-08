using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 選餐機器
{
    public partial class Form5 : Form
    {
        public int Total { get; set; }
        public string url { get; set; }
        public string address { get; set; }
        public string food { get; set; }
        public string shop { get; set; }
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + food + "，共" + Total.ToString() + "元";
            label2.ForeColor = Color.Blue;
            textBox2.Text = shop + "，" +  "店家地址:" + address;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            string str = url;
            try
            {
                Process.Start(new ProcessStartInfo(str) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法打開超連結：" + ex.Message);
            }
        }
    }
}
