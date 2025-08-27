using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace SparePart
{
    public partial class MainForm : Form
    {
        private readonly string jsonFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SparePartData.json"
        );

        public MainForm()
        {
            InitializeComponent();

            dataGridView1.Columns.Add("Brand", "Марка");
            dataGridView1.Columns.Add("Model", "Модель");
            dataGridView1.Columns.Add("Year", "Рік");
            dataGridView1.Columns.Add("Part", "Деталь");
            dataGridView1.Columns.Add("Manufacturer", "Виробник");
            dataGridView1.Columns.Add("Price", "Ціна");

            dataGridView1.CellClick += DataGridView1_CellClick;

            dataGridView1.RowsRemoved += (s, e) => SaveDataToJson();
            dataGridView1.CellValueChanged += (s, e) => SaveDataToJson();

            this.FormClosing += MainForm_FormClosing;

            LoadDataFromJson();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox9.Text))
            {
                MessageBox.Show("Заповніть форму!");
                return;
            }

            string priceWithDollar = textBox9.Text.Trim() + " $";

            dataGridView1.Rows.Add(
                textBox4.Text,
                textBox5.Text,
                textBox6.Text,
                textBox7.Text,
                textBox8.Text,
                priceWithDollar
            );

            ClearTextBoxes();
            SaveDataToJson();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                SaveDataToJson();
            }
            else
            {
                MessageBox.Show("Рядок не обрано!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                DataGridViewRow row = dataGridView1.CurrentRow;

                string price = textBox9.Text.Trim();
                if (!string.IsNullOrEmpty(price) && !price.EndsWith("$"))
                    price += " $";

                row.Cells["Brand"].Value = textBox4.Text;
                row.Cells["Model"].Value = textBox5.Text;
                row.Cells["Year"].Value = textBox6.Text;
                row.Cells["Part"].Value = textBox7.Text;
                row.Cells["Manufacturer"].Value = textBox8.Text;
                row.Cells["Price"].Value = price;

                SaveDataToJson();
            }
            else
            {
                MessageBox.Show("Рядок не обрано!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string searchBrand = textBox1.Text.Trim().ToLower();
            string searchModel = textBox2.Text.Trim().ToLower();
            string searchYear = textBox3.Text.Trim().ToLower();

            bool found = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string brand = row.Cells["Brand"].Value?.ToString().Trim().ToLower() ?? "";
                string model = row.Cells["Model"].Value?.ToString().Trim().ToLower() ?? "";
                string year = row.Cells["Year"].Value?.ToString().Trim().ToLower() ?? "";

                bool match =
                    (string.IsNullOrEmpty(searchBrand) || brand.Equals(searchBrand)) &&
                    (string.IsNullOrEmpty(searchModel) || model.Equals(searchModel)) &&
                    (string.IsNullOrEmpty(searchYear) || year.Equals(searchYear));

                row.Selected = match;
                if (match) found = true;
            }

            if (!found)
            {
                MessageBox.Show("Записів не знайдено!");
            }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox4.Text = row.Cells["Brand"].Value?.ToString();
                textBox5.Text = row.Cells["Model"].Value?.ToString();
                textBox6.Text = row.Cells["Year"].Value?.ToString();
                textBox7.Text = row.Cells["Part"].Value?.ToString();
                textBox8.Text = row.Cells["Manufacturer"].Value?.ToString();

                string price = row.Cells["Price"].Value?.ToString() ?? "";
                textBox9.Text = price.Replace("$", "").Trim();
            }
        }

        private void ClearTextBoxes()
        {
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
        }

        private void SaveDataToJson()
        {
            var spareParts = new List<SparePartItem>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    spareParts.Add(new SparePartItem
                    {
                        Brand = row.Cells["Brand"].Value?.ToString(),
                        Model = row.Cells["Model"].Value?.ToString(),
                        Year = row.Cells["Year"].Value?.ToString(),
                        Part = row.Cells["Part"].Value?.ToString(),
                        Manufacturer = row.Cells["Manufacturer"].Value?.ToString(),
                        Price = row.Cells["Price"].Value?.ToString()
                    });
                }
            }

            string json = JsonSerializer.Serialize(spareParts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonFile, json);
        }

        private void LoadDataFromJson()
        {
            if (!File.Exists(jsonFile))
            {
                File.WriteAllText(jsonFile, "[]");
                return;
            }

            string json = File.ReadAllText(jsonFile);
            var spareParts = JsonSerializer.Deserialize<List<SparePartItem>>(json);

            dataGridView1.Rows.Clear();
            foreach (var part in spareParts)
            {
                dataGridView1.Rows.Add(part.Brand, part.Model, part.Year, part.Part, part.Manufacturer, part.Price);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveDataToJson();
        }
    }
}


