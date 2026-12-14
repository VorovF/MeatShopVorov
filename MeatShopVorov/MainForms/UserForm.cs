using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class UserForm : Form
    {
        private DataTable table = new DataTable();
        private int selectedId = 0;

        // Пагинация
        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public UserForm()
        {
            InitializeComponent();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        // ---------------- Загрузка ----------------

        private void LoadUsers()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT u.UserID,
                             u.UserSurname,
                             u.UserName,
                             u.UserPatronymic,
                             CONCAT(u.UserSurname, ' ', u.UserName, ' ', u.UserPatronymic) AS FIO,
                             u.UserLogin,
                             u.UserPhone,
                             u.UserRole,
                             r.RoleName
                      FROM `User` u
                      LEFT JOIN `Role` r ON u.UserRole = r.RoleID
                      ORDER BY u.UserID", conn))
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
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message,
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

            HideCol("UserID");
            HideCol("UserSurname");
            HideCol("UserName");
            HideCol("UserPatronymic");
            HideCol("UserRole");

            SetHeader("FIO", "ФИО");
            SetHeader("UserLogin", "Логин");
            SetHeader("UserPhone", "Телефон");
            SetHeader("RoleName", "Роль");

            if (dataGridView1.Columns.Contains("FIO"))
                dataGridView1.Columns["FIO"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dataGridView1.Columns.Contains("RoleName"))
                dataGridView1.Columns["RoleName"].Width = 150;
            if (dataGridView1.Columns.Contains("UserPhone"))
                dataGridView1.Columns["UserPhone"].Width = 150;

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
            selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
        }

        // ---------------- Кнопки ----------------

        private void AddButton_Click(object sender, EventArgs e)
        {
            var f = new AddUserForm();
            f.ShowDialog();
            LoadUsers();
        }

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите пользователя в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var f = new AddUserForm(selectedId);
            f.ShowDialog();
            LoadUsers();
            selectedId = 0;
        }

        private void DeletButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedId == BaseConfig.UserID)
            {
                MessageBox.Show("Нельзя удалить самого себя", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = dataGridView1.CurrentRow.Cells["FIO"].Value?.ToString() ?? "";

            var result = MessageBox.Show(
                $"Удалить пользователя \"{fio}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `User` WHERE UserID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить пользователя — он оформлял заказы.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadUsers();
            selectedId = 0;
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушка
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}