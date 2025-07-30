using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Hardware_Store
{
    public partial class Categories : Form
    {
        public Categories()
        {
            InitializeComponent();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string id = idBox.Text.Trim();
            string category= categoryBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please enter both ID and Category name.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\categories.txt";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    string existingId = row.Cells[0].Value?.ToString();
                    string existingCategory = row.Cells[1].Value?.ToString();

                    if (existingId.Equals(id, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("This ID already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if ( existingCategory.Equals(category, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("This category name already exists.", "Duplicate Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            string formattedData = $"ID: {id}\n" +
                                   $"Category: {category}\n" +
                                   "----------------------------\n";

            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, append: true))
                {
                    sw.WriteLine(formattedData);
                }

                dataGridView1.Rows.Add(id, category);

                MessageBox.Show("Category added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                idBox.Clear();
                categoryBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error");
            }
        }

        private void Categories_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Category";
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form2 mainForm = new Form2();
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                    string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\categories.txt";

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
                                        $"Category: {row.Cells[1].Value}\n" +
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
            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\categories.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataGridView1.Rows.Clear();

            string[] lines = File.ReadAllLines(filePath);

            string id = "", category = "";

            foreach (string line in lines)
            {
                if (line.StartsWith("ID: ")) id = line.Substring(4).Trim();
                else if (line.StartsWith("Category: ")) category = line.Substring(9).Trim();
                else if (line.StartsWith("----------------"))
                {
                    dataGridView1.Rows.Add(id, category);

                    id =  category = "";
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                idBox.Text = row.Cells[0].Value?.ToString();
                categoryBox.Text = row.Cells[1].Value?.ToString();
               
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
                row.Cells[1].Value = categoryBox.Text;
            

                MessageBox.Show("Item updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            string filePath = "C:\\Users\\Administrator\\Desktop\\C# Project\\categories.txt";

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
                                $"Category: {row.Cells[1].Value}\n" +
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

        private void categoryBox_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(categoryBox.Text) &&
        !System.Text.RegularExpressions.Regex.IsMatch(categoryBox.Text, @"^[a-zA-Z]+$"))
            {
                MessageBox.Show("Please enter letters only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                categoryBox.Clear();
                categoryBox.Focus();
            }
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

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard mainForm = new Dashboard();
            mainForm.Show();
            this.Close();
        }
    }
}
