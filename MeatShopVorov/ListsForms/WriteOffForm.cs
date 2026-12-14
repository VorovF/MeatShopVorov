using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class WriteOffForm : Form
    {
        public WriteOffForm()
        {
            InitializeComponent();
        }

        private void WriteOffForm_Load(object sender, EventArgs e)
        {
            // Заполняем причины списания (выпадающий список)
            ReasonComboBox.Items.Clear();
            ReasonComboBox.Items.Add("Истек срок годности");
            ReasonComboBox.Items.Add("Бой / Порча упаковки");
            ReasonComboBox.Items.Add("Брак поставщика");
            ReasonComboBox.Items.Add("Естественная убыль (усушка)");
            ReasonComboBox.SelectedIndex = 0;

            // Загружаем товары в ComboBox
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT ProductID,
                             CONCAT(ProductName, ' (остаток: ', ProductQuantityInStock, ' шт)') AS Display,
                             ProductCost
                      FROM `Product`
                      WHERE ProductQuantityInStock > 0
                      ORDER BY ProductName", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    ProductComboBox.DataSource = dt;
                    ProductComboBox.DisplayMember = "Display";
                    ProductComboBox.ValueMember = "ProductID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        // Кнопка "Списать"
        private void WriteOffButton_Click(object sender, EventArgs e)
        {
            if (ProductComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар!", "Внимание");
                return;
            }
            if (!int.TryParse(QuantityTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество!", "Внимание");
                return;
            }
            if (ReasonComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите причину списания!", "Внимание");
                return;
            }

            // Получаем данные выбранного товара
            DataRowView row = (DataRowView)ProductComboBox.SelectedItem;
            int productId = Convert.ToInt32(row["ProductID"]);
            decimal price = Convert.ToDecimal(row["ProductCost"]);
            string productName = row["Display"].ToString();
            string reason = ReasonComboBox.SelectedItem.ToString();
            int userId = BaseConfig.UserID == 0 ? 1 : BaseConfig.UserID; // Если тестовый юзер (ID=0), пишем 1 (Админа)

            // Считаем сумму к списанию
            decimal totalSum = price * qty;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    // 1. Проверяем остаток
                    int stockQty = 0;
                    using (var checkCmd = new MySqlCommand("SELECT ProductQuantityInStock FROM `Product` WHERE ProductID = @id", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@id", productId);
                        stockQty = Convert.ToInt32(checkCmd.ExecuteScalar());
                    }

                    if (stockQty < qty)
                    {
                        MessageBox.Show($"На складе только {stockQty} шт. Нельзя списать {qty}!", "Внимание");
                        return;
                    }

                    // 2. Записываем в БД акт списания
                    using (var cmd = new MySqlCommand(
                        @"INSERT INTO `WriteOff`
                          (WriteOffProduct, WriteOffQuantity, WriteOffReason, WriteOffSum, WriteOffUser)
                          VALUES (@prod, @qty, @reason, @sum, @user)", conn))
                    {
                        cmd.Parameters.AddWithValue("@prod", productId);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@reason", reason);
                        cmd.Parameters.AddWithValue("@sum", totalSum);
                        cmd.Parameters.AddWithValue("@user", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Уменьшаем остаток на складе
                    using (var cmd = new MySqlCommand(
                        "UPDATE `Product` SET ProductQuantityInStock = ProductQuantityInStock - @qty WHERE ProductID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@id", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Генерируем акт
                GenerateAct(productName, qty, price, totalSum, reason);

                // Обновляем список товаров (чтобы остаток обновился)
                LoadProducts();
                QuantityTextBox.Clear();
                MessageBox.Show("Товар успешно списан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка списания: " + ex.Message);
            }
        }

        // Генерация текста акта для отображения в RichTextBox
        private void GenerateAct(string productName, int qty, decimal price, decimal totalSum, string reason)
        {
            ActRichTextBox.Clear();
            ActRichTextBox.AppendText("АКТ О СПИСАНИИ ТОВАРОВ\n");
            ActRichTextBox.AppendText("-----------------------------------------\n");
            ActRichTextBox.AppendText($"Дата списания: {DateTime.Now:dd.MM.yyyy HH:mm}\n");
            ActRichTextBox.AppendText($"Оформил: {BaseConfig.UserFIO}\n");
            ActRichTextBox.AppendText("-----------------------------------------\n\n");
            ActRichTextBox.AppendText($"Товар: {productName}\n");
            ActRichTextBox.AppendText($"Количество: {qty} шт.\n");
            ActRichTextBox.AppendText($"Цена за ед.: {price:N2} руб.\n");
            ActRichTextBox.AppendText($"Причина: {reason}\n");
            ActRichTextBox.AppendText("-----------------------------------------\n");
            ActRichTextBox.AppendText($"ИТОГО СПИСАНО НА СУММУ: {totalSum:N2} руб.\n\n");
            ActRichTextBox.AppendText("Подпись материально ответственного лица: _______________\n");
        }

        // Кнопка "Печать акта"
        private void PrintButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ActRichTextBox.Text))
            {
                MessageBox.Show("Сначала оформите списание, чтобы сформировать акт.");
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                ev.Graphics.DrawString(ActRichTextBox.Text, new Font("Times New Roman", 12),
                    Brushes.Black, new PointF(100, 100));
            };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}