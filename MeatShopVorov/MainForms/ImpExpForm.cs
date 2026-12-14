using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public partial class ImpExpForm : Form
    {
        // Список доступных таблиц
        private readonly string[] tables = new string[]
        {
            "Role", "User", "Unit", "Manufacturer", "Category",
            "Supplier", "Product", "Title", "Client", "Status",
            "`Order`", "OrderItem"
        };

        private readonly string[] tablesDisplay = new string[]
        {
            "Role", "User", "Unit", "Manufacturer", "Category",
            "Supplier", "Product", "Title", "Client", "Status",
            "Order", "OrderItem"
        };

        public ImpExpForm()
        {
            InitializeComponent();
        }

        private void ImpExpForm_Load(object sender, EventArgs e)
        {
            ChooseTablecomboBox.Items.Clear();
            ChooseTablecomboBox.Items.AddRange(tablesDisplay);
            ChooseTablecomboBox.SelectedIndex = 0;

            SelectFormatcomboBox.Items.Clear();
            SelectFormatcomboBox.Items.Add("CSV");
            SelectFormatcomboBox.SelectedIndex = 0;
        }

        // ---------------- Экспорт ----------------

        private void Exportbutton_Click(object sender, EventArgs e)
        {
            if (ChooseTablecomboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите таблицу", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string table = tables[ChooseTablecomboBox.SelectedIndex];

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV-файл (*.csv)|*.csv";
                sfd.FileName = ChooseTablecomboBox.SelectedItem + "_" +
                               DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ExportToCsv(table, sfd.FileName);
                    MessageBox.Show("Экспорт завершён:\n" + sfd.FileName,
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToCsv(string table, string path)
        {
            DataTable dt = new DataTable();

            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand($"SELECT * FROM {table}", conn))
            using (var da = new MySqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            var sb = new StringBuilder();

            // Заголовок
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(EscapeCsv(dt.Columns[i].ColumnName));
            }
            sb.AppendLine();

            // Строки
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(';');
                    object val = row[i];
                    if (val == DBNull.Value) continue;

                    if (val is byte[]) { sb.Append("<BLOB>"); continue; }

                    sb.Append(EscapeCsv(val.ToString()));
                }
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(";") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        // ---------------- Импорт ----------------

        private void Importbutton_Click(object sender, EventArgs e)
        {
            if (ChooseTablecomboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите таблицу", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string table = tables[ChooseTablecomboBox.SelectedIndex];

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV-файл (*.csv)|*.csv";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                var result = MessageBox.Show(
                    $"Импортировать данные из файла в таблицу {ChooseTablecomboBox.SelectedItem}?\n\n" +
                    "Существующие записи НЕ удаляются, добавляются новые.",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                try
                {
                    int count = ImportFromCsv(table, ofd.FileName);
                    MessageBox.Show($"Импортировано строк: {count}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка импорта: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private int ImportFromCsv(string table, string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length < 2) return 0;

            string[] headers = SplitCsvLine(lines[0]);
            int inserted = 0;

            using (var conn = Db.GetConnection())
            {
                for (int ln = 1; ln < lines.Length; ln++)
                {
                    if (string.IsNullOrWhiteSpace(lines[ln])) continue;

                    string[] values = SplitCsvLine(lines[ln]);
                    if (values.Length != headers.Length)
                        throw new Exception($"Строка {ln + 1}: кол-во значений ({values.Length}) " +
                                            $"не совпадает с кол-вом колонок ({headers.Length})");

                    var cols = new StringBuilder();
                    var pars = new StringBuilder();

                    for (int i = 0; i < headers.Length; i++)
                    {
                        if (i > 0) { cols.Append(", "); pars.Append(", "); }
                        cols.Append(headers[i]);
                        pars.Append("@p" + i);
                    }

                    string sql = $"INSERT INTO {table} ({cols}) VALUES ({pars})";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        for (int i = 0; i < headers.Length; i++)
                        {
                            string v = values[i];
                            if (v == "<BLOB>") v = "";

                            cmd.Parameters.AddWithValue("@p" + i,
                                string.IsNullOrEmpty(v) ? (object)DBNull.Value : v);
                        }
                        cmd.ExecuteNonQuery();
                        inserted++;
                    }
                }
            }

            return inserted;
        }
        private string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++;
                        }
                        else inQuotes = false;
                    }
                    else sb.Append(c);
                }
                else
                {
                    if (c == '"') inQuotes = true;
                    else if (c == ';') { result.Add(sb.ToString()); sb.Clear(); }
                    else sb.Append(c);
                }
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }

        // ---------------- Прочее ----------------

        private void ExitButt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Заглушки
        private void ChooseTablecomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void SelectFormatcomboBox_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}