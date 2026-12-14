using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class StatusForm : Form
    {
        private DataTable table = new DataTable();
        private int selectedId = 0;

        // Пагинация
        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public StatusForm()
        {
            InitializeComponent();
        }

        private void StatusForm_Load(object sender, EventArgs e)
        {
            LoadStatuses();
        }

        // ---------------- Загрузка ----------------

        private void LoadStatuses()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT s.StatusID, s.StatusName,
                             (SELECT COUNT(*) FROM `Order` o WHERE o.OrderStatus = s.StatusID) AS OrderCount
                      FROM `Status` s
                      ORDER BY s.StatusID", conn))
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
                MessageBox.Show("Ошибка загрузки статусов: " + ex.Message,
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

            // --- Цвета текста ---
            dataGridView1.Enabled = true;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.WhiteSmoke;

            // Колонки
            if (dataGridView1.Columns.Contains("StatusID"))
            {
                dataGridView1.Columns["StatusID"].HeaderText = "ID";
                dataGridView1.Columns["StatusID"].Width = 60;
            }
            if (dataGridView1.Columns.Contains("StatusName"))
            {
                dataGridView1.Columns["StatusName"].HeaderText = "Название статуса";
                dataGridView1.Columns["StatusName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dataGridView1.Columns.Contains("OrderCount"))
            {
                dataGridView1.Columns["OrderCount"].HeaderText = "Заказов";
                dataGridView1.Columns["OrderCount"].Width = 100;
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
            selectedId = Convert.ToInt32(row.Cells["StatusID"].Value);
            StatustextBox.Text = row.Cells["StatusName"].Value?.ToString() ?? "";
        }

        // ---------------- AddButt: INSERT ----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            string name = StatustextBox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название статуса", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата
                    using (var check = new MySqlCommand(
                        "SELECT COUNT(*) FROM `Status` WHERE StatusName = @name", conn))
                    {
                        check.Parameters.AddWithValue("@name", name);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такой статус уже существует", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // INSERT
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO `Status` (StatusName) VALUES (@name)", conn))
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

            currentPage = 1; // перейти в начало списка
            LoadStatuses();
            ClearInput();
        }

        // ---------------- SaveButt: UPDATE ----------------

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите статус в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = StatustextBox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название статуса", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата
                    using (var check = new MySqlCommand(
                        @"SELECT COUNT(*) FROM `Status`
                          WHERE StatusName = @name AND StatusID <> @id", conn))
                    {
                        check.Parameters.AddWithValue("@name", name);
                        check.Parameters.AddWithValue("@id", selectedId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такой статус уже существует", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand(
                        "UPDATE `Status` SET StatusName = @name WHERE StatusID = @id", conn))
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

            LoadStatuses();
            ClearInput();
        }

        // ---------------- DelButt ----------------

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите статус для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить статус \"{StatustextBox.Text}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `Status` WHERE StatusID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить статус — он используется в заказах.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadStatuses();
            ClearInput();
        }

        // ---------------- Прочее ----------------

        private void ClearInput()
        {
            selectedId = 0;
            StatustextBox.Clear();
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            StatustextBox.Focus();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушки
        private void StatustextBox_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}