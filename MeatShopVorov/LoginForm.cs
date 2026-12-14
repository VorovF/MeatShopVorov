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

        // Таймер блокировки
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

            // Фильтрация ввода: только латиница, цифры, спецсимволы
            LogBox.KeyPress += Input_KeyPress;
            PassBox.KeyPress += Input_KeyPress;
            LogBox.TextChanged += Input_TextChanged;
            PassBox.TextChanged += Input_TextChanged;
        }

        // ---------------- Фильтрация ввода ----------------

        private void Input_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < 33 || e.KeyChar > 126)
                e.Handled = true;
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {

        }

        private string FilterInput(string input)
        {
            var sb = new StringBuilder();
            foreach (char c in input)
                if (c >= 33 && c <= 126)
                    sb.Append(c);
            return sb.ToString();
        }

        // ---------------- Капча ----------------

        private void NewCaptcha()
        {
            captcha = "";
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            for (int i = 0; i < 4; i++)
                captcha += chars[rnd.Next(chars.Length)];

            Bitmap bmp = new Bitmap(CapchaPictureBox.Width, CapchaPictureBox.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.DrawString(captcha, new Font("Arial", 20, FontStyle.Bold),
                    Brushes.Black, 5, 5);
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
            LogBox.Enabled = enabled;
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
                LogBox.Focus();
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
            // 1. Если капча уже показывается — проверяем ТОЛЬКО её
            if (captchaVisible && CapchaBox.Text.Trim().ToUpper() != captcha)
            {
                MessageBox.Show("Неверная капча", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapchaBox.Clear();
                NewCaptcha();
                LockInputs(10);   // блокировка только за неверную капчу
                return;
            }

            string login = LogBox.Text.Trim();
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

            // 3. Проверка через БД
            int userId = 0;
            int roleId = 0;
            string roleName = null;
            string fio = "";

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
                    cmd.Parameters.AddWithValue("@pwd", password);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            userId = rdr.GetInt32(0);
                            fio = rdr.GetString(1);
                            roleId = rdr.GetInt32(2);
                            roleName = rdr.GetString(3);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Неверный логин/пароль — показать капчу, БЕЗ блокировки
            if (roleName == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (!captchaVisible)
                    ShowCaptcha();
                else
                {
                    CapchaBox.Clear();
                    NewCaptcha();
                }

                return;
            }

            // 5. Успех
            BaseConfig.Reset();
            BaseConfig.UserID = userId;
            BaseConfig.UserRole = roleId;
            BaseConfig.UserRoleName = roleName;
            BaseConfig.UserFIO = fio;
            BaseConfig.UserLogin = login;

            SetFlagsByRole(roleName);
            OpenMain();
        }

        private void SetFlagsByRole(string roleName)
        {
            l = k = p = false;

            switch (roleName)
            {
                case "Администратор": l = true; k = false; p = false; break;
                case "Менеджер": l = false; k = true; p = false; break;
                case "ТовароВед": l = false; k = false; p = true; break;
                case "Тест": l = false; k = false; p = false; break;
                default: l = false; k = false; p = false; break;
            }
        }

        private void OpenMain()
        {
            MainForm newForm = new MainForm();
            newForm.ShowDialog();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CapchaPictureBox_Click(object sender, EventArgs e)
        {
            if (captchaVisible) NewCaptcha();
        }

        private void CapchaLabel_Click(object sender, EventArgs e) { }
        private void CapchaBox_TextChanged(object sender, EventArgs e) { }
    }
}