using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class ReconnForm : Form
    {
        public ReconnForm()
        {
            InitializeComponent();
        }

        private void ReconnForm_Load(object sender, EventArgs e)
        {
            // Заполняем поля текущими настройками
            try
            {
                var builder = new MySqlConnectionStringBuilder(BaseConfig.ConnectionString);
                HostBox.Text = builder.Server;
                UserBox.Text = builder.UserID;
                PassBox.Text = builder.Password;
                DatabaseBox.Text = builder.Database;
            }
            catch
            {
                // Если строку распарсить не удалось, ставим дефолтные значения
                HostBox.Text = "10.207.106.12";
                DatabaseBox.Text = "db79";
            }
        }

        private void SaveButt_Click(object sender, EventArgs e)
        {
            string host = HostBox.Text.Trim();
            string user = UserBox.Text.Trim();
            string pass = PassBox.Text;
            string dbName = DatabaseBox.Text.Trim();

            if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(dbName))
            {
                MessageBox.Show("Заполните хост, логин и имя базы данных!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Строка подключения БЕЗ базы
            string serverConnStr = $"Server={host};Uid={user};Pwd={pass};CharacterSet=utf8mb4;";

            try
            {
                // 1. Пробуем подключиться к серверу MySQL
                using (var conn = new MySqlConnection(serverConnStr))
                {
                    conn.Open();

                    // 2. Проверяем наличие указанной базы данных
                    using (var cmd = new MySqlCommand($"SHOW DATABASES LIKE '{dbName}'", conn))
                    {
                        var result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            // БД нет — предлагаем создать
                            var dialog = MessageBox.Show(
                                $"База данных '{dbName}' не найдена на сервере.\nХотите создать её с таблицами?",
                                "База не найдена", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (dialog == DialogResult.Yes)
                            {
                                CreateDatabaseAndTables(conn, dbName);
                            }
                            else
                            {
                                return;
                            }
                        }
                    }
                }

                // 3. Сохраняем настройки в BaseConfig
                string finalConnStr = $"Server={host};Uid={user};Pwd={pass};Database={dbName};CharacterSet=utf8mb4;";
                BaseConfig.ConnectionString = finalConnStr;

                MessageBox.Show("Настройки сохранены. Подключение успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Не удалось подключиться к серверу СУБД.\nПроверьте хост, логин и пароль.\n\nДетали: " + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateDatabaseAndTables(MySqlConnection conn, string dbName)
        {
            try
            {
                string sql = $@"
                    CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4;
                    USE `{dbName}`;
                   
                    CREATE TABLE IF NOT EXISTS `Role` (
                        RoleID int PRIMARY KEY AUTO_INCREMENT,
                        RoleName varchar(100) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS `Unit` (
                        UnitID int PRIMARY KEY AUTO_INCREMENT,
                        UnitName varchar(100) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS `Manufacturer` (
                        ManufacturerID int PRIMARY KEY AUTO_INCREMENT,
                        ManufacturerName varchar(100) NOT NULL,
                        ManufacturerPhone varchar(20) NOT NULL UNIQUE
                    );

                    CREATE TABLE IF NOT EXISTS `Category` (
                        CategoryID int PRIMARY KEY AUTO_INCREMENT,
                        CategoryName varchar(100) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS `Supplier` (
                        SupplierID int PRIMARY KEY AUTO_INCREMENT,
                        SupplierName varchar(100) NOT NULL,
                        SupplierPhone varchar(20) NOT NULL UNIQUE
                    );

                    CREATE TABLE IF NOT EXISTS `Title` (
                        TitleID int PRIMARY KEY AUTO_INCREMENT,
                        TitleName varchar(100) NOT NULL,
                        TitleDiscount decimal(5,2) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS `Status` (
                        StatusID int PRIMARY KEY AUTO_INCREMENT,
                        StatusName varchar(100) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS `User` (
                        UserID int PRIMARY KEY AUTO_INCREMENT,
                        UserSurname varchar(100) NOT NULL,
                        UserName varchar(100) NOT NULL,
                        UserPatronymic varchar(100) NOT NULL,
                        UserLogin varchar(100) NOT NULL UNIQUE,
                        UserPassword varchar(100) NOT NULL,
                        UserPhone varchar(20) NOT NULL UNIQUE,
                        UserRole int NOT NULL,
                        FOREIGN KEY (UserRole) REFERENCES `Role`(RoleID) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS `Client` (
                        ClientID int PRIMARY KEY AUTO_INCREMENT,
                        ClientPhone varchar(20) NOT NULL UNIQUE,
                        ClientTitle int NOT NULL,
                        FOREIGN KEY (ClientTitle) REFERENCES `Title`(TitleID) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS `Product` (
                        ProductID int PRIMARY KEY AUTO_INCREMENT,
                        ProductName varchar(100) NOT NULL,
                        ProductUnit int NOT NULL,
                        ProductCost decimal(19,4) NOT NULL,
                        ProductManufacturer int NOT NULL,
                        ProductSupplier int NOT NULL,
                        ProductCategory int NOT NULL,
                        ProductQuantityInStock int NOT NULL,
                        ProductPhoto VARCHAR(255) NULL,
                        FOREIGN KEY (ProductUnit) REFERENCES `Unit`(UnitID) ON DELETE RESTRICT,
                        FOREIGN KEY (ProductManufacturer) REFERENCES `Manufacturer`(ManufacturerID) ON DELETE RESTRICT,
                        FOREIGN KEY (ProductSupplier) REFERENCES `Supplier`(SupplierID) ON DELETE RESTRICT,
                        FOREIGN KEY (ProductCategory) REFERENCES `Category`(CategoryID) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS `Order` (
                        OrderID int PRIMARY KEY AUTO_INCREMENT,
                        OrderClient int NOT NULL,
                        OrderUser int NOT NULL,
                        OrderStatus int NOT NULL,
                        OrderBasePrice decimal(10,2) NOT NULL,
                        OrderDiscount decimal(5,2) NOT NULL,
                        OrderDiscountAmount decimal(10,2) NOT NULL,
                        OrderDate datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        OrderDeliveryDate datetime NOT NULL,
                        FOREIGN KEY (OrderClient) REFERENCES `Client`(ClientID) ON DELETE RESTRICT,
                        FOREIGN KEY (OrderUser) REFERENCES `User`(UserID) ON DELETE RESTRICT,
                        FOREIGN KEY (OrderStatus) REFERENCES `Status`(StatusID) ON DELETE RESTRICT
                    );

                    CREATE TABLE IF NOT EXISTS `OrderItem` (
                        OrderItemID int PRIMARY KEY AUTO_INCREMENT,
                        ItemOrderOrderID int NOT NULL,
                        OrderProduct int NOT NULL,
                        OrderItemQuantity int NOT NULL,
                        OrderItemPrice decimal(10,2) NOT NULL,
                        OrderItemTotal decimal(10,2) NULL,
                        FOREIGN KEY (ItemOrderOrderID) REFERENCES `Order`(OrderID) ON DELETE CASCADE,
                        FOREIGN KEY (OrderProduct) REFERENCES `Product`(ProductID) ON DELETE RESTRICT,
                        UNIQUE KEY (ItemOrderOrderID, OrderProduct)
                    );

                    -- Добавляем базовые данные (роли и статусы), чтобы система работала
                    INSERT IGNORE INTO `Role` (RoleID, RoleName) VALUES (1, 'Администратор'), (2, 'Менеджер'), (3, 'Товаровед');
                    INSERT IGNORE INTO `Status` (StatusID, StatusName) VALUES (1, 'Новый'), (2, 'В обработке'), (3, 'Отправлен'), (4, 'Доставлен'), (5, 'Отменён');
                ";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("База данных и таблицы успешно созданы!\nНе забудьте добавить записи в справочники.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании базы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}