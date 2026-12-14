using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class ProductCategoryForm : Form
    {
        private DataTable table = new DataTable();
        private int selectedId = 0;

        // Пагинация
        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public ProductCategoryForm()
        {
            InitializeComponent();
        }

        private void ProductCategoryForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        // ---------------- Загрузка ----------------

        private void LoadCategories()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "SELECT CategoryID, CategoryName FROM `Category` ORDER BY CategoryID", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    table = new DataTable();
                    da.Fill(table);
                }

                totalPages = Math.Max(1, (int)Math.Ceiling(table.Rows.Count / (double)pageSize));
                if (currentPage > totalPages) currentPage = totalPages;
                if (currentPage < 1) currentPage = 1;

                ApplyPagination();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Пагинация ----------------

        private void ApplyPagination()
        {
            if (table == null) return;

            var pageTable = table.Clone();

            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, table.Rows.Count);

            for (int i = start; i < end; i++)
                pageTable.ImportRow(table.Rows[i]);

            dataGridView1.DataSource = pageTable;

            if (dataGridView1.Columns.Contains("CategoryID"))
            {
                dataGridView1.Columns["CategoryID"].HeaderText = "ID";
                dataGridView1.Columns["CategoryID"].Width = 60;
            }
            if (dataGridView1.Columns.Contains("CategoryName"))
            {
                dataGridView1.Columns["CategoryName"].HeaderText = "Название категории";
                dataGridView1.Columns["CategoryName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            PageLabel.Text = $"Страница {currentPage} из {totalPages}";
            PrevPageButt.Enabled = currentPage > 1;
            NextPageButt.Enabled = currentPage < totalPages;

            selectedId = 0;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void PrevPageButt_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                ApplyPagination();
            }
        }

        private void NextPageButt_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                ApplyPagination();
            }
        }

        // ---------------- Выбор строки ----------------

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                selectedId = 0;
                return;
            }

            var row = dataGridView1.CurrentRow;
            selectedId = Convert.ToInt32(row.Cells["CategoryID"].Value);
            textBox1.Text = row.Cells["CategoryName"].Value?.ToString() ?? "";
        }

        // ---------------- AddButt----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название категории", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата
                    using (var check = new MySqlCommand(
                        "SELECT COUNT(*) FROM `Category` WHERE CategoryName = @name", conn))
                    {
                        check.Parameters.AddWithValue("@name", name);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такая категория уже существует", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // INSERT
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO `Category` (CategoryName) VALUES (@name)", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            currentPage = 1;
            LoadCategories();
            ClearInput();
        }

        // ---------------- SaveButt----------------

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите категорию в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = textBox1.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название категории", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата (кроме текущей записи)
                    using (var check = new MySqlCommand(
                        @"SELECT COUNT(*) FROM `Category`
                          WHERE CategoryName = @name AND CategoryID <> @id", conn))
                    {
                        check.Parameters.AddWithValue("@name", name);
                        check.Parameters.AddWithValue("@id", selectedId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такая категория уже существует", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // UPDATE
                    using (var cmd = new MySqlCommand(
                        "UPDATE `Category` SET CategoryName = @name WHERE CategoryID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadCategories();
            ClearInput();
        }

        // ---------------- DelButt ----------------

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите категорию для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = textBox1.Text.Trim();
            var result = MessageBox.Show(
                $"Удалить категорию \"{name}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `Category` WHERE CategoryID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить категорию — к ней привязаны товары.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadCategories();
            ClearInput();
        }

        // ---------------- Прочее ----------------

        private void ClearInput()
        {
            selectedId = 0;
            textBox1.Clear();
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            textBox1.Focus();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушки
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}