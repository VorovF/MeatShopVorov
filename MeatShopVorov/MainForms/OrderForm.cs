using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Word = Microsoft.Office.Interop.Word;

namespace MeatShopVorov
{
    public partial class OrderForm : Form
    {
        private DataTable orders = new DataTable();
        private int selectedOrderId = 0;

        // Пагинация
        private int pageSize = 5;
        private int currentPage = 1;
        private int totalPages = 1;

        public OrderForm()
        {
            InitializeComponent();
        }

        // ---------------- Загрузка формы ----------------

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadOrders();

            FirstPricetextBox.ReadOnly = true;
            PriceWithSaletextBox.ReadOnly = true;

            // Сортировка
            SortcomboBox.Items.Clear();
            SortcomboBox.Items.Add("По умолчанию");
            SortcomboBox.Items.Add("Сумма по возрастанию");
            SortcomboBox.Items.Add("Сумма по убыванию");
            SortcomboBox.SelectedIndex = 0;

            FillFilterCombo();

            // Первая цена — всегда 0
            FirstPricetextBox.Text = "0";
            RecalculateTotals();

            // Дата заказа — текущая, доставка — +2 дня
            OrderdateTimePicker2.ValueChanged -= OrderdateTimePicker2_ValueChanged;
            OrderdateTimePicker2.Value = DateTime.Now;
            DeliverydateTimePicker1.Value = DateTime.Now.AddDays(2);
            OrderdateTimePicker2.ValueChanged += OrderdateTimePicker2_ValueChanged;
        }

        // ---------------- Справочники ----------------

        private void LoadComboBoxes()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    FillCombo(conn, ClientcomboBox,
                        @"SELECT c.ClientID,
                                 CONCAT(c.ClientPhone, ' — ', IFNULL(t.TitleName,''), ' (', IFNULL(t.TitleDiscount,0), '%)') AS Display
                          FROM `Client` c
                          LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                          ORDER BY c.ClientPhone",
                        displayMember: "Display",
                        valueMember: "ClientID");

                    FillCombo(conn, UsercomboBox,
                        @"SELECT u.UserID,
                                 CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS Display
                          FROM `User` u ORDER BY u.UserSurname",
                        displayMember: "Display",
                        valueMember: "UserID");

                    FillCombo(conn, StatuscomboBox,
                        "SELECT StatusID, StatusName FROM `Status` ORDER BY StatusName",
                        displayMember: "StatusName",
                        valueMember: "StatusID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillCombo(MySqlConnection conn, ComboBox combo, string sql,
                               string displayMember = "Display",
                               string valueMember = null)
        {
            using (var cmd = new MySqlCommand(sql, conn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                combo.DataSource = dt;
                combo.DisplayMember = displayMember;
                combo.ValueMember = valueMember ?? dt.Columns[0].ColumnName;
                combo.SelectedIndex = -1;
            }
        }

        private void FillFilterCombo()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "SELECT StatusID, StatusName FROM `Status` ORDER BY StatusName", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    var allRow = dt.NewRow();
                    allRow[0] = 0;
                    allRow[1] = "Все статусы";
                    dt.Rows.InsertAt(allRow, 0);

                    FiltercomboBox.DataSource = dt;
                    FiltercomboBox.DisplayMember = "StatusName";
                    FiltercomboBox.ValueMember = "StatusID";
                    FiltercomboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фильтра статусов: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Загрузка заказов ----------------

        private void LoadOrders()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT o.OrderID, o.OrderClient, o.OrderUser, o.OrderStatus,
                             o.OrderBasePrice, o.OrderDiscount, o.OrderDiscountAmount,
                             o.OrderDate, o.OrderDeliveryDate,
                             c.ClientPhone, t.TitleName,
                             CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS UserFIO,
                             s.StatusName,
                             (SELECT COUNT(*) FROM `OrderItem` oi WHERE oi.ItemOrderOrderID = o.OrderID) AS ItemsCount
                      FROM `Order` o
                      LEFT JOIN `Client` c ON o.OrderClient = c.ClientID
                      LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                      LEFT JOIN `User` u ON o.OrderUser = u.UserID
                      LEFT JOIN `Status` s ON o.OrderStatus = s.StatusID
                      ORDER BY o.OrderID DESC", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    orders = new DataTable();
                    da.Fill(orders);
                }

                ApplySortAndFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Поиск + сортировка + фильтр ----------------

        private void ApplySortAndFilter()
        {
            if (orders == null) return;

            string search = SearchtextBox.Text.Trim();
            int filterStatus = 0;
            if (FiltercomboBox.SelectedValue is int v)
                filterStatus = v;

            // --- Фильтр ---
            string filter = "";

            if (search.Length > 0)
            {
                string safe = search.Replace("'", "''");
                filter = $"ClientPhone LIKE '%{safe}%' OR " +
                         $"StatusName LIKE '%{safe}%' OR " +
                         $"Convert(OrderDate, 'System.String') LIKE '%{safe}%'";
            }
            if (filterStatus > 0)
            {
                if (filter.Length > 0) filter = "(" + filter + ") AND ";
                filter += $"OrderStatus = {filterStatus}";
            }

            orders.DefaultView.RowFilter = filter;

            // --- Сортировка ---
            switch (SortcomboBox.SelectedIndex)
            {
                case 1: orders.DefaultView.Sort = "OrderBasePrice ASC"; break;
                case 2: orders.DefaultView.Sort = "OrderBasePrice DESC"; break;
                case 3: orders.DefaultView.Sort = "OrderDate ASC"; break;
                case 4: orders.DefaultView.Sort = "OrderDate DESC"; break;
                default: orders.DefaultView.Sort = ""; break;
            }

            // --- Пагинация ---
            currentPage = 1;
            ApplyPaginationFromView();
        }

        // ---------------- Пагинация ----------------

        private void ApplyPaginationFromView()
        {
            var view = orders.DefaultView;
            int totalRows = view.Count;

            totalPages = Math.Max(1, (int)Math.Ceiling(totalRows / (double)pageSize));
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            var pageTable = orders.Clone();

            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, totalRows);

            for (int i = start; i < end; i++)
                pageTable.ImportRow(view[i].Row);

            dataGridView1.DataSource = pageTable;

            // --- Покраска статусов ---
            foreach (DataGridViewRow gridRow in dataGridView1.Rows)
            {
                if (gridRow.Cells["StatusName"].Value != null)
                {
                    string status = gridRow.Cells["StatusName"].Value.ToString();

                    switch (status)
                    {
                        case "Доставлен":
                        case "Выполнен":
                            gridRow.Cells["StatusName"].Style.BackColor = Color.LightGreen;
                            gridRow.Cells["StatusName"].Style.ForeColor = Color.Black;
                            break;
                        case "Отменён":
                            gridRow.Cells["StatusName"].Style.BackColor = Color.LightCoral; // Красный
                            gridRow.Cells["StatusName"].Style.ForeColor = Color.Black;
                            break;
                        case "В обработке":
                        case "Выполняется":
                        case "Отправлен":
                            gridRow.Cells["StatusName"].Style.BackColor = Color.LightBlue; // Синий
                            gridRow.Cells["StatusName"].Style.ForeColor = Color.Black;
                            break;
                        case "Новый":
                            gridRow.Cells["StatusName"].Style.BackColor = Color.LightYellow; // Желтый (для других)
                            gridRow.Cells["StatusName"].Style.ForeColor = Color.Black;
                            break;
                        default:
                            gridRow.Cells["StatusName"].Style.BackColor = Color.WhiteSmoke;
                            gridRow.Cells["StatusName"].Style.ForeColor = Color.Black;
                            break;
                    }
                }
            }
            // -------------------------

            // Скрываем только ID
            HideCol("OrderClient");
            HideCol("OrderUser");
            HideCol("OrderStatus");

            SetHeader("OrderID", "№");
            SetHeader("ClientPhone", "Клиент");
            SetHeader("TitleName", "Титул");
            SetHeader("UserFIO", "Пользователь");
            SetHeader("StatusName", "Статус");
            SetHeader("OrderBasePrice", "Сумма");
            SetHeader("OrderDiscount", "Скидка, %");
            SetHeader("OrderDiscountAmount", "Скидка");
            SetHeader("OrderDate", "Дата заказа");
            SetHeader("OrderDeliveryDate", "Дата доставки");
            SetHeader("ItemsCount", "Позиций");

            if (dataGridView1.Columns.Contains("StatusName"))
                dataGridView1.Columns["StatusName"].Visible = true;

            if (dataGridView1.Columns.Contains("OrderBasePrice"))
                dataGridView1.Columns["OrderBasePrice"].DefaultCellStyle.Format = "N2";
            if (dataGridView1.Columns.Contains("OrderDiscountAmount"))
                dataGridView1.Columns["OrderDiscountAmount"].DefaultCellStyle.Format = "N2";
            if (dataGridView1.Columns.Contains("OrderDiscount"))
                dataGridView1.Columns["OrderDiscount"].DefaultCellStyle.Format = "N2";
            if (dataGridView1.Columns.Contains("OrderDate"))
                dataGridView1.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            if (dataGridView1.Columns.Contains("OrderDeliveryDate"))
                dataGridView1.Columns["OrderDeliveryDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            PageLabel.Text = $"Страница {currentPage} из {totalPages}";
            PrevPageButt.Enabled = currentPage > 1;
            NextPageButt.Enabled = currentPage < totalPages;

            selectedOrderId = 0;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void PrevPageButt_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                ApplyPaginationFromView();
            }
        }

        private void NextPageButt_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                ApplyPaginationFromView();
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

        // ---------------- Обработчики поиска/сортировки/фильтра ----------------

        private void Searchtextbox_TextChanged(object sender, EventArgs e)
        {
            ApplySortAndFilter();
        }

        private void SortcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySortAndFilter();
        }

        private void FiltercomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySortAndFilter();
        }

        // ---------------- Автозаполнение ----------------

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                selectedOrderId = 0;
                return;
            }

            var row = dataGridView1.CurrentRow;
            selectedOrderId = Convert.ToInt32(row.Cells["OrderID"].Value);

            // Клиент
            var clientVal = row.Cells["OrderClient"].Value;
            if (clientVal != null && clientVal != DBNull.Value)
                ClientcomboBox.SelectedValue = Convert.ToInt32(clientVal);
            else
                ClientcomboBox.SelectedIndex = -1;

            // Пользователь
            var userVal = row.Cells["OrderUser"].Value;
            if (userVal != null && userVal != DBNull.Value)
                UsercomboBox.SelectedValue = Convert.ToInt32(userVal);
            else
                UsercomboBox.SelectedIndex = -1;

            // Статус
            var statusVal = row.Cells["OrderStatus"].Value;
            if (statusVal != null && statusVal != DBNull.Value)
                StatuscomboBox.SelectedValue = Convert.ToInt32(statusVal);
            else
                StatuscomboBox.SelectedIndex = -1;

            // FirstPrice — всегда 0
            FirstPricetextBox.Text = "0";

            // Скидка
            SaletextBox.Text = row.Cells["OrderDiscount"].Value?.ToString() ?? "0";
            RecalculateTotals();

        }

        // ---------------- Дата доставки = дата заказа + 2 дня ----------------

        private void OrderdateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            DeliverydateTimePicker1.Value = OrderdateTimePicker2.Value.AddDays(2);
        }

        // ---------------- AddButt ----------------

        private void AddButt_Click(object sender, EventArgs e)
        {
            if (ClientcomboBox.SelectedValue == null ||
                UsercomboBox.SelectedValue == null ||
                StatuscomboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента, пользователя и статус", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(FirstPricetextBox.Text, out decimal basePrice) || basePrice < 0)
            {
                MessageBox.Show("Некорректная сумма заказа", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(SaletextBox.Text, out decimal disc) || disc < 0 || disc > 100)
            {
                MessageBox.Show("Некорректная скидка (0..100)", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal discAmount = Math.Round(basePrice * disc / 100m, 2);

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"INSERT INTO `Order`
                      (OrderClient, OrderUser, OrderStatus, OrderBasePrice,
                       OrderDiscount, OrderDiscountAmount, OrderDate, OrderDeliveryDate)
                      VALUES (@client, @user, @status, @base,
                              @disc, @discAmt, @date, @delivery);
                      SELECT LAST_INSERT_ID();", conn))
                {
                    cmd.Parameters.AddWithValue("@client", Convert.ToInt32(ClientcomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@user", Convert.ToInt32(UsercomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@status", Convert.ToInt32(StatuscomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@base", basePrice);
                    cmd.Parameters.AddWithValue("@disc", disc);
                    cmd.Parameters.AddWithValue("@discAmt", discAmount);
                    cmd.Parameters.AddWithValue("@date", OrderdateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@delivery", DeliverydateTimePicker1.Value);

                    int newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                    MessageBox.Show($"Заказ №{newOrderId} создан.\n" +
                                    "Добавьте позиции через «Позиции заказа».",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания заказа: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            currentPage = 1;
            LoadOrders();
            ClearInput();
        }

        // ---------------- SaveButt ----------------

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Выберите заказ в таблице для изменения",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ClientcomboBox.SelectedValue == null ||
                UsercomboBox.SelectedValue == null ||
                StatuscomboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента, пользователя и статус", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(FirstPricetextBox.Text, out decimal basePrice) || basePrice < 0)
            {
                MessageBox.Show("Некорректная сумма заказа", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(SaletextBox.Text, out decimal disc) || disc < 0 || disc > 100)
            {
                MessageBox.Show("Некорректная скидка (0..100)", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal discAmount = Math.Round(basePrice * disc / 100m, 2);

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"UPDATE `Order` SET
                        OrderClient = @client, OrderUser = @user, OrderStatus = @status,
                        OrderBasePrice = @base, OrderDiscount = @disc,
                        OrderDiscountAmount = @discAmt,
                        OrderDate = @date, OrderDeliveryDate = @delivery
                      WHERE OrderID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@client", Convert.ToInt32(ClientcomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@user", Convert.ToInt32(UsercomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@status", Convert.ToInt32(StatuscomboBox.SelectedValue));
                    cmd.Parameters.AddWithValue("@base", basePrice);
                    cmd.Parameters.AddWithValue("@disc", disc);
                    cmd.Parameters.AddWithValue("@discAmt", discAmount);
                    cmd.Parameters.AddWithValue("@date", OrderdateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@delivery", DeliverydateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@id", selectedOrderId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadOrders();
            ClearInput();
        }

        // ---------------- DelButt ----------------

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Выберите заказ для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить заказ №{selectedOrderId}?\n" +
                "Все позиции заказа также будут удалены.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    "DELETE FROM `Order` WHERE OrderID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedOrderId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить заказ — есть связанные позиции.\n" +
                                "Сначала удалите позиции в OrderItemForm.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadOrders();
            ClearInput();
        }

        // ---------------- Скидка клиента ----------------

        private void ClientcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ClientcomboBox.SelectedValue == null) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT IFNULL(t.TitleDiscount, 0)
                      FROM `Client` c
                      LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                      WHERE c.ClientID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(ClientcomboBox.SelectedValue));
                    object val = cmd.ExecuteScalar();
                    decimal disc = (val != null && val != DBNull.Value) ? Convert.ToDecimal(val) : 0m;
                    SaletextBox.Text = disc.ToString("0.00");
                    RecalculateTotals();
                }
            }
            catch { }
        }

        private void RecalculateTotals()
        {
            if (!decimal.TryParse(FirstPricetextBox.Text, out decimal basePrice))
                basePrice = 0m;
            if (!decimal.TryParse(SaletextBox.Text, out decimal disc))
                disc = 0m;

            decimal discAmount = Math.Round(basePrice * disc / 100m, 2);
            PriceWithSaletextBox.Text = (basePrice - discAmount).ToString("0.00");
        }

        private void FirstPricetextBox_TextChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void SaletextBox_TextChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        // ---------------- Переходы ----------------

        private void OrderItembutt_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Выберите заказ в списке", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var f = new OrderItemForm(selectedOrderId);
            f.ShowDialog();
            LoadOrders();
        }

        private void OrderStatusButt_Click(object sender, EventArgs e)
        {
            var f = new StatusForm();
            f.ShowDialog();
            LoadOrders();
        }

        // ---------------- Чек в Word ----------------

        private void PrintCheckbutt_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Выберите заказ для печати", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Word документ (*.docx)|*.docx";
                sfd.FileName = $"Чек_заказ_{selectedOrderId}_" +
                               DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".docx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    CreateCheckWord(selectedOrderId, sfd.FileName);
                    MessageBox.Show("Чек сохранён:\n" + sfd.FileName,
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка создания чека: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreateCheckWord(int orderId, string path)
        {
            var sb = new StringBuilder();

            using (var conn = Db.GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    @"SELECT o.OrderID, o.OrderBasePrice, o.OrderDiscount,
                             o.OrderDiscountAmount, o.OrderDate, o.OrderDeliveryDate,
                             c.ClientPhone, t.TitleName, t.TitleDiscount,
                             s.StatusName,
                             CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS UserFIO
                      FROM `Order` o
                      LEFT JOIN `Client` c ON o.OrderClient = c.ClientID
                      LEFT JOIN `Title` t ON c.ClientTitle = t.TitleID
                      LEFT JOIN `Status` s ON o.OrderStatus = s.StatusID
                      LEFT JOIN `User` u ON o.OrderUser = u.UserID
                      WHERE o.OrderID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read()) throw new Exception("Заказ не найден");

                        sb.AppendLine("ООО «Мясной Магазин»");
                        sb.AppendLine("------------------------------");
                        sb.AppendLine($"Чек к заказу №{rdr["OrderID"]}");
                        sb.AppendLine($"Дата: {Convert.ToDateTime(rdr["OrderDate"]):dd.MM.yyyy HH:mm}");
                        sb.AppendLine($"Доставка: {Convert.ToDateTime(rdr["OrderDeliveryDate"]):dd.MM.yyyy HH:mm}");
                        sb.AppendLine($"Клиент: {rdr["ClientPhone"]}");
                        sb.AppendLine($"Титул: {rdr["TitleName"]} ({rdr["TitleDiscount"]}%)");
                        sb.AppendLine($"Статус: {rdr["StatusName"]}");
                        sb.AppendLine($"Оформил: {rdr["UserFIO"]}");
                        sb.AppendLine("------------------------------");
                        sb.AppendLine("Товар                Кол-во   Сумма");
                    }
                }

                using (var cmd = new MySqlCommand(
                    @"SELECT p.ProductName, oi.OrderItemQuantity,
                             oi.OrderItemPrice,
                             (oi.OrderItemQuantity * oi.OrderItemPrice) AS Total
                      FROM `OrderItem` oi
                      JOIN `Product` p ON oi.OrderProduct = p.ProductID
                      WHERE oi.ItemOrderOrderID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string name = rdr["ProductName"].ToString();
                            if (name.Length > 20) name = name.Substring(0, 20);
                            sb.AppendLine($"{name,-20} {rdr["OrderItemQuantity"],6} {Convert.ToDecimal(rdr["Total"]),10:N2}");
                        }
                    }
                }
            }

            var row = orders.Select($"OrderID = {orderId}").FirstOrDefault();
            if (row != null)
            {
                decimal basePrice = Convert.ToDecimal(row["OrderBasePrice"]);
                decimal disc = Convert.ToDecimal(row["OrderDiscount"]);
                decimal discAmt = Convert.ToDecimal(row["OrderDiscountAmount"]);
                decimal total = basePrice - discAmt;

                sb.AppendLine("------------------------------");
                sb.AppendLine($"Сумма без скидки: {basePrice,14:N2}");
                sb.AppendLine($"Скидка ({disc}%): {discAmt,14:N2}");
                sb.AppendLine($"ИТОГО: {total,14:N2}");
            }

            sb.AppendLine("------------------------------");
            sb.AppendLine("Спасибо за покупку!");

            // Word
            var wordApp = new Word.Application();
            wordApp.Visible = false;

            try
            {
                var doc = wordApp.Documents.Add();
                var para = doc.Content.Paragraphs.Add();
                para.Range.Text = sb.ToString();
                para.Range.Font.Name = "Consolas";
                para.Range.Font.Size = 10;

                doc.SaveAs(path, Word.WdSaveFormat.wdFormatXMLDocument);
                doc.Close();
            }
            finally
            {
                wordApp.Quit();
            }
        }

        // ---------------- Прочее ----------------

        private void ClearInput()
        {
            selectedOrderId = 0;
            ClientcomboBox.SelectedIndex = -1;
            UsercomboBox.SelectedIndex = -1;
            StatuscomboBox.SelectedIndex = -1;
            FirstPricetextBox.Text = "0";
            SaletextBox.Clear();
            PriceWithSaletextBox.Text = "0";

            OrderdateTimePicker2.ValueChanged -= OrderdateTimePicker2_ValueChanged;
            OrderdateTimePicker2.Value = DateTime.Now;
            DeliverydateTimePicker1.Value = DateTime.Now.AddDays(2);
            OrderdateTimePicker2.ValueChanged += OrderdateTimePicker2_ValueChanged;

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушки
        private void StatuscomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void UsercomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void PriceWithSaletextBox_TextChanged(object sender, EventArgs e) { }
        private void DeliverydateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}