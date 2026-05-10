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
    public partial class deposit_money : Form
    {
        private string rndNum;
        public deposit_money(string Num)
        {
            InitializeComponent();
            rndNum = Num;
        }

        private void deposit_money_Load(object sender, EventArgs e)
        {
            label3.Text = rndNum;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label6.Text = Convert.ToString(Convert.ToInt32(label3.Text) + Convert.ToInt32(textBox1.Text)); 
            label7.Text = "Your money has been deposited.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }
    }
        
        
}
