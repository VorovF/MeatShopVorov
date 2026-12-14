using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class ClientForm : Form
    {
        private DataTable table = new DataTable();
        private int selectedId = 0;

        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public ClientForm()
        {
            InitializeComponent();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            TelephonetextBox.MaxLength = 18;
            TelephonetextBox.KeyPress += TelephonetextBox_KeyPress;
            TelephonetextBox.TextChanged += TelephonetextBox_MaskChanged;

            LoadTitles();
            LoadClients();
        }

        // ---------------- Справочник Title ----------------

        private void LoadTitles()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT TitleID,
                             CONCAT(TitleName, ' (', TitleDiscount, '%)') AS Display,
                             TitleDiscount
                      FROM `Title` ORDER BY TitleID", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    TitlecomboBox.DataSource = dt;
                    TitlecomboBox.DisplayMember = "Display";
                    TitlecomboBox.ValueMember = "TitleID";
                    TitlecomboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки титулов: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Загрузка клиентов ----------------

        private void LoadClients()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT c.ClientID, c.ClientPhone, c.ClientTitle,
                             t.TitleName, t.TitleDiscount
                      FROM `Client` c
                      LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                      ORDER BY c.ClientID", conn))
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
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message,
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

            HideCol("ClientID");
            HideCol("ClientTitle");
            SetHeader("ClientPhone", "Телефон");
            SetHeader("TitleName", "Титул");
            SetHeader("TitleDiscount", "Скидка, %");

            if (dataGridView1.Columns.Contains("TitleDiscount"))
                dataGridView1.Columns["TitleDiscount"].DefaultCellStyle.Format = "N2";

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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

        private void HideCol(string name)
        {
            if (dataGridView1.Columns.Contains(name))
                dataGridView1.Columns[name].Visible = false;
        }

        private void SetHeader(string name, string header)
        {
            if (dataGridView1.Columns.Contains(name))
                dataGridView1.Columns[name].HeaderText = header;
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
            selectedId = Convert.ToInt32(row.Cells["ClientID"].Value);
            TelephonetextBox.Text = row.Cells["ClientPhone"].Value?.ToString() ?? "";

            var titleVal = row.Cells["ClientTitle"].Value;
            if (titleVal != null && titleVal != DBNull.Value)
                TitlecomboBox.SelectedValue = Convert.ToInt32(titleVal);
            else
                TitlecomboBox.SelectedIndex = -1;
        }

        // ---------------- Валидация ----------------

        private bool ValidateInput(out string phone, out int titleId)
        {
            phone = TelephonetextBox.Text.Trim();
            titleId = 0;

            if (phone.Length != 18)
            {
                MessageBox.Show("Введите полный телефон в формате +7 (999) 999-99-99",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (TitlecomboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите титул клиента", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            titleId = Convert.ToInt32(TitlecomboBox.SelectedValue);
            return true;
        }

        // ---------------- AddButt ----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string phone, out int titleId)) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка на дубликат телефона
                    using (var check = new MySqlCommand(
                        "SELECT COUNT(*) FROM `Client` WHERE ClientPhone = @phone", conn))
                    {
                        check.Parameters.AddWithValue("@phone", phone);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Клиент с таким телефоном уже существует",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new MySqlCommand(
                        "INSERT INTO `Client` (ClientPhone, ClientTitle) VALUES (@phone, @title)", conn))
                    {
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@title", titleId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Клиент с таким телефоном уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadClients();
            ClearInput();
        }

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите клиента в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string phone, out int titleId)) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка на дубликат телефона
                    using (var check = new MySqlCommand(
                        @"SELECT COUNT(*) FROM `Client`
                          WHERE ClientPhone = @phone AND ClientID <> @id", conn))
                    {
                        check.Parameters.AddWithValue("@phone", phone);
                        check.Parameters.AddWithValue("@id", selectedId);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Клиент с таким телефоном уже существует",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // UPDATE
                    using (var cmd = new MySqlCommand(
                        "UPDATE `Client` SET ClientPhone = @phone, ClientTitle = @title WHERE ClientID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@title", titleId);
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Клиент с таким телефоном уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadClients();
            ClearInput();
        }

        // ---------------- DelButt ----------------

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите клиента для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить клиента с телефоном {TelephonetextBox.Text}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `Client` WHERE ClientID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить клиента — у него есть заказы.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadClients();
            ClearInput();
        }

        // ---------------- Прочее ----------------

        private void ClearInput()
        {
            selectedId = 0;
            TelephonetextBox.Clear();
            TitlecomboBox.SelectedIndex = -1;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            TelephonetextBox.Focus();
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
        private void TitlecomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}