using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Machine_Form_App_
{
    public partial class withdraw_money : Form
    {
        private string rndNum;
        public withdraw_money(string Num)
        {
            InitializeComponent();
            rndNum = Num;
        }


        private void Form3_Load(object sender, EventArgs e)
        {
            label5.Text = rndNum;

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int reamining_money = Convert.ToInt32(label5.Text) - Convert.ToInt32(textBox1.Text);
            label6.Text = reamining_money.ToString();

            if(Convert.ToInt32(textBox1.Text) < Convert.ToInt32(label5.Text))
            {                
                label7.Text = "Please take your money.";
            }
            else if (Convert.ToInt32(textBox1.Text) > Convert.ToInt32(label5.Text))
            {
                label7.Text = "You don't have enough money.";
            }
            else
            {
                label7.Text = "Your balance is now zero.";
                textBox1.Clear();
                textBox1.Focus();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }
    }
}
