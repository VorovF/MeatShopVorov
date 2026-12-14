using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;

namespace MeatShopVorov
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Close();

        }

        private void ListsButt_Click(object sender, EventArgs e)
        {
            ListsForm LForm = new ListsForm();
            LForm.ShowDialog();
        }

        private void UsersButt_Click(object sender, EventArgs e)
        {

            UserForm UForm = new UserForm();
            UForm.ShowDialog();

        }

        private void ClientButt_Click(object sender, EventArgs e)
        {
            ClientForm CLForm = new ClientForm();
            CLForm.ShowDialog();
        }

        private void Order_Click(object sender, EventArgs e)
        {
            OrderForm ORForm = new OrderForm();
            ORForm.ShowDialog();
        }

        private void SpecButt_Click(object sender, EventArgs e)
        {
            ImpExpForm IPXForm = new ImpExpForm();
            IPXForm.ShowDialog();
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            if (LoginForm.l == true)
            {
                ListsButt.Visible = false;
                OrderButt.Visible = false;
                ClientButt.Visible = false;
                ProductButt.Visible = false;
                CreateReportButt.Visible = false;
            }
            if (LoginForm.k == true)
            {
                SpecButt.Visible = false;
                UsersButt.Visible = false;
                ListsButt.Visible = false;
                CreateReportButt.Visible = false;
            }
            if (LoginForm.p == true)
            {
                SpecButt.Visible = false;
                UsersButt.Visible = false;
                OrderButt.Visible = false;
                ClientButt.Visible = false;
                ProductButt.Visible = false;
            }
        }

        private void ProductButt_Click(object sender, EventArgs e)
        {
            ProductForm ProdForm = new ProductForm();
            ProdForm.ShowDialog();
        }

        private void CreateReportButt_Click(object sender, EventArgs e)
        {
            // 1. Выбор формата
            string format = null;

            using (var choice = new Form())
            {
                choice.Text = "Формат отчёта";
                choice.Size = new System.Drawing.Size(300, 150);
                choice.StartPosition = FormStartPosition.CenterParent;
                choice.FormBorderStyle = FormBorderStyle.FixedDialog;
                choice.MaximizeBox = false;
                choice.MinimizeBox = false;

                var btnWord = new Button { Text = "Word (.docx)", Left = 20, Top = 20, Width = 120, Height = 40 };
                var btnExcel = new Button { Text = "Excel (.xlsx)", Left = 150, Top = 20, Width = 120, Height = 40 };
                var btnCancel = new Button { Text = "Отмена", Left = 90, Top = 70, Width = 120, Height = 30, DialogResult = DialogResult.Cancel };

                btnWord.Click += (s, ev) => { format = "word"; choice.Close(); };
                btnExcel.Click += (s, ev) => { format = "excel"; choice.Close(); };

                choice.Controls.Add(btnWord);
                choice.Controls.Add(btnExcel);
                choice.Controls.Add(btnCancel);
                choice.AcceptButton = btnWord;
                choice.CancelButton = btnCancel;

                choice.ShowDialog();
            }

            if (format == null) return;

            // 2. Выбор пути
            using (var sfd = new SaveFileDialog())
            {
                if (format == "word")
                {
                    sfd.Filter = "Word документ (*.docx)|*.docx";
                    sfd.FileName = "Отчёт_HumaMeat_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".docx";
                }
                else
                {
                    sfd.Filter = "Excel документ (*.xlsx)|*.xlsx";
                    sfd.FileName = "Отчёт_HumaMeat_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                }

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (format == "word")
                        CreateWordReport(sfd.FileName);
                    else
                        CreateExcelReport(sfd.FileName);

                    MessageBox.Show("Отчёт сохранён:\n" + sfd.FileName,
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка создания отчёта: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------------- CreateWordReport ----------------

        private void CreateWordReport(string path)
        {
            // 1. Загружаем данные (только за текущий год)
            DataTable orders = new DataTable();
            decimal totalSum = 0m;
            int ordersCount = 0;

            using (var conn = Db.GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    @"SELECT o.OrderID, o.OrderDate, o.OrderDeliveryDate,
                     o.OrderBasePrice, o.OrderDiscount, o.OrderDiscountAmount,
                     c.ClientPhone,
                     s.StatusName,
                     CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS UserFIO
              FROM `Order` o
              LEFT JOIN `Client` c ON o.OrderClient = c.ClientID
              LEFT JOIN `Status` s ON o.OrderStatus = s.StatusID
              LEFT JOIN `User` u ON o.OrderUser = u.UserID
              WHERE YEAR(o.OrderDate) = YEAR(CURDATE())
              ORDER BY o.OrderID", conn))
                using (var da = new MySqlDataAdapter(cmd))
                    da.Fill(orders);

                ordersCount = orders.Rows.Count;
                foreach (DataRow row in orders.Rows)
                {
                    decimal basePrice = Convert.ToDecimal(row["OrderBasePrice"]);
                    decimal discAmt = Convert.ToDecimal(row["OrderDiscountAmount"]);
                    totalSum += basePrice - discAmt;
                }
            }

            // 2. Создаём Word
            var wordApp = new Word.Application();
            wordApp.Visible = false;

            try
            {
                var doc = wordApp.Documents.Add();
                var para = doc.Content.Paragraphs;

                // Заголовок
                var title = para.Add();
                title.Range.Text = "Отчёт мясного магазина \"HumaMeat'a\" за текущий год";
                title.Range.Font.Name = "Times New Roman";
                title.Range.Font.Size = 16;
                title.Range.Font.Bold = 1;
                title.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                // Дата
                var dateLine = para.Add();
                dateLine.Range.Text = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
                dateLine.Range.Font.Name = "Times New Roman";
                dateLine.Range.Font.Size = 11;
                dateLine.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                // Сводка
                var summary = para.Add();
                summary.Range.Text =
                    $"\nВсего заказов за {DateTime.Now.Year} год: {ordersCount}\n" +
                    $"Общая сумма (с учётом скидок): {totalSum:N2} руб.\n";
                summary.Range.Font.Name = "Times New Roman";
                summary.Range.Font.Size = 12;

                // Таблица заказов
                if (ordersCount > 0)
                {
                    var tablePara = para.Add();
                    tablePara.Range.Text = "\nСписок заказов:";
                    tablePara.Range.Font.Bold = 1;
                    tablePara.Range.Font.Size = 12;

                    var table = doc.Tables.Add(para.Add().Range, ordersCount + 1, 6);
                    table.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                    table.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                    table.Range.Font.Name = "Times New Roman";
                    table.Range.Font.Size = 10;

                    // Заголовки
                    string[] headers = { "№", "Дата", "Клиент", "Статус", "Сумма", "Скидка" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        table.Cell(1, i + 1).Range.Text = headers[i];
                        table.Cell(1, i + 1).Range.Font.Bold = 1;
                        table.Cell(1, i + 1).Shading.BackgroundPatternColor =
                            Word.WdColor.wdColorGray25;
                    }

                    // Данные
                    for (int r = 0; r < orders.Rows.Count; r++)
                    {
                        var row = orders.Rows[r];
                        table.Cell(r + 2, 1).Range.Text = row["OrderID"].ToString();
                        table.Cell(r + 2, 2).Range.Text =
                            Convert.ToDateTime(row["OrderDate"]).ToString("dd.MM.yyyy");
                        table.Cell(r + 2, 3).Range.Text = row["ClientPhone"].ToString();
                        table.Cell(r + 2, 4).Range.Text = row["StatusName"].ToString();
                        table.Cell(r + 2, 5).Range.Text =
                            Convert.ToDecimal(row["OrderBasePrice"]).ToString("N2");
                        table.Cell(r + 2, 6).Range.Text =
                            Convert.ToDecimal(row["OrderDiscountAmount"]).ToString("N2");
                    }
                }

                // Сохраняем
                doc.SaveAs(path, Word.WdSaveFormat.wdFormatXMLDocument);
                doc.Close();
            }
            finally
            {
                wordApp.Quit();
                System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
            }
        }

        // ---------------- CreateExcelReport ----------------

        private void CreateExcelReport(string path)
        {
            // 1. Загружаем данные (только за текущий год)
            DataTable orders = new DataTable();
            decimal totalSum = 0m;
            int ordersCount = 0;

            using (var conn = Db.GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    @"SELECT o.OrderID, o.OrderDate, o.OrderDeliveryDate,
                     o.OrderBasePrice, o.OrderDiscount, o.OrderDiscountAmount,
                     c.ClientPhone,
                     s.StatusName,
                     CONCAT(u.UserSurname,' ',u.UserName,' ',u.UserPatronymic) AS UserFIO
              FROM `Order` o
              LEFT JOIN `Client` c ON o.OrderClient = c.ClientID
              LEFT JOIN `Status` s ON o.OrderStatus = s.StatusID
              LEFT JOIN `User` u ON o.OrderUser = u.UserID
              WHERE YEAR(o.OrderDate) = YEAR(CURDATE())
              ORDER BY o.OrderID", conn))
                using (var da = new MySqlDataAdapter(cmd))
                    da.Fill(orders);

                ordersCount = orders.Rows.Count;
                foreach (DataRow row in orders.Rows)
                {
                    decimal basePrice = Convert.ToDecimal(row["OrderBasePrice"]);
                    decimal discAmt = Convert.ToDecimal(row["OrderDiscountAmount"]);
                    totalSum += basePrice - discAmt;
                }
            }

            // 2. Создаём Excel
            var excelApp = new Excel.Application();
            excelApp.Visible = false;
            excelApp.DisplayAlerts = false;

            try
            {
                var workbook = excelApp.Workbooks.Add();
                var sheet = (Excel.Worksheet)workbook.Sheets[1];
                sheet.Name = "Отчёт";

                // Заголовок
                sheet.Cells[1, 1] = "Отчёт мясного магазина \"HumaMeat'a\" за текущий год";
                var titleRange = sheet.Range["A1:F1"];
                titleRange.Merge();
                titleRange.Font.Size = 14;
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Дата
                sheet.Cells[2, 1] = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
                var dateRange = sheet.Range["A2:F2"];
                dateRange.Merge();
                dateRange.Font.Size = 10;
                dateRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Сводка
                sheet.Cells[4, 1] = $"Всего заказов за {DateTime.Now.Year} год:";
                sheet.Cells[4, 3] = ordersCount;
                sheet.Cells[5, 1] = "Общая сумма (с учётом скидок):";
                sheet.Cells[5, 3] = totalSum;
                sheet.Cells[5, 3].NumberFormat = "0";

                // Заголовки таблицы
                int headerRow = 7;
                string[] headers = { "№", "Дата", "Клиент", "Статус", "Сумма", "Скидка" };
                for (int i = 0; i < headers.Length; i++)
                {
                    sheet.Cells[headerRow, i + 1] = headers[i];
                    sheet.Cells[headerRow, i + 1].Font.Bold = true;
                    sheet.Cells[headerRow, i + 1].Interior.Color =
                        System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                    sheet.Cells[headerRow, i + 1].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                }

                // Данные
                for (int r = 0; r < orders.Rows.Count; r++)
                {
                    var row = orders.Rows[r];
                    int excelRow = headerRow + 1 + r;

                    sheet.Cells[excelRow, 1] = row["OrderID"].ToString();
                    sheet.Cells[excelRow, 2] = Convert.ToDateTime(row["OrderDate"]).ToString("dd.MM.yyyy");
                    sheet.Cells[excelRow, 3] = row["ClientPhone"].ToString();
                    sheet.Cells[excelRow, 4] = row["StatusName"].ToString();
                    sheet.Cells[excelRow, 5] = Convert.ToDecimal(row["OrderBasePrice"]);
                    sheet.Cells[excelRow, 6] = Convert.ToDecimal(row["OrderDiscountAmount"]);

                    sheet.Cells[excelRow, 5].NumberFormat = "0";
                    sheet.Cells[excelRow, 6].NumberFormat = "0";
                }

                // Границы
                int lastRow = headerRow + ordersCount;
                if (ordersCount > 0)
                {
                    var tableRange = sheet.Range[$"A{headerRow}:F{lastRow}"];
                    tableRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                // Автоширина
                sheet.Columns["A:F"].AutoFit();

                workbook.SaveAs(path);
                workbook.Close();
            }
            finally
            {
                excelApp.Quit();
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }
        }
    }
}
