using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hardware_Store
{
    public partial class Billing : Form
    {
        public Billing()
        {
            InitializeComponent();
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView2.ColumnCount = 5;
            dataGridView2.Columns[0].Name = "Item";
            dataGridView2.Columns[1].Name = "Customer";
            dataGridView2.Columns[2].Name = "Quantity";
            dataGridView2.Columns[3].Name = "Price";
            dataGridView2.Columns[4].Name = "Payment Type";


        
            string filePath2 = "C:\\Users\\Administrator\\Desktop\\C# Project\\bills.txt";

            if (!File.Exists(filePath2))
            {
                return; 
            }

            dataGridView2.Rows.Clear();

            string[] lines = File.ReadAllLines(filePath2);

            string customer = "", item = "", quantity = "", price = "", payment = "";

            foreach (string line in lines)
            {
                if (line.StartsWith("Customer: ")) customer = line.Substring(9).Trim();
                else if (line.StartsWith("Item: ")) item = line.Substring(6).Trim();
                else if (line.StartsWith("Quantity: ")) quantity = line.Substring(9).Trim();
                else if (line.StartsWith("Price: ")) price = line.Substring(7).Trim();
                else if (line.StartsWith("Payment: ")) payment = line.Substring(9).Trim();
                else if (line.StartsWith("----"))
                {
                    dataGridView2.Rows.Add(customer, item, quantity, price, payment);
                    customer = item = quantity = price = payment = "";
                }
            }
        }




        

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string item = itemBox.Text.Trim();
            string customer = nameBox.Text.Trim();
            string quantity = quantityBox.Text.Trim();
            string price = priceBox.Text.Trim();
            string payment = "";

            if (cashBtn.Checked)
                payment = "Cash";
            else if (cardBtn.Checked)
                payment = "Card";
            else
            {
                MessageBox.Show("Please select a payment method.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(item) || string.IsNullOrWhiteSpace(customer) ||
                string.IsNullOrWhiteSpace(quantity) || string.IsNullOrWhiteSpace(price))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView2.Rows.Add(item, customer, quantity, price, payment);

            string filePath2 = "C:\\Users\\Administrator\\Desktop\\C# Project\\bills.txt";

            string formatted = $"Item: {item}\n" +
                               $"Customer: {customer}\n" +
                               $"Quantity: {quantity}\n" +
                               $"Price: {price}\n" +
                               $"Payment: {payment}\n" +
                               "----------------------------";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath2, append: true))
                {
                    sw.WriteLine(formatted);
                }

                MessageBox.Show("Bill saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                itemBox.Clear();
                nameBox.Clear();
                quantityBox.Clear();
                priceBox.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving bill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            itemBox.Clear();
            nameBox.Clear();
            quantityBox.Clear();
            priceBox.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Customers mainForm = new Customers();
            mainForm.Show();
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Categories mainForm = new Categories();
            mainForm.Show();
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form2 mainForm = new Form2();
            mainForm.Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard mainForm = new Dashboard();
            mainForm.Show();
            this.Close();
        }

        private void itemBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void itemBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(itemBox.Text) &&
!System.Text.RegularExpressions.Regex.IsMatch(itemBox.Text, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Please enter letters only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemBox.Clear();
                itemBox.Focus();
            }
        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void nameBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(nameBox.Text) &&
!System.Text.RegularExpressions.Regex.IsMatch(nameBox.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("Please enter letters only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameBox.Clear();
                nameBox.Focus();
            }
        }

        private void quantityBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(quantityBox.Text) &&
    !System.Text.RegularExpressions.Regex.IsMatch(quantityBox.Text, @"^\d+(\.\d+)?$"))
            {
                MessageBox.Show("Please enter a valid number (digits).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quantityBox.Clear();
                quantityBox.Focus();
            }
        }

        private void priceBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(priceBox.Text) &&
    !System.Text.RegularExpressions.Regex.IsMatch(priceBox.Text, @"^\d+(\.\d+)?$"))
            {
                MessageBox.Show("Please enter a valid number (digits).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                priceBox.Clear();
                priceBox.Focus();
            }
        }
    }
    }

