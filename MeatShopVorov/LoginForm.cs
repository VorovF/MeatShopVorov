using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class LoginForm : Form
    {
        internal static bool l;
        internal static bool k;
        internal static bool p;

        private string captcha = "";
        private Random rnd = new Random();
        private bool captchaVisible = false;

        // Таймер блокировки после неверной капчи
        private Timer lockTimer;
        private int lockSecondsLeft = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            CapchaLabel.Visible = false;
            CapchaBox.Visible = false;
            CapchaPictureBox.Visible = false;

            // Таймер блокировки
            lockTimer = new Timer();
            lockTimer.Interval = 1000;
            lockTimer.Tick += LockTimer_Tick;

            // Фильтрация ввода (только английские буквы и символы)
            LoginComboBox.KeyPress += Input_KeyPress;
            PassBox.KeyPress += Input_KeyPress;
            PassBox.TextChanged += Input_TextChanged;

            // Загружаем список логинов в ComboBox
            LoadLogins();
        }

        // ---------------- Загрузка логинов в выпадающий список ----------------

        private void LoadLogins()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand("SELECT UserLogin FROM `User` ORDER BY UserLogin", conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    LoginComboBox.Items.Clear();
                    while (rdr.Read())
                    {
                        LoginComboBox.Items.Add(rdr.GetString(0));
                    }
                }

                // Добавляем тестового пользователя
                if (!LoginComboBox.Items.Contains("Test"))
                    LoginComboBox.Items.Add("Test");

                LoginComboBox.Text = "";
            }
            catch
            {
                // Если БД недоступна, просто не загружаем список
            }
        }

        // ---------------- Фильтрация ввода ----------------

        private void Input_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            // Разрешаем только ASCII 33-126 (без пробела)
            if (e.KeyChar < 33 || e.KeyChar > 126)
                e.Handled = true;
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            var tb = sender as TextBox;
            if (tb == null) return;

            string original = tb.Text;
            string filtered = FilterInput(original);

            if (original != filtered)
            {
                int pos = tb.SelectionStart;
                tb.Text = filtered;
                tb.SelectionStart = Math.Min(pos, filtered.Length);
            }
        }

        private string FilterInput(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if (c >= 33 && c <= 126)
                    sb.Append(c);
            return sb.ToString();
        }

        // ---------------- Капча с шумом ----------------

        private void NewCaptcha()
        {
            captcha = "";
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            for (int i = 0; i < 4; i++)
                captcha += chars[rnd.Next(chars.Length)];

            int width = CapchaPictureBox.Width > 0 ? CapchaPictureBox.Width : 150;
            int height = CapchaPictureBox.Height > 0 ? CapchaPictureBox.Height : 50;

            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                // 1. Шумовые линии
                for (int i = 0; i < 8; i++)
                {
                    Color lineColor = Color.FromArgb(
                        rnd.Next(100, 200),
                        rnd.Next(100, 200),
                        rnd.Next(100, 200));
                    using (Pen pen = new Pen(lineColor, rnd.Next(1, 3)))
                    {
                        g.DrawLine(pen,
                            rnd.Next(width), rnd.Next(height),
                            rnd.Next(width), rnd.Next(height));
                    }
                }

                // 2. Шумовые точки
                for (int i = 0; i < 80; i++)
                {
                    bmp.SetPixel(rnd.Next(width), rnd.Next(height),
                        Color.FromArgb(rnd.Next(0, 255), rnd.Next(0, 255), rnd.Next(0, 255)));
                }

                // 3. Символы с наклоном
                using (Font font = new Font("Arial", 20, FontStyle.Bold | FontStyle.Italic))
                {
                    for (int i = 0; i < captcha.Length; i++)
                    {
                        float angle = rnd.Next(-25, 25);
                        g.TranslateTransform(
                            10 + i * (width - 20) / captcha.Length + 10,
                            25 + rnd.Next(-5, 5));
                        g.RotateTransform(angle);

                        Color charColor = Color.FromArgb(
                            rnd.Next(0, 100),
                            rnd.Next(0, 100),
                            rnd.Next(0, 100));

                        using (Brush brush = new SolidBrush(charColor))
                        {
                            g.DrawString(captcha[i].ToString(), font, brush, 0, 0);
                        }

                        g.ResetTransform();
                    }
                }
            }
            CapchaPictureBox.Image = bmp;
        }

        private void ShowCaptcha()
        {
            captchaVisible = true;
            NewCaptcha();
            CapchaLabel.Visible = true;
            CapchaBox.Visible = true;
            CapchaPictureBox.Visible = true;
            CapchaBox.Clear();
        }

        // ---------------- Блокировка на 10 секунд ----------------

        private void LockInputs(int seconds)
        {
            lockSecondsLeft = seconds;
            SetControlsEnabled(false);
            UpdateLogButtonText();
            lockTimer.Start();
        }

        private void SetControlsEnabled(bool enabled)
        {
            LoginComboBox.Enabled = enabled;
            PassBox.Enabled = enabled;
            CapchaBox.Enabled = enabled;
            CapchaPictureBox.Enabled = enabled;
            LogButton.Enabled = enabled;
        }

        private void LockTimer_Tick(object sender, EventArgs e)
        {
            lockSecondsLeft--;
            if (lockSecondsLeft <= 0)
            {
                lockTimer.Stop();
                SetControlsEnabled(true);
                LogButton.Text = "Войти";
                LoginComboBox.Focus();
            }
            else
            {
                UpdateLogButtonText();
            }
        }

        private void UpdateLogButtonText()
        {
            LogButton.Text = $"Подождите {lockSecondsLeft} сек...";
        }

        // ---------------- Вход ----------------

        private void LogButton_Click(object sender, EventArgs e)
        {
            // 1. Проверка капчи
            if (captchaVisible && CapchaBox.Text.Trim().ToUpper() != captcha)
            {
                MessageBox.Show("Неверная капча", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapchaBox.Clear();
                NewCaptcha();
                LockInputs(10); // Блокировка только за неверную капчу
                return;
            }

            string login = LoginComboBox.Text.Trim();
            string password = PassBox.Text;

            // 2. Тестовый пользователь
            if (login == "Test" && password == "Test")
            {
                BaseConfig.Reset();
                BaseConfig.UserID = 0;
                BaseConfig.UserLogin = "Test";
                BaseConfig.UserFIO = "Тестовый Пользователь";
                BaseConfig.UserRole = 0;
                BaseConfig.UserRoleName = "Тест";
                SetFlagsByRole("Тест");
                OpenMain();
                return;
            }

            // ХЕШИРУЕМ ПАРОЛЬ ПЕРЕД ПОИСКОМ
            string hashedPassword = PasswordHelper.HashPassword(password);

            // 3. Проверка через БД
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT u.UserID,
                             CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS FIO,
                             u.UserRole, r.RoleName
                      FROM `User` u
                      JOIN `Role` r ON u.UserRole = r.RoleID
                      WHERE u.UserLogin = @login AND u.UserPassword = @pwd", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pwd", hashedPassword);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            // Успех
                            BaseConfig.Reset();
                            BaseConfig.UserID = rdr.GetInt32(0);
                            BaseConfig.UserFIO = rdr.GetString(1);
                            BaseConfig.UserRole = rdr.GetInt32(2);
                            BaseConfig.UserRoleName = rdr.GetString(3);
                            BaseConfig.UserLogin = login;

                            SetFlagsByRole(BaseConfig.UserRoleName);
                            OpenMain();
                            return;
                        }
                    }
                }

                // Если не нашли
                MessageBox.Show("Неверный логин или пароль", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (!captchaVisible)
                    ShowCaptcha();
                else
                {
                    CapchaBox.Clear();
                    NewCaptcha();
                }
            }
            catch (MySqlException ex)
            {
                // 4. Ошибка подключения к БД
                MessageBox.Show("Не удалось подключиться к БД.\nПроверьте настройки подключения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Открываем форму перенастройки
                using (var reconForm = new ReconnForm())
                {
                    if (reconForm.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show("Настройки сохранены. Попробуйте войти снова.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadLogins(); // Перезагружаем список логинов после смены БД
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetFlagsByRole(string roleName)
        {
            l = k = p = false;
            switch (roleName)
            {
                case "Администратор": l = false; k = false; p = false; break;
                case "Менеджер": l = false; k = true; p = false; break;
                case "Товаровед": l = false; k = false; p = true; break;
                case "Тест": l = false; k = false; p = false; break;
                default: l = false; k = false; p = false; break;
            }
        }

        private void OpenMain()
        {
            MainForm newForm = new MainForm();
            this.Hide();
            newForm.ShowDialog();

            // Когда MainForm закрывается (например, по таймеру бездействия),
            // снова показываем LoginForm и очищаем поля
            LoginComboBox.Text = "";
            PassBox.Clear();
            CapchaBox.Clear();
            captchaVisible = false;
            CapchaLabel.Visible = false;
            CapchaBox.Visible = false;
            CapchaPictureBox.Visible = false;
            this.Show();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CapchaPictureBox_Click(object sender, EventArgs e)
        {
            if (captchaVisible) NewCaptcha();
        }

        // Заглушки
        private void CapchaLabel_Click(object sender, EventArgs e) { }
        private void CapchaBox_TextChanged(object sender, EventArgs e) { }
        private void LoginComboBox_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}