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
using static System.Windows.Forms.LinkLabel;

namespace Hardware_Store
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Item", "Item");
            dataGridView1.Columns.Add("Category", "Category");
            dataGridView1.Columns.Add("Price", "Price");
            dataGridView1.Columns.Add("Stock", "Stock");
            dataGridView1.Columns.Add("Manufacturer", "Manufacturer");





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

        private void label1_Click(object sender, EventArgs e)
        {
            Billing mainForm = new Billing();
            mainForm.Show();
            this.Close();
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

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\items.txt";
            string searchName = textBox1.Text.Trim().ToLower();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            dataGridView1.Rows.Clear();

            for (int i = 0; i < lines.Length - 6; i++)
            {
                if (lines[i + 1].StartsWith("Item:", StringComparison.OrdinalIgnoreCase))
                {
                    string itemName = lines[i + 1].Substring(5).Trim().ToLower();

                    if (itemName == searchName)
                    {
                        string id = lines[i].Substring(3).Trim();
                        string item = lines[i + 1].Substring(5).Trim();
                        string category = lines[i + 2].Substring(9).Trim();
                        string price = lines[i + 3].Substring(6).Trim();
                        string stock = lines[i + 4].Substring(6).Trim();
                        string manufacturer = lines[i + 5].Substring(13).Trim();

                        dataGridView1.Rows.Add(id, item, category, price, stock, manufacturer);
                        return;
                    }
                }
            }

            MessageBox.Show("Item not found.");
        }

    }

}