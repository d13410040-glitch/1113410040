using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _1113410040_2
{
    public partial class UserControl1: UserControl
    {
        public UserControl1()
        {
            InitializeComponent();

            comboBox1.Items.Add("本國籍");
            comboBox1.Items.Add("外國籍");

            checkedListBox1.Items.Add("打球");
            checkedListBox1.Items.Add("上網");
            checkedListBox1.Items.Add("打遊戲");

            comboBox1.SelectedIndex = 0;

            textBox5.Multiline = true;
            textBox5.ScrollBars = ScrollBars.Vertical;
            textBox6.Multiline = true;
            textBox6.ScrollBars = ScrollBars.Vertical;

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("請輸入姓名");
                return;
            }

            
            string gender = "";

            if (radioButton1.Checked)
                gender = "男";
            else if (radioButton2.Checked)
                gender = "女";
            else if (radioButton3.Checked)
                gender = "其他";
            else
            {
                MessageBox.Show("請選擇性別");
                return;
            }

            
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("請輸入通訊地址");
                return;
            }

            
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("請輸入電話號碼");
                return;
            }

            
            if (textBox4.Text.Trim() == "")
            {
                MessageBox.Show("請輸入電子郵件");
                return;
            }



            string hobby = "";

            foreach (var item in checkedListBox1.CheckedItems)
            {
                hobby += item.ToString() + " ";
            }

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("姓名：" + textBox1.Text);
            sb.AppendLine("性別：" + gender);
            sb.AppendLine("出生年月日：" + dateTimePicker1.Text);
            sb.AppendLine("入職日期：" + dateTimePicker2.Text);
            sb.AppendLine("興趣：" + hobby);
            sb.AppendLine("國籍：" + comboBox1.Text);
            sb.AppendLine("通訊地址：" + textBox2.Text);
            sb.AppendLine("電話號碼：" + textBox3.Text);
            sb.AppendLine("電子郵件：" + textBox4.Text);
            sb.AppendLine("備註：" + textBox5.Text);

            textBox6.Text = sb.ToString();



        }
        
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox7.Text.Trim() == "")
            {
                MessageBox.Show("請輸入興趣");
                return;
            }

            checkedListBox1.Items.Add(textBox7.Text);

            textBox7.Clear();
            textBox7.Focus();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
