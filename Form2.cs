using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Machine_Form_App_
{
    public partial class login_page : Form
    {
        public login_page()
        {
            InitializeComponent();
        }

        private void login_page_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            var randomNumber = rnd.Next(10000, 999999);
            var randomNumber2 = rnd.Next(0, 12000);

            label4.Text = randomNumber.ToString();
            label6.Text = randomNumber2.ToString();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                withdraw_money form3 = new withdraw_money(label4.Text);
                form3.Show();
                this.Hide();
            }
            else if (radioButton2.Checked)
            {
                deposit_money form4 = new deposit_money(label4.Text);
                form4.Show();
                this.Hide();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
            System.Diagnostics.Process.GetCurrentProcess().Kill();
            
        }


        
        
    }

     
}
