using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Machine_Form_App_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            label3.Text = DateTime.Now.ToString("HH:mm:ss");
            label4.Text = DateTime.Now.ToString("dd:mm:yyyy");

            if (time.Hour < 12 && time.Hour >= 6)
            {
                label6.Text = "Good Morning";
            }
            else if (time.Hour >= 12 && time.Hour < 18)
            {
                label6.Text = "Good Afternoon";

            }
            else
            {
                label6.Text = "Good Evening";
            }
        }




        private void button1_Click(object sender, EventArgs e)
        {
            long Id = 12345678900L;  
            int correctPassword = 0000;
            int enteredpassword = Convert.ToInt32(maskedTextBox1.Text);
            long enteredId = Convert.ToInt64(maskedTextBox2.Text);

            if (Id == enteredId && correctPassword == enteredpassword)
            {
                
                login_page form2 = new login_page();
                form2.Show();
                this.Hide();
            }
            else
            {
                maskedTextBox2.Clear();
                maskedTextBox1.Clear();
                maskedTextBox2.Focus();

                    
                
                if(enteredId != Id && enteredpassword != correctPassword)
                {
                    label5.Text = "Your ID and password are incorrect, please try again.";
                }
                else if(enteredpassword != correctPassword )
                {
                    label5.Text = "Your password is incorrect, please try again.";
                }
                else if(enteredId != Id)
                {
                    label5.Text = "Your ID is incorrect, please try again.";
                }
            }

            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
