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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Hardware_Store
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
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

        private void Customers_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Customer Name";
            dataGridView1.Columns[1].Name = "Gender";
            dataGridView1.Columns[2].Name = "Item";
            dataGridView1.Columns[3].Name = "Quantity";
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = nameBox.Text.Trim();
            string gender = genderBox.SelectedItem?.ToString() ?? "";
            string item = itemBox.Text.Trim();
            string quantity = quantityBox.Text.Trim();


            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(item) ||
                string.IsNullOrWhiteSpace(quantity))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Rows.Add(name, gender,item, quantity);

            string formattedData = $"Name: {name}\n" +
                                   $"Gender: {gender}\n" +
                                   $"Item: {item}\n" +
                                   $"Quantity: {quantity}\n" +
                                   "----------------------------\n";

            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\customers.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, append: true))
                {
                    sw.WriteLine($"{formattedData}");
                }
                nameBox.Clear();
                itemBox.Clear();
                quantityBox.Clear();
                genderBox.SelectedIndex = -1;
                MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving to file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Billing mainForm = new Billing();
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

        private void loadBtn_Click(object sender, EventArgs e)
        {
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\customers.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataGridView1.Rows.Clear();

            string[] lines = File.ReadAllLines(filePath);

            string name = "", item = "", quantity = "", gender = "";

            foreach (string line in lines)
            {
                if (line.StartsWith("Name: ")) name = line.Substring(6).Trim();
                else if (line.StartsWith("Gender: ")) gender = line.Substring(8).Trim();
                else if (line.StartsWith("Item: ")) item = line.Substring(6).Trim();
                else if (line.StartsWith("Quantity: ")) quantity = line.Substring(9).Trim();
                else if (line.StartsWith("----------------"))
                {
                    dataGridView1.Rows.Add(name,gender,item,quantity);

                    name = gender = item = quantity = "";
                }
            }

            MessageBox.Show("Items loaded into table!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                row.Cells[0].Value = nameBox.Text;
                row.Cells[1].Value = genderBox.Text;
                row.Cells[2].Value = itemBox.Text;
                row.Cells[3].Value = quantityBox.Text;
                

                MessageBox.Show("Item updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\customers.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false))
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string formattedData =
                                $"Name: {row.Cells[0].Value}\n" +
                                $"Gender: {row.Cells[1].Value}\n" +
                                $"Item: {row.Cells[2].Value}\n" +
                                $"Quantity: {row.Cells[3].Value}\n" +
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                nameBox.Text = row.Cells[0].Value?.ToString();
                genderBox.Text = row.Cells[1].Value?.ToString();
                itemBox.Text = row.Cells[2].Value?.ToString();
                quantityBox.Text = row.Cells[3].Value?.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\customers.txt";

                    try
                    {
                        using (StreamWriter sw = new StreamWriter(filePath, false))
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string formattedData =
                                        $"Name: {row.Cells[0].Value}\n" +
                                        $"Gender: {row.Cells[1].Value}\n" +
                                        $"Item: {row.Cells[2].Value}\n" +
                                        $"Quantity: {row.Cells[3].Value}\n" +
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

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard mainForm = new Dashboard();
            mainForm.Show();
            this.Close();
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
    }
}
