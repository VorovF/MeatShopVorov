using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class AddUserForm : Form
    {
        private int editUserId = 0;

        public AddUserForm()
        {
            InitializeComponent();
        }

        // Конструктор для редактирования
        public AddUserForm(int userId) : this()
        {
            editUserId = userId;
        }

        private void AddUserForm_Load(object sender, EventArgs e)
        {
            // Маска телефона
            TelephonetextBox.MaxLength = 18;
            TelephonetextBox.KeyPress += TelephonetextBox_KeyPress;
            TelephonetextBox.TextChanged += TelephonetextBox_MaskChanged;

            // Скрытие пароля
            PasswordtextBox.UseSystemPasswordChar = true;

            LoadRoles();

            if (editUserId > 0)
            {
                this.Text = "Редактирование пользователя";
                AddButt.Text = "Сохранить";
                LoadUser(editUserId);
            }
            else
            {
                this.Text = "Добавление пользователя";
                AddButt.Text = "Добавить";
            }
        }

        // ---------------- Загрузка ролей ----------------

        private void LoadRoles()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "SELECT RoleID, RoleName FROM `Role` ORDER BY RoleName", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    RolecomboBox.DataSource = dt;
                    RolecomboBox.DisplayMember = "RoleName";
                    RolecomboBox.ValueMember = "RoleID";
                    RolecomboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ролей: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Загрузка пользователя для редактирования ----------------

        private void LoadUser(int userId)
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT UserSurname, UserName, UserPatronymic,
                             UserLogin, UserPassword, UserPhone, UserRole
                      FROM `User` WHERE UserID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            MessageBox.Show("Пользователь не найден", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                            return;
                        }

                        SurnametextBox.Text = rdr["UserSurname"].ToString();
                        NametextBox.Text = rdr["UserName"].ToString();
                        PatronymictextBox.Text = rdr["UserPatronymic"].ToString();
                        LogintextBox.Text = rdr["UserLogin"].ToString();
                        PasswordtextBox.Text = rdr["UserPassword"].ToString();
                        TelephonetextBox.Text = rdr["UserPhone"].ToString();

                        if (rdr["UserRole"] != DBNull.Value)
                            RolecomboBox.SelectedValue = Convert.ToInt32(rdr["UserRole"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователя: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // ---------------- Сохранение ----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            string surname = SurnametextBox.Text.Trim();
            string name = NametextBox.Text.Trim();
            string patronymic = PatronymictextBox.Text.Trim();
            string login = LogintextBox.Text.Trim();
            string password = PasswordtextBox.Text;
            string phone = TelephonetextBox.Text.Trim();

            // Валидация
            if (surname.Length == 0 || name.Length == 0 || patronymic.Length == 0)
            {
                MessageBox.Show("Заполните фамилию, имя и отчество", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (login.Length == 0)
            {
                MessageBox.Show("Введите логин", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password.Length == 0)
            {
                MessageBox.Show("Введите пароль", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (phone.Length != 18)
            {
                MessageBox.Show("Введите полный телефон в формате +7 (999) 999-99-99",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (RolecomboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roleId = Convert.ToInt32(RolecomboBox.SelectedValue);

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Проверка уникальности логина и телефона
                    using (var check = new MySqlCommand(
                        @"SELECT
                            (SELECT COUNT(*) FROM `User` WHERE UserLogin = @login AND UserID <> @id) AS LoginCnt,
                            (SELECT COUNT(*) FROM `User` WHERE UserPhone = @phone AND UserID <> @id) AS PhoneCnt", conn))
                    {
                        check.Parameters.AddWithValue("@login", login);
                        check.Parameters.AddWithValue("@phone", phone);
                        check.Parameters.AddWithValue("@id", editUserId);

                        using (var rdr = check.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                if (Convert.ToInt32(rdr["LoginCnt"]) > 0)
                                {
                                    MessageBox.Show("Пользователь с таким логином уже существует",
                                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                                if (Convert.ToInt32(rdr["PhoneCnt"]) > 0)
                                {
                                    MessageBox.Show("Пользователь с таким телефоном уже существует",
                                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                    }

                    if (editUserId == 0)
                    {
                        using (var cmd = new MySqlCommand(
                            @"INSERT INTO `User`
                              (UserSurname, UserName, UserPatronymic, UserLogin,
                               UserPassword, UserPhone, UserRole)
                              VALUES (@sur, @name, @patr, @login, @pwd, @phone, @role)", conn))
                        {
                            cmd.Parameters.AddWithValue("@sur", surname);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@patr", patronymic);
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.Parameters.AddWithValue("@pwd", password);
                            cmd.Parameters.AddWithValue("@phone", phone);
                            cmd.Parameters.AddWithValue("@role", roleId);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Пользователь добавлен", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        using (var cmd = new MySqlCommand(
                            @"UPDATE `User` SET
                                UserSurname = @sur, UserName = @name, UserPatronymic = @patr,
                                UserLogin = @login, UserPassword = @pwd, UserPhone = @phone,
                                UserRole = @role
                              WHERE UserID = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@sur", surname);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@patr", patronymic);
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.Parameters.AddWithValue("@pwd", password);
                            cmd.Parameters.AddWithValue("@phone", phone);
                            cmd.Parameters.AddWithValue("@role", roleId);
                            cmd.Parameters.AddWithValue("@id", editUserId);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Данные пользователя обновлены", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        return;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Пользователь с таким логином или телефоном уже существует",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearInput();
        }

        private void ClearInput()
        {
            SurnametextBox.Clear();
            NametextBox.Clear();
            PatronymictextBox.Clear();
            LogintextBox.Clear();
            PasswordtextBox.Clear();
            TelephonetextBox.Clear();
            RolecomboBox.SelectedIndex = -1;
            SurnametextBox.Focus();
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
        private void PasswordtextBox_TextChanged(object sender, EventArgs e) { }
        private void LogintextBox_TextChanged(object sender, EventArgs e) { }
        private void RolecomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void NametextBox_TextChanged(object sender, EventArgs e) { }
        private void SurnametextBox_TextChanged(object sender, EventArgs e) { }
        private void PatronymictextBox_TextChanged(object sender, EventArgs e) { }
        private void TelephonetextBox_TextChanged(object sender, EventArgs e) { }
    }
}