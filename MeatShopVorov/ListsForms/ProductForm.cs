using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class ProductForm : Form
    {
        private DataTable products = new DataTable();
        private int selectedId = 0;

        // Храним имя файла картинки вместо массива байтов
        private string pendingPhotoName = null;

        // Путь к папке с картинками
        private readonly string imagesFolder;

        private const int ThumbWidth = 60;
        private const int ThumbHeight = 60;

        public ProductForm()
        {
            InitializeComponent();

            imagesFolder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadProducts();

            SortcomboBox.Items.Clear();
            SortcomboBox.Items.Add("По умолчанию");
            SortcomboBox.Items.Add("Цена по возрастанию");
            SortcomboBox.Items.Add("Цена по убыванию");
            SortcomboBox.SelectedIndex = 0;
        }
        private void ProductForm_Activated(object sender, EventArgs e)
        {
            if (LoginForm.k == true)
            {
                AddButt.Visible = false;
                SaveButt.Visible = false;
                pictureBox1.Visible = false;
                DelButt.Visible = false;
                label9.Visible = false;
                label10.Visible = false;
            }
        }
        // ---------------- Справочники ----------------

        private void LoadComboBoxes()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    FillCombo(conn, CategorycomboBox,
                        "SELECT CategoryID, CategoryName FROM `Category` ORDER BY CategoryName");

                    FillCombo(conn, FiltercomboBox,
                        "SELECT CategoryID, CategoryName FROM `Category` ORDER BY CategoryName",
                        addAllOption: true);

                    FillCombo(conn, ManufacturercomboBox,
                        "SELECT ManufacturerID, ManufacturerName FROM `Manufacturer` ORDER BY ManufacturerName");

                    FillCombo(conn, SuppliercomboBox,
                        "SELECT SupplierID, SupplierName FROM `Supplier` ORDER BY SupplierName");

                    FillCombo(conn, UnitcomboBox,
                        "SELECT UnitID, UnitName FROM `Unit` ORDER BY UnitName");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillCombo(MySqlConnection conn, ComboBox combo, string sql, bool addAllOption = false)
        {
            using (var cmd = new MySqlCommand(sql, conn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);

                if (addAllOption)
                {
                    var allRow = dt.NewRow();
                    allRow[0] = 0;
                    allRow[1] = "Все категории";
                    dt.Rows.InsertAt(allRow, 0);
                }

                combo.DataSource = dt;
                combo.DisplayMember = dt.Columns[1].ColumnName;
                combo.ValueMember = dt.Columns[0].ColumnName;
                combo.SelectedIndex = -1;
            }
        }

        // ---------------- Загрузка товаров ----------------

        private void LoadProducts()
        {
            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand(
                    @"SELECT p.ProductID, p.ProductName, p.ProductCost,
                             p.ProductQuantityInStock, p.ProductCategory,
                             p.ProductManufacturer, p.ProductSupplier, p.ProductUnit,
                             p.ProductPhoto,
                             c.CategoryName, m.ManufacturerName, s.SupplierName, u.UnitName
                      FROM `Product` p
                      LEFT JOIN `Category` c ON p.ProductCategory = c.CategoryID
                      LEFT JOIN `Manufacturer` m ON p.ProductManufacturer = m.ManufacturerID
                      LEFT JOIN `Supplier` s ON p.ProductSupplier = s.SupplierID
                      LEFT JOIN `Unit` u ON p.ProductUnit = u.UnitID
                      ORDER BY p.ProductID", conn))
                using (var da = new MySqlDataAdapter(cmd))
                {
                    products = new DataTable();
                    da.Fill(products);
                }

                if (!products.Columns.Contains("PhotoThumb"))
                    products.Columns.Add("PhotoThumb", typeof(Image));

                foreach (DataRow row in products.Rows)
                {
                    string photoName = row["ProductPhoto"] != DBNull.Value ? row["ProductPhoto"].ToString() : null;
                    row["PhotoThumb"] = GetThumbnail(photoName);
                }

                dataGridView1.DataSource = products;

                HideCol("ProductID");
                HideCol("ProductCategory");
                HideCol("ProductManufacturer");
                HideCol("ProductSupplier");
                HideCol("ProductUnit");
                HideCol("ProductPhoto");

                SetHeader("ProductName", "Название");
                SetHeader("ProductCost", "Цена");
                SetHeader("ProductQuantityInStock", "Кол-во");
                SetHeader("CategoryName", "Категория");
                SetHeader("ManufacturerName", "Производитель");
                SetHeader("SupplierName", "Поставщик");
                SetHeader("UnitName", "Ед.");
                SetHeader("PhotoThumb", "Фото");

                if (dataGridView1.Columns.Contains("PhotoThumb"))
                {
                    var col = dataGridView1.Columns["PhotoThumb"] as DataGridViewImageColumn;
                    if (col != null)
                    {
                        col.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        col.Width = ThumbWidth + 10;
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    }
                }

                if (dataGridView1.Columns.Contains("ProductCost"))
                    dataGridView1.Columns["ProductCost"].DefaultCellStyle.Format = "N2";

                dataGridView1.RowTemplate.Height = ThumbHeight + 6;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                    row.Height = ThumbHeight + 6;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Работа с картинками ----------------

        private Image GetThumbnail(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return MakePlaceholder();

            string fullPath = Path.Combine(imagesFolder, fileName);
            if (!File.Exists(fullPath)) return MakePlaceholder();

            try
            {
                using (var img = Image.FromFile(fullPath))
                {
                    var bmp = new Bitmap(ThumbWidth, ThumbHeight);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(img, 0, 0, ThumbWidth, ThumbHeight);
                    }
                    return bmp;
                }
            }
            catch { return MakePlaceholder(); }
        }

        private Image MakePlaceholder()
        {
            var bmp = new Bitmap(ThumbWidth, ThumbHeight);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (var f = new Font("Arial", 8))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("нет\nфото", f, Brushes.DimGray, new RectangleF(0, 0, ThumbWidth, ThumbHeight), sf);
                }
            }
            return bmp;
        }

        private void LoadPhotoButt_Click(object sender, EventArgs e)
        {
            const long maxSizeBytes = 3 * 1024 * 1024;   // 3 МБ

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                // Проверка размера файла
                var fi = new FileInfo(ofd.FileName);
                if (fi.Length > maxSizeBytes)
                {
                    MessageBox.Show(
                        $"Размер файла {fi.Length / 1024.0 / 1024.0:F2} МБ превышает допустимый лимит 3 МБ.\n" +
                        "Выберите изображение меньшего размера.",
                        "Файл слишком большой", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Прерываем загрузку
                }

                try
                {
                    // Генерируем уникальное имя файла
                    string ext = Path.GetExtension(ofd.FileName);
                    pendingPhotoName = Guid.NewGuid().ToString() + ext;
                    string destPath = Path.Combine(imagesFolder, pendingPhotoName);

                    // Копируем выбранный файл в папку Images
                    File.Copy(ofd.FileName, destPath, true);

                    // Показываем в PictureBox
                    pictureBox1.Image = Image.FromFile(destPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки фото: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            LoadPhotoButt_Click(sender, e);
        }

        // ---------------- Поиск и фильтр ----------------

        private void SearchTextBox_TextChanged(object sender, EventArgs e) { ApplySortAndFilter(); }
        private void FiltercomboBox_SelectedIndexChanged(object sender, EventArgs e) { ApplySortAndFilter(); }
        private void SortcomboBox_SelectedIndexChanged(object sender, EventArgs e) { ApplySortAndFilter(); }

        private void ApplySortAndFilter()
        {
            if (products == null) return;

            string search = SearchtextBox.Text.Trim();
            int filterCat = 0;
            if (FiltercomboBox.SelectedValue is int v) filterCat = v;

            string filter = "";

            if (search.Length > 0)
            {
                string safe = search.Replace("'", "''");
                filter = $"ProductName LIKE '%{safe}%'";
            }
            if (filterCat > 0)
            {
                if (filter.Length > 0) filter += " AND ";
                filter += $"ProductCategory = {filterCat}";
            }

            products.DefaultView.RowFilter = filter;

            if (SortcomboBox.SelectedIndex == 1) products.DefaultView.Sort = "ProductCost ASC";
            else if (SortcomboBox.SelectedIndex == 2) products.DefaultView.Sort = "ProductCost DESC";
            else products.DefaultView.Sort = "";
        }

        // ---------------- Автозаполнение ----------------

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0) return;

            var row = dataGridView1.CurrentRow;
            selectedId = Convert.ToInt32(row.Cells["ProductID"].Value);

            NametextBox.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            if (row.Cells["ProductCost"].Value != null && row.Cells["ProductCost"].Value != DBNull.Value)
                PricetextBox.Text = Convert.ToDecimal(row.Cells["ProductCost"].Value).ToString("0.00");
            else
                PricetextBox.Text = "";
            AmounttextBox.Text = row.Cells["ProductQuantityInStock"].Value?.ToString() ?? "";

            SetComboValue(CategorycomboBox, row.Cells["ProductCategory"].Value);
            SetComboValue(ManufacturercomboBox, row.Cells["ProductManufacturer"].Value);
            SetComboValue(SuppliercomboBox, row.Cells["ProductSupplier"].Value);
            SetComboValue(UnitcomboBox, row.Cells["ProductUnit"].Value);

            // Отображение фото из папки
            pendingPhotoName = null;
            string fileName = row.Cells["ProductPhoto"].Value?.ToString();
            if (string.IsNullOrEmpty(fileName))
            {
                pictureBox1.Image = null;
            }
            else
            {
                string fullPath = Path.Combine(imagesFolder, fileName);
                pictureBox1.Image = File.Exists(fullPath) ? Image.FromFile(fullPath) : null;
            }
        }

        private void SetComboValue(ComboBox combo, object value)
        {
            if (value == null || value == DBNull.Value) { combo.SelectedIndex = -1; return; }
            combo.SelectedValue = Convert.ToInt32(value);
        }

        private void AddButt_Click(object sender, EventArgs e)
        {
            SaveProduct(true);
            ClearInput();
            
        }

        private void SaveButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите товар в таблице для изменения", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveProduct(false);
        }

        private void SaveProduct(bool isNew)
        {
            string name = NametextBox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Введите название товара", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(PricetextBox.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Некорректная цена (введите число)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(AmounttextBox.Text, out int amount) || amount < 0)
            {
                MessageBox.Show("Некорректное количество (введите целое число)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CategorycomboBox.SelectedValue == null || ManufacturercomboBox.SelectedValue == null ||
                SuppliercomboBox.SelectedValue == null || UnitcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Обязательно выберите категорию, производителя, поставщика и единицу измерения!",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Db.GetConnection())
                {

                    string checkSql = "";
                    if (isNew)
                    {
                        checkSql = "SELECT COUNT(*) FROM `Product` WHERE ProductName = @name";
                    }
                    else
                    {
                        checkSql = "SELECT COUNT(*) FROM `Product` WHERE ProductName = @name AND ProductID <> @id";
                    }

                    using (var checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@name", name);
                        if (!isNew)
                            checkCmd.Parameters.AddWithValue("@id", selectedId);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Товар с таким названием уже существует. Введите другое название.",
                                            "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    if (isNew)
                    {
                        string sql = @"INSERT INTO `Product`
                              (ProductName, ProductUnit, ProductCost, ProductManufacturer,
                               ProductSupplier, ProductCategory, ProductQuantityInStock, ProductPhoto)
                              VALUES (@name, @unit, @cost, @man, @sup, @cat, @qty, @photo)";

                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@unit", Convert.ToInt32(UnitcomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@cost", cost);
                            cmd.Parameters.AddWithValue("@man", Convert.ToInt32(ManufacturercomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@sup", Convert.ToInt32(SuppliercomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@cat", Convert.ToInt32(CategorycomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@qty", amount);
                            cmd.Parameters.AddWithValue("@photo", (object)pendingPhotoName ?? DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string sql = @"UPDATE `Product` SET
                                 ProductName = @name, ProductUnit = @unit, ProductCost = @cost,
                                 ProductManufacturer = @man, ProductSupplier = @sup,
                                 ProductCategory = @cat, ProductQuantityInStock = @qty"
                                     + (pendingPhotoName != null ? ", ProductPhoto = @photo " : " ")
                                     + "WHERE ProductID = @id";

                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@unit", Convert.ToInt32(UnitcomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@cost", cost);
                            cmd.Parameters.AddWithValue("@man", Convert.ToInt32(ManufacturercomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@sup", Convert.ToInt32(SuppliercomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@cat", Convert.ToInt32(CategorycomboBox.SelectedValue));
                            cmd.Parameters.AddWithValue("@qty", amount);
                            if (pendingPhotoName != null)
                                cmd.Parameters.AddWithValue("@photo", pendingPhotoName);

                            cmd.Parameters.AddWithValue("@id", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Товар успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении в БД:\n\n" + ex.Message,
                                "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadProducts();
            ClearInput();
        }

        private void DelButt_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{NametextBox.Text}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = Db.GetConnection())
                using (var cmd = new MySqlCommand("DELETE FROM `Product` WHERE ProductID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Нельзя удалить товар — он используется в заказах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadProducts();
            ClearInput();
        }

        private void ClearInput()
        {
            selectedId = 0;
            pendingPhotoName = null;
            NametextBox.Clear();
            PricetextBox.Clear();
            AmounttextBox.Clear();
            CategorycomboBox.SelectedIndex = -1;
            ManufacturercomboBox.SelectedIndex = -1;
            SuppliercomboBox.SelectedIndex = -1;
            UnitcomboBox.SelectedIndex = -1;
            pictureBox1.Image = null;
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void HideCol(string name) { if (dataGridView1.Columns.Contains(name)) dataGridView1.Columns[name].Visible = false; }
        private void SetHeader(string name, string header) { if (dataGridView1.Columns.Contains(name)) dataGridView1.Columns[name].HeaderText = header; }

        private void ExitButt_Click(object sender, EventArgs e) { this.Close(); }

        // Заглушки
        private void NametextBox_TextChanged(object sender, EventArgs e) { }
        private void CategorycomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void PricetextBox_TextChanged(object sender, EventArgs e) { }
        private void AmounttextBox_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}