using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hardware_Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
     
            private void label4_Click(object sender, EventArgs e)
            {

            }

            private void panel1_Paint(object sender, PaintEventArgs e)
            {

            }

            private void closeBtn_Click(object sender, EventArgs e)
            {
                this.Close();
            }

        private void button1_Click(object sender, EventArgs e)
        {

            string allowedEmail = "admin.admin@gmail.com";
            string password = "11223344t";

            
                if (textBox1.Text.Trim().ToLower() == allowedEmail.ToLower() && textBox2.Text.Trim() == password)
                {
                    Form2 mainForm = new Form2();
                    mainForm.Show();
                    this.Close();
                }

                else
                {
                    MessageBox.Show("Access denied. Please enter a valid email and password.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }

