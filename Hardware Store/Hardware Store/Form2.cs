using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Hardware_Store
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Item";
            dataGridView1.Columns[2].Name = "Category";
            dataGridView1.Columns[3].Name = "Price";
            dataGridView1.Columns[4].Name = "Stock";
            dataGridView1.Columns[5].Name = "Manufacturer";
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadCategoriesIntoCombo();


        }

        private void LoadCategoriesIntoCombo()
        {
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\categories.txt";

            if (!File.Exists(filePath)) return;

            categoryBox.Items.Clear();

            string[] lines = File.ReadAllLines(filePath);
            string category = "";

            foreach (string line in lines)
            {
                if (line.StartsWith("Category: "))
                {
                    category = line.Substring(9).Trim();
                    if (!categoryBox.Items.Contains(category))
                        categoryBox.Items.Add(category);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Categories mainForm = new Categories();
            mainForm.Show();
            this.Close();   
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Customers mainForm = new Customers();
            mainForm.Show();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Billing mainForm = new Billing();
            mainForm.Show();
            this.Close();
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void itemText_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(itemText.Text) &&
!System.Text.RegularExpressions.Regex.IsMatch(itemText.Text, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Please enter letters only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemText.Clear();
                itemText.Focus();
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

        private void stockBox_Leave(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(stockBox.Text) &&
       !System.Text.RegularExpressions.Regex.IsMatch(stockBox.Text, @"^\d+$"))
            {
                MessageBox.Show("Please enter a valid number (digits)", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stockBox.Clear();
                stockBox.Focus();
            }
        }

        private void manufacturerBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(manufacturerBox.Text) &&
        !System.Text.RegularExpressions.Regex.IsMatch(manufacturerBox.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("Please enter letters only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                manufacturerBox.Clear();
                manufacturerBox.Focus();
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string id = idBox.Text.Trim();
            string item = itemText.Text.Trim();
            string category = categoryBox.SelectedItem?.ToString() ?? "";
            string price = priceBox.Text.Trim();
            string stock = stockBox.Text.Trim();
            string manufacturer = manufacturerBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(item) || string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please enter ID, Item, and Category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string formattedData = $"ID: {id}\n" +
                                   $"Item: {item}\n" +
                                   $"Category: {category}\n" +
                                   $"Price: {price}\n" +
                                   $"Stock: {stock}\n" +
                                   $"Manufacturer: {manufacturer}\n" +
                                   "----------------------------\n";
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\items.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, append: true))
                {
                    sw.WriteLine($"{formattedData}");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong " + ex.Message, "Error");
            }


            dataGridView1.Rows.Add(id, item, category, price, stock, manufacturer);

            idBox.Clear();
            itemText.Clear();
            priceBox.Clear();
            stockBox.Clear();
            manufacturerBox.Clear();
            categoryBox.SelectedIndex = -1;

            MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                idBox.Text = row.Cells[0].Value?.ToString();
                itemText.Text = row.Cells[1].Value?.ToString();
                categoryBox.Text = row.Cells[2].Value?.ToString();
                priceBox.Text = row.Cells[3].Value?.ToString();
                stockBox.Text = row.Cells[4].Value?.ToString();
                manufacturerBox.Text = row.Cells[5].Value?.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                row.Cells[0].Value = idBox.Text;
                row.Cells[1].Value = itemText.Text;
                row.Cells[2].Value = categoryBox.Text;
                row.Cells[3].Value = priceBox.Text;
                row.Cells[4].Value = stockBox.Text;
                row.Cells[5].Value = manufacturerBox.Text;

                MessageBox.Show("Item updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\items.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false))
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string formattedData =
                                $"ID: {row.Cells[0].Value}\n" +
                                $"Item: {row.Cells[1].Value}\n" +
                                $"Category: {row.Cells[2].Value}\n" +
                                $"Price: {row.Cells[3].Value}\n" +
                                $"Stock: {row.Cells[4].Value}\n" +
                                $"Manufacturer: {row.Cells[5].Value}\n" +
                                "----------------------------\n";

                            sw.Write(formattedData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                    string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\items.txt";

                    try
                    {
                        using (StreamWriter sw = new StreamWriter(filePath, false))
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string formattedData =
                                        $"ID: {row.Cells[0].Value}\n" +
                                        $"Item: {row.Cells[1].Value}\n" +
                                        $"Category: {row.Cells[2].Value}\n" +
                                        $"Price: {row.Cells[3].Value}\n" +
                                        $"Stock: {row.Cells[4].Value}\n" +
                                        $"Manufacturer: {row.Cells[5].Value}\n" +
                                        "----------------------------\n";

                                    sw.Write(formattedData);
                                }
                            }
                        }

                        MessageBox.Show("Item deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating file after deletion: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an Item to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void loadBtn_Click(object sender, EventArgs e)
        {
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\items.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataGridView1.Rows.Clear();

            string[] lines = File.ReadAllLines(filePath);

            string id = "", item = "", category = "", price = "", stock = "", manufacturer = "";

            foreach (string line in lines)
            {
                if (line.StartsWith("ID: ")) id = line.Substring(4).Trim();
                else if (line.StartsWith("Item: ")) item = line.Substring(6).Trim();
                else if (line.StartsWith("Category: ")) category = line.Substring(9).Trim();
                else if (line.StartsWith("Price: ")) price = line.Substring(7).Trim();
                else if (line.StartsWith("Stock: ")) stock = line.Substring(7).Trim();
                else if (line.StartsWith("Manufacturer: ")) manufacturer = line.Substring(13).Trim();
                else if (line.StartsWith("----------------"))
                {
                    dataGridView1.Rows.Add(id, item, category, price, stock, manufacturer);

                    id = item = category = price = stock = manufacturer = "";
                }
            }

            MessageBox.Show("Items loaded into table!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void categoryBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void idBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void idBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(idBox.Text) &&
      !System.Text.RegularExpressions.Regex.IsMatch(idBox.Text, @"^\d+$"))
            {
                MessageBox.Show("Please enter a valid number (digits)", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                idBox.Clear();
                idBox.Focus();
            }
        }

        private void itemText_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard mainForm = new Dashboard();
            mainForm.Show();
            this.Close();
        }
    }
}
