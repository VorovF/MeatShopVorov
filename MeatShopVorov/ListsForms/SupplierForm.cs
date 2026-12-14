using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class SupplierForm : Form
    {
        private DataTable table = new DataTable();
        private int selectedId = 0;

        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public SupplierForm()
        {
            InitializeComponent();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            TelephonetextBox.MaxLength = 18;
            TelephonetextBox.KeyPress += TelephonetextBox_KeyPress;
            TelephonetextBox.TextChanged += TelephonetextBox_MaskChanged;

            LoadSuppliers();
        }

        // ---------------- Загрузка ----------------

        private void LoadSuppliers()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "SELECT SupplierID, SupplierName, SupplierPhone FROM `Supplier` ORDER BY SupplierID", conn))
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
                MessageBox.Show("Ошибка загрузки поставщиков: " + ex.Message,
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

            if (dataGridView1.Columns.Contains("SupplierID"))
            {
                dataGridView1.Columns["SupplierID"].HeaderText = "ID";
                dataGridView1.Columns["SupplierID"].Width = 60;
            }
            if (dataGridView1.Columns.Contains("SupplierName"))
            {
                dataGridView1.Columns["SupplierName"].HeaderText = "Поставщик";
                dataGridView1.Columns["SupplierName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dataGridView1.Columns.Contains("SupplierPhone"))
            {
                dataGridView1.Columns["SupplierPhone"].HeaderText = "Телефон";
                dataGridView1.Columns["SupplierPhone"].Width = 150;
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
            selectedId = Convert.ToInt32(row.Cells["SupplierID"].Value);
            NametextBox.Text = row.Cells["SupplierName"].Value?.ToString() ?? "";
            TelephonetextBox.Text = row.Cells["SupplierPhone"].Value?.ToString() ?? "";
        }

        // ---------------- Валидация ----------------

        private bool ValidateInput(out string name, out string phone)
        {
            name = NametextBox.Text.Trim();
            phone = TelephonetextBox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название поставщика", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (phone.Length != 18)
            {
                MessageBox.Show("Введите полный номер телефона в формате +7 (999) 999-99-99",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ---------------- AddButt----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string name, out string phone)) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата телефона
                    using (var check = new MySqlCommand(
                        "SELECT COUNT(*) FROM `Supplier` WHERE SupplierPhone = @phone", conn))
                    {
                        check.Parameters.AddWithValue("@phone", phone);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Поставщик с таким телефоном уже существует",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // INSERT
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO `Supplier` (SupplierName, SupplierPhone) VALUES (@name, @phone)", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Поставщик с таким телефоном уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            currentPage = 1;
            LoadSuppliers();
            ClearInput();
        }

        // ---------------- SaveButt----------------

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите поставщика в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string name, out string phone)) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка дубликата
                    using (var check = new MySqlCommand(
                        @"SELECT COUNT(*) FROM `Supplier`
                          WHERE SupplierPhone = @phone AND SupplierID <> @id", conn))
                    {
                        check.Parameters.AddWithValue("@phone", phone);
                        check.Parameters.AddWithValue("@id", selectedId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Поставщик с таким телефоном уже существует",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand(
                        "UPDATE `Supplier` SET SupplierName = @name, SupplierPhone = @phone WHERE SupplierID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Поставщик с таким телефоном уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSuppliers();
            ClearInput();
        }

        // ---------------- DelButt ----------------

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите поставщика для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить поставщика \"{NametextBox.Text}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `Supplier` WHERE SupplierID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить поставщика — есть товары от него.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSuppliers();
            ClearInput();
        }

        // ---------------- Прочее ----------------

        private void ClearInput()
        {
            selectedId = 0;
            NametextBox.Clear();
            TelephonetextBox.Clear();
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            NametextBox.Focus();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---------------- Маска телефона ----------------

        private void TelephonetextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void TelephonetextBox_MaskChanged(object sender, EventArgs e)
        {
            string digits = OnlyDigits(TelephonetextBox.Text);
            if (digits.Length > 11) digits = digits.Substring(0, 11);
            if (digits.Length > 0 && digits[0] != '7')
                digits = "7" + digits.Substring(1);

            string formatted = FormatPhone(digits);
            if (formatted != TelephonetextBox.Text)
            {
                TelephonetextBox.Text = formatted;
                TelephonetextBox.SelectionStart = formatted.Length;
            }
        }

        private string OnlyDigits(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s)
                if (char.IsDigit(c)) sb.Append(c);
            return sb.ToString();
        }

        private string FormatPhone(string digits)
        {
            if (digits.Length == 0) return "";
            if (digits[0] == '7')
            {
                var rest = digits.Substring(1);
                var sb = new StringBuilder("+7");
                if (rest.Length > 0) sb.Append(" (").Append(rest.Substring(0, Math.Min(3, rest.Length)));
                if (rest.Length >= 3) sb.Append(")");
                if (rest.Length > 3) sb.Append(" ").Append(rest.Substring(3, Math.Min(3, rest.Length - 3)));
                if (rest.Length >= 6) sb.Append("-").Append(rest.Substring(6, Math.Min(2, rest.Length - 6)));
                if (rest.Length >= 8) sb.Append("-").Append(rest.Substring(8, Math.Min(2, rest.Length - 8)));
                return sb.ToString();
            }
            return "+7 (" + digits;
        }

        // Заглушки
        private void TelephonetextBox_TextChanged(object sender, EventArgs e) { }
        private void NametextBox_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}