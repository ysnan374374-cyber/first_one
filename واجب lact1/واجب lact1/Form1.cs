using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace واجب_lact1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int quantity;
            int price = 0;
            int total;
            if (!int.TryParse(textBox2.Text,out quantity) || quantity <= 0)
            {
                MessageBox.Show("ادخل كميه صحيحه ");
                return;


            }
            if (rdioburger.Checked)
            {
                price = 1500;
            }
            else if (rdiopizza.Checked)
            {
                price = 2500;
            
            }
            else if (rdiochicken.Checked)
            {
                price = 3000;

            }
            else if (rdioprost.Checked)
            {
                price = 4500;

            }
            else
            {
                MessageBox.Show("يرجى اختيار نوع الوجبه");
                return;

            }

            total = price * quantity;
            if (checkfries.Checked)
            {
                total += 500;
            }
            if (checkdrink.Checked) {
                total += 500;

            }
            textBox1.Text = "total price is : " + total;
            MessageBox.Show("total price is: " + total);
            

            
        }
        



        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar > 48 && e.KeyChar <= 57) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
