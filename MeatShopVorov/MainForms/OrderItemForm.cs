using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class OrderItemForm : Form
    {
        private int orderId = 0;
        private DataTable items = new DataTable();
        private int selectedItemId = 0;

        // Пагинация
        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public OrderItemForm()
        {
            InitializeComponent();
        }

        public OrderItemForm(int orderId) : this()
        {
            this.orderId = orderId;
        }

        private void OrderItemForm_Load(object sender, EventArgs e)
        {
            if (orderId == 0)
            {
                MessageBox.Show("Заказ не выбран. Откройте форму из списка заказов.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            LoadProducts();
            LoadItems();
            ClearProductCard();
        }

        // ---------------- Загрузка товаров в ComboBox ----------------

        private void LoadProducts()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT p.ProductID,
                             CONCAT(p.ProductName, ' (', p.ProductQuantityInStock, ' шт)') AS Display,
                             p.ProductCost
                      FROM `Product` p ORDER BY p.ProductName", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    ProductcomboBox.DataSource = dt;
                    ProductcomboBox.DisplayMember = "Display";
                    ProductcomboBox.ValueMember = "ProductID";
                    ProductcomboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Загрузка позиций заказа ----------------

        private void LoadItems()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT oi.OrderItemID, oi.OrderProduct, oi.OrderItemQuantity,
                             oi.OrderItemPrice,
                             (oi.OrderItemQuantity * oi.OrderItemPrice) AS Total,
                             p.ProductName
                      FROM `OrderItem` oi
                      JOIN `Product` p ON oi.OrderProduct = p.ProductID
                      WHERE oi.ItemOrderOrderID = @id
                      ORDER BY oi.OrderItemID", conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    using (var da = new MySqlDataAdapter(cmd))
                    {
                        items = new DataTable();
                        da.Fill(items);
                    }
                }

                totalPages = Math.Max(1, (int)Math.Ceiling(items.Rows.Count / (double)pageSize));
                if (currentPage > totalPages) currentPage = totalPages;
                if (currentPage < 1) currentPage = 1;

                ApplyPagination();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Пагинация ----------------

        private void ApplyPagination()
        {
            if (items == null) return;

            var pageTable = items.Clone();

            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, items.Rows.Count);

            for (int i = start; i < end; i++)
            {
                pageTable.ImportRow(items.Rows[i]);
            }

            dataGridView1.DataSource = pageTable;

            HideCol("OrderItemID");
            HideCol("OrderProduct");

            SetHeader("ProductName", "Товар");
            SetHeader("OrderItemQuantity", "Кол-во");
            SetHeader("OrderItemPrice", "Цена");
            SetHeader("Total", "Сумма");

            if (dataGridView1.Columns.Contains("OrderItemPrice"))
                dataGridView1.Columns["OrderItemPrice"].DefaultCellStyle.Format = "N2";
            if (dataGridView1.Columns.Contains("Total"))
                dataGridView1.Columns["Total"].DefaultCellStyle.Format = "N2";
            if (dataGridView1.Columns.Contains("ProductName"))
                dataGridView1.Columns["ProductName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            PageLabel.Text = $"Страница {currentPage} из {totalPages}";
            PrevPageButt.Enabled = currentPage > 1;
            NextPageButt.Enabled = currentPage < totalPages;

            selectedItemId = 0;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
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

        // ---------------- Выбор товара и заполнение карточки ----------------

        private void ProductcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ProductcomboBox.SelectedItem == null || !(ProductcomboBox.SelectedItem is DataRowView))
            {
                ClearProductCard();
                return;
            }

            try
            {
                DataRowView row = (DataRowView)ProductcomboBox.SelectedItem;
                int productId = Convert.ToInt32(row["ProductID"]);

                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT p.ProductName, p.ProductCost, p.ProductPhoto,
                             m.ManufacturerName, t.TitleDiscount
                      FROM `Product` p
                      LEFT JOIN `Manufacturer` m ON p.ProductManufacturer = m.ManufacturerID
                      LEFT JOIN `Title` t ON (SELECT ClientTitle FROM `Client` c
                                              JOIN `Order` o ON o.OrderClient = c.ClientID
                                              WHERE o.OrderID = @orderId) = t.TitleID
                      WHERE p.ProductID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.Parameters.AddWithValue("@orderId", orderId);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            NameLabel.Text = rdr["ProductName"].ToString();
                            DescLabel.Text = "Мясная продукция";
                            ManufacturerLabel.Text = "Производитель: " + rdr["ManufacturerName"].ToString();

                            decimal price = Convert.ToDecimal(rdr["ProductCost"]);
                            PriceLabel.Text = $"Цена: {price:N2} руб.";
                            PricetextBox.Text = price.ToString("0.00");

                            decimal disc = rdr["TitleDiscount"] != DBNull.Value ? Convert.ToDecimal(rdr["TitleDiscount"]) : 0;
                            if (disc > 0)
                            {
                                DiscountLabel.Text = $"{disc}%\nскидка";
                                DiscountLabel.ForeColor = Color.Red;
                            }
                            else
                            {
                                DiscountLabel.Text = "Без\nскидки";
                                DiscountLabel.ForeColor = Color.Gray;
                            }

                            string photo = rdr["ProductPhoto"].ToString();
                            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                            string fullPath = Path.Combine(imagesFolder, photo);

                            if (!string.IsNullOrEmpty(photo) && File.Exists(fullPath))
                                picImage.Image = Image.FromFile(fullPath);
                            else
                                picImage.Image = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки карточки товара: " + ex.Message);
            }
        }

        // ---------------- Автозаполнение по клику в таблице ----------------

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                selectedItemId = 0;
                return;
            }

            var row = dataGridView1.CurrentRow;
            selectedItemId = Convert.ToInt32(row.Cells["OrderItemID"].Value);

            var productVal = row.Cells["OrderProduct"].Value;
            if (productVal != null && productVal != DBNull.Value)
                ProductcomboBox.SelectedValue = Convert.ToInt32(productVal);
            else
                ProductcomboBox.SelectedIndex = -1;

            QuantitytextBox.Text = row.Cells["OrderItemQuantity"].Value?.ToString() ?? "";
            PricetextBox.Text = row.Cells["OrderItemPrice"].Value?.ToString() ?? "";
        }

        // ---------------- Добавление позиции (со списанием) ----------------

        private void Addbutt_Click(object sender, EventArgs e)
        {
            if (ProductcomboBox.SelectedItem == null || !(ProductcomboBox.SelectedItem is DataRowView))
            {
                MessageBox.Show("Выберите товар", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(PricetextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Некорректная цена", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(QuantitytextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Некорректное количество (больше 0)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView row = (DataRowView)ProductcomboBox.SelectedItem;
            int productId = Convert.ToInt32(row["ProductID"]);

            try
            {
                using (var conn = Db.GetConnection())
                {
                    int stockQty = 0;
                    using (var stockCmd = new MySqlCommand("SELECT ProductQuantityInStock FROM `Product` WHERE ProductID = @id", conn))
                    {
                        stockCmd.Parameters.AddWithValue("@id", productId);
                        stockQty = Convert.ToInt32(stockCmd.ExecuteScalar());
                    }

                    int existingItemId = 0;
                    int existingQty = 0;

                    using (var check = new MySqlCommand(
                        @"SELECT OrderItemID, OrderItemQuantity FROM `OrderItem`
                          WHERE ItemOrderOrderID = @order AND OrderProduct = @product", conn))
                    {
                        check.Parameters.AddWithValue("@order", orderId);
                        check.Parameters.AddWithValue("@product", productId);

                        using (var rdr = check.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                existingItemId = rdr.GetInt32(0);
                                existingQty = rdr.GetInt32(1);
                            }
                        }
                    }

                    if (stockQty < qty)
                    {
                        MessageBox.Show($"На складе недостаточно товара. Доступно: {stockQty} шт.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (existingItemId > 0)
                    {
                        int newQty = existingQty + qty;
                        using (var cmd = new MySqlCommand(
                            @"UPDATE `OrderItem` SET
                                OrderItemQuantity = @qty,
                                OrderItemPrice = @price,
                                OrderItemTotal = @qty * @price
                              WHERE OrderItemID = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@qty", newQty);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@id", existingItemId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var cmd = new MySqlCommand(
                            @"INSERT INTO `OrderItem`
                              (ItemOrderOrderID, OrderProduct, OrderItemQuantity, OrderItemPrice, OrderItemTotal)
                              VALUES (@order, @product, @qty, @price, @qty * @price)", conn))
                        {
                            cmd.Parameters.AddWithValue("@order", orderId);
                            cmd.Parameters.AddWithValue("@product", productId);
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    using (var stockUpdate = new MySqlCommand(
                        "UPDATE `Product` SET ProductQuantityInStock = ProductQuantityInStock - @qty WHERE ProductID = @id", conn))
                    {
                        stockUpdate.Parameters.AddWithValue("@qty", qty);
                        stockUpdate.Parameters.AddWithValue("@id", productId);
                        stockUpdate.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления позиции: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadItems();
            RecalculateOrder();
            ClearInput();
            LoadProducts();
        }

        // ---------------- Изменение позиции ----------------

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Выберите позицию в таблице для изменения", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ProductcomboBox.SelectedItem == null || !(ProductcomboBox.SelectedItem is DataRowView)) return;
            if (!decimal.TryParse(PricetextBox.Text, out decimal price) || price < 0) return;
            if (!int.TryParse(QuantitytextBox.Text, out int qty) || qty <= 0) return;

            DataRowView row = (DataRowView)ProductcomboBox.SelectedItem;
            int productId = Convert.ToInt32(row["ProductID"]);

            try
            {
                using (var conn = Db.GetConnection())
                {
                    int oldQty = 0;
                    using (var getOld = new MySqlCommand("SELECT OrderItemQuantity FROM `OrderItem` WHERE OrderItemID = @id", conn))
                    {
                        getOld.Parameters.AddWithValue("@id", selectedItemId);
                        oldQty = Convert.ToInt32(getOld.ExecuteScalar());
                    }

                    int stockQty = 0;
                    using (var getStock = new MySqlCommand("SELECT ProductQuantityInStock FROM `Product` WHERE ProductID = @id", conn))
                    {
                        getStock.Parameters.AddWithValue("@id", productId);
                        stockQty = Convert.ToInt32(getStock.ExecuteScalar());
                    }

                    int diff = qty - oldQty;

                    if (diff > 0 && stockQty < diff)
                    {
                        MessageBox.Show($"На складе недостаточно товара. Доступно: {stockQty} шт.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var cmd = new MySqlCommand(
                        @"UPDATE `OrderItem` SET
                            OrderProduct = @product,
                            OrderItemQuantity = @qty,
                            OrderItemPrice = @price,
                            OrderItemTotal = @qty * @price
                          WHERE OrderItemID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@product", productId);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@id", selectedItemId);
                        cmd.ExecuteNonQuery();
                    }

                    if (diff != 0)
                    {
                        using (var stockUpdate = new MySqlCommand(
                            "UPDATE `Product` SET ProductQuantityInStock = ProductQuantityInStock - @diff WHERE ProductID = @id", conn))
                        {
                            stockUpdate.Parameters.AddWithValue("@diff", diff);
                            stockUpdate.Parameters.AddWithValue("@id", productId);
                            stockUpdate.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadItems();
            RecalculateOrder();
            ClearInput();
            LoadProducts();
        }

        // ---------------- Удаление позиции ----------------

        private void Delbutt_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Выберите позицию для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную позицию?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                {
                    int productId = 0;
                    int qtyToReturn = 0;

                    using (var getItem = new MySqlCommand("SELECT OrderProduct, OrderItemQuantity FROM `OrderItem` WHERE OrderItemID = @id", conn))
                    {
                        getItem.Parameters.AddWithValue("@id", selectedItemId);
                        using (var rdr = getItem.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                productId = rdr.GetInt32(0);
                                qtyToReturn = rdr.GetInt32(1);
                            }
                        }
                    }

                    using (var cmd = new MySqlCommand("DELETE FROM `OrderItem` WHERE OrderItemID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedItemId);
                        cmd.ExecuteNonQuery();
                    }

                    if (productId > 0 && qtyToReturn > 0)
                    {
                        using (var stockReturn = new MySqlCommand(
                            "UPDATE `Product` SET ProductQuantityInStock = ProductQuantityInStock + @qty WHERE ProductID = @id", conn))
                        {
                            stockReturn.Parameters.AddWithValue("@qty", qtyToReturn);
                            stockReturn.Parameters.AddWithValue("@id", productId);
                            stockReturn.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadItems();
            RecalculateOrder();
            ClearInput();
            LoadProducts();
        }

        // ---------------- Пересчёт суммы заказа ----------------

        private void RecalculateOrder()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    decimal basePrice = 0m;
                    using (var cmd = new MySqlCommand(
                        @"SELECT IFNULL(SUM(OrderItemQuantity * OrderItemPrice), 0)
                          FROM `OrderItem` WHERE ItemOrderOrderID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        basePrice = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    decimal disc = 0m;
                    using (var cmd = new MySqlCommand(
                        @"SELECT IFNULL(t.TitleDiscount, 0)
                          FROM `Order` o
                          LEFT JOIN `Client` c ON o.OrderClient = c.ClientID
                          LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                          WHERE o.OrderID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        disc = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    decimal discAmount = Math.Round(basePrice * disc / 100m, 2);

                    using (var cmd = new MySqlCommand(
                        @"UPDATE `Order` SET
                            OrderBasePrice = @base,
                            OrderDiscount = @disc,
                            OrderDiscountAmount = @discAmt
                          WHERE OrderID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@base", basePrice);
                        cmd.Parameters.AddWithValue("@disc", disc);
                        cmd.Parameters.AddWithValue("@discAmt", discAmount);
                        cmd.Parameters.AddWithValue("@id", orderId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка пересчёта суммы заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Прочее ----------------

        private void ClearProductCard()
        {
            NameLabel.Text = "";
            DescLabel.Text = "";
            ManufacturerLabel.Text = "";
            PriceLabel.Text = "";
            DiscountLabel.Text = "";
            picImage.Image = null;
        }

        private void ClearInput()
        {
            selectedItemId = 0;
            ProductcomboBox.SelectedIndex = -1;
            PricetextBox.Clear();
            QuantitytextBox.Clear();

            ClearProductCard();

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            ProductcomboBox.Focus();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушки
        private void PricetextBox_TextChanged(object sender, EventArgs e) { }
        private void QuantitytextBox_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}