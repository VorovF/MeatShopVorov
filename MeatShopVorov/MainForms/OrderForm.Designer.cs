
namespace MeatShopVorov
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            this.UsercomboBox = new System.Windows.Forms.ComboBox();
            this.ExitButt = new System.Windows.Forms.Button();
            this.SaveButt = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.prodlabl = new System.Windows.Forms.Label();
            this.ClientcomboBox = new System.Windows.Forms.ComboBox();
            this.DeliverydateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.OrderdateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.StatuscomboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PriceWithSaletextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.FirstPricetextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.OrderItembutt = new System.Windows.Forms.Button();
            this.PrintCheckbutt = new System.Windows.Forms.Button();
            this.OrderStatusButt = new System.Windows.Forms.Button();
            this.AddButt = new System.Windows.Forms.Button();
            this.PageLabel = new System.Windows.Forms.Label();
            this.PrevPageButt = new System.Windows.Forms.Button();
            this.NextPageButt = new System.Windows.Forms.Button();
            this.DelButt = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.SaletextBox = new System.Windows.Forms.TextBox();
            this.SortcomboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.SearchtextBox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.FiltercomboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // UsercomboBox
            // 
            this.UsercomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UsercomboBox.FormattingEnabled = true;
            this.UsercomboBox.Location = new System.Drawing.Point(4, 515);
            this.UsercomboBox.Name = "UsercomboBox";
            this.UsercomboBox.Size = new System.Drawing.Size(199, 21);
            this.UsercomboBox.TabIndex = 39;
            this.UsercomboBox.SelectedIndexChanged += new System.EventHandler(this.UsercomboBox_SelectedIndexChanged);
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.ExitButt.Location = new System.Drawing.Point(686, 604);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(197, 50);
            this.ExitButt.TabIndex = 38;
            this.ExitButt.Text = "Выйти";
            this.ExitButt.UseVisualStyleBackColor = false;
            this.ExitButt.Click += new System.EventHandler(this.ExitButt_Click);
            // 
            // SaveButt
            // 
            this.SaveButt.BackColor = System.Drawing.Color.DimGray;
            this.SaveButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SaveButt.ForeColor = System.Drawing.Color.Lime;
            this.SaveButt.Location = new System.Drawing.Point(10, 604);
            this.SaveButt.Name = "SaveButt";
            this.SaveButt.Size = new System.Drawing.Size(192, 50);
            this.SaveButt.TabIndex = 37;
            this.SaveButt.Text = "Сохранить";
            this.SaveButt.UseVisualStyleBackColor = false;
            this.SaveButt.Click += new System.EventHandler(this.SaveButt_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 88);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1102, 363);
            this.dataGridView1.TabIndex = 36;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(891, 500);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 35;
            this.label3.Text = "Дата Заказа";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(891, 454);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 34;
            this.label4.Text = "Дата Доставки";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1, 500);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 31;
            this.label2.Text = "Работник";
            // 
            // prodlabl
            // 
            this.prodlabl.AutoSize = true;
            this.prodlabl.ForeColor = System.Drawing.Color.White;
            this.prodlabl.Location = new System.Drawing.Point(1, 454);
            this.prodlabl.Name = "prodlabl";
            this.prodlabl.Size = new System.Drawing.Size(43, 13);
            this.prodlabl.TabIndex = 30;
            this.prodlabl.Text = "Клиент";
            // 
            // ClientcomboBox
            // 
            this.ClientcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ClientcomboBox.FormattingEnabled = true;
            this.ClientcomboBox.Location = new System.Drawing.Point(4, 470);
            this.ClientcomboBox.Name = "ClientcomboBox";
            this.ClientcomboBox.Size = new System.Drawing.Size(199, 21);
            this.ClientcomboBox.TabIndex = 40;
            this.ClientcomboBox.SelectedIndexChanged += new System.EventHandler(this.ClientcomboBox_SelectedIndexChanged);
            // 
            // DeliverydateTimePicker1
            // 
            this.DeliverydateTimePicker1.Location = new System.Drawing.Point(889, 471);
            this.DeliverydateTimePicker1.Name = "DeliverydateTimePicker1";
            this.DeliverydateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.DeliverydateTimePicker1.TabIndex = 41;
            this.DeliverydateTimePicker1.ValueChanged += new System.EventHandler(this.DeliverydateTimePicker1_ValueChanged);
            // 
            // OrderdateTimePicker2
            // 
            this.OrderdateTimePicker2.Location = new System.Drawing.Point(889, 516);
            this.OrderdateTimePicker2.Name = "OrderdateTimePicker2";
            this.OrderdateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.OrderdateTimePicker2.TabIndex = 42;
            this.OrderdateTimePicker2.ValueChanged += new System.EventHandler(this.OrderdateTimePicker2_ValueChanged);
            // 
            // StatuscomboBox
            // 
            this.StatuscomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatuscomboBox.FormattingEnabled = true;
            this.StatuscomboBox.Location = new System.Drawing.Point(209, 470);
            this.StatuscomboBox.Name = "StatuscomboBox";
            this.StatuscomboBox.Size = new System.Drawing.Size(199, 21);
            this.StatuscomboBox.TabIndex = 44;
            this.StatuscomboBox.SelectedIndexChanged += new System.EventHandler(this.StatuscomboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(210, 454);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 43;
            this.label1.Text = "Статус Заказа";
            // 
            // PriceWithSaletextBox
            // 
            this.PriceWithSaletextBox.Enabled = false;
            this.PriceWithSaletextBox.Location = new System.Drawing.Point(685, 515);
            this.PriceWithSaletextBox.Name = "PriceWithSaletextBox";
            this.PriceWithSaletextBox.ReadOnly = true;
            this.PriceWithSaletextBox.Size = new System.Drawing.Size(200, 20);
            this.PriceWithSaletextBox.TabIndex = 49;
            this.PriceWithSaletextBox.Visible = false;
            this.PriceWithSaletextBox.TextChanged += new System.EventHandler(this.PriceWithSaletextBox_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(687, 501);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 13);
            this.label6.TabIndex = 48;
            this.label6.Text = "Цена со скидкой";
            this.label6.Visible = false;
            // 
            // FirstPricetextBox
            // 
            this.FirstPricetextBox.Location = new System.Drawing.Point(209, 515);
            this.FirstPricetextBox.Name = "FirstPricetextBox";
            this.FirstPricetextBox.Size = new System.Drawing.Size(200, 20);
            this.FirstPricetextBox.TabIndex = 51;
            this.FirstPricetextBox.Visible = false;
            this.FirstPricetextBox.TextChanged += new System.EventHandler(this.FirstPricetextBox_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Enabled = false;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(212, 501);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 13);
            this.label7.TabIndex = 50;
            this.label7.Text = "Изначальная Цена";
            this.label7.Visible = false;
            // 
            // OrderItembutt
            // 
            this.OrderItembutt.BackColor = System.Drawing.Color.DimGray;
            this.OrderItembutt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OrderItembutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OrderItembutt.ForeColor = System.Drawing.Color.Aqua;
            this.OrderItembutt.Location = new System.Drawing.Point(210, 604);
            this.OrderItembutt.Name = "OrderItembutt";
            this.OrderItembutt.Size = new System.Drawing.Size(192, 50);
            this.OrderItembutt.TabIndex = 52;
            this.OrderItembutt.Text = "Открыть состав выбранного заказа";
            this.OrderItembutt.UseVisualStyleBackColor = false;
            this.OrderItembutt.Click += new System.EventHandler(this.OrderItembutt_Click);
            // 
            // PrintCheckbutt
            // 
            this.PrintCheckbutt.BackColor = System.Drawing.Color.DimGray;
            this.PrintCheckbutt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrintCheckbutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PrintCheckbutt.ForeColor = System.Drawing.Color.White;
            this.PrintCheckbutt.Location = new System.Drawing.Point(892, 604);
            this.PrintCheckbutt.Name = "PrintCheckbutt";
            this.PrintCheckbutt.Size = new System.Drawing.Size(197, 50);
            this.PrintCheckbutt.TabIndex = 53;
            this.PrintCheckbutt.Text = "Распечатать чек";
            this.PrintCheckbutt.UseVisualStyleBackColor = false;
            this.PrintCheckbutt.Click += new System.EventHandler(this.PrintCheckbutt_Click);
            // 
            // OrderStatusButt
            // 
            this.OrderStatusButt.BackColor = System.Drawing.Color.DimGray;
            this.OrderStatusButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OrderStatusButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OrderStatusButt.ForeColor = System.Drawing.Color.White;
            this.OrderStatusButt.Location = new System.Drawing.Point(892, 552);
            this.OrderStatusButt.Name = "OrderStatusButt";
            this.OrderStatusButt.Size = new System.Drawing.Size(197, 45);
            this.OrderStatusButt.TabIndex = 54;
            this.OrderStatusButt.Text = "Статусы заказа";
            this.OrderStatusButt.UseVisualStyleBackColor = false;
            this.OrderStatusButt.Click += new System.EventHandler(this.OrderStatusButt_Click);
            // 
            // AddButt
            // 
            this.AddButt.BackColor = System.Drawing.Color.DimGray;
            this.AddButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddButt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.AddButt.Location = new System.Drawing.Point(10, 547);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(192, 50);
            this.AddButt.TabIndex = 55;
            this.AddButt.Text = "Добавить";
            this.AddButt.UseVisualStyleBackColor = false;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // PageLabel
            // 
            this.PageLabel.AutoSize = true;
            this.PageLabel.BackColor = System.Drawing.Color.Black;
            this.PageLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.PageLabel.Location = new System.Drawing.Point(991, 21);
            this.PageLabel.Name = "PageLabel";
            this.PageLabel.Size = new System.Drawing.Size(88, 13);
            this.PageLabel.TabIndex = 64;
            this.PageLabel.Text = "Страница 1 из 3";
            // 
            // PrevPageButt
            // 
            this.PrevPageButt.BackColor = System.Drawing.Color.Black;
            this.PrevPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrevPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.PrevPageButt.Location = new System.Drawing.Point(91, 10);
            this.PrevPageButt.Name = "PrevPageButt";
            this.PrevPageButt.Size = new System.Drawing.Size(92, 35);
            this.PrevPageButt.TabIndex = 63;
            this.PrevPageButt.Text = "Предыдущая";
            this.PrevPageButt.UseVisualStyleBackColor = false;
            this.PrevPageButt.Click += new System.EventHandler(this.PrevPageButt_Click);
            // 
            // NextPageButt
            // 
            this.NextPageButt.BackColor = System.Drawing.Color.Black;
            this.NextPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NextPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.NextPageButt.Location = new System.Drawing.Point(7, 10);
            this.NextPageButt.Name = "NextPageButt";
            this.NextPageButt.Size = new System.Drawing.Size(78, 35);
            this.NextPageButt.TabIndex = 62;
            this.NextPageButt.Text = "Следующая";
            this.NextPageButt.UseVisualStyleBackColor = false;
            this.NextPageButt.Click += new System.EventHandler(this.NextPageButt_Click);
            // 
            // DelButt
            // 
            this.DelButt.BackColor = System.Drawing.Color.DimGray;
            this.DelButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DelButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelButt.ForeColor = System.Drawing.Color.Red;
            this.DelButt.Location = new System.Drawing.Point(208, 547);
            this.DelButt.Name = "DelButt";
            this.DelButt.Size = new System.Drawing.Size(192, 50);
            this.DelButt.TabIndex = 65;
            this.DelButt.Text = "Удалить";
            this.DelButt.UseVisualStyleBackColor = false;
            this.DelButt.Click += new System.EventHandler(this.DelButt_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(687, 454);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 13);
            this.label5.TabIndex = 45;
            this.label5.Text = "Скидка";
            // 
            // SaletextBox
            // 
            this.SaletextBox.Enabled = false;
            this.SaletextBox.Location = new System.Drawing.Point(685, 471);
            this.SaletextBox.MaxLength = 25;
            this.SaletextBox.Name = "SaletextBox";
            this.SaletextBox.ReadOnly = true;
            this.SaletextBox.Size = new System.Drawing.Size(200, 20);
            this.SaletextBox.TabIndex = 47;
            this.SaletextBox.TextChanged += new System.EventHandler(this.SaletextBox_TextChanged);
            // 
            // SortcomboBox
            // 
            this.SortcomboBox.FormattingEnabled = true;
            this.SortcomboBox.Location = new System.Drawing.Point(405, 55);
            this.SortcomboBox.Name = "SortcomboBox";
            this.SortcomboBox.Size = new System.Drawing.Size(173, 21);
            this.SortcomboBox.TabIndex = 71;
            this.SortcomboBox.SelectedIndexChanged += new System.EventHandler(this.SortcomboBox_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(337, 59);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 13);
            this.label11.TabIndex = 70;
            this.label11.Text = "Сортировка";
            // 
            // SearchtextBox
            // 
            this.SearchtextBox.Location = new System.Drawing.Point(55, 56);
            this.SearchtextBox.MaxLength = 50;
            this.SearchtextBox.Name = "SearchtextBox";
            this.SearchtextBox.Size = new System.Drawing.Size(199, 20);
            this.SearchtextBox.TabIndex = 69;
            this.SearchtextBox.TextChanged += new System.EventHandler(this.Searchtextbox_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(10, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(39, 13);
            this.label8.TabIndex = 68;
            this.label8.Text = "Поиск";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(864, 60);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 67;
            this.label9.Text = "Фильтр";
            // 
            // FiltercomboBox
            // 
            this.FiltercomboBox.FormattingEnabled = true;
            this.FiltercomboBox.Location = new System.Drawing.Point(911, 56);
            this.FiltercomboBox.Name = "FiltercomboBox";
            this.FiltercomboBox.Size = new System.Drawing.Size(173, 21);
            this.FiltercomboBox.TabIndex = 66;
            this.FiltercomboBox.SelectedIndexChanged += new System.EventHandler(this.FiltercomboBox_SelectedIndexChanged);
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1100, 665);
            this.Controls.Add(this.SortcomboBox);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.SearchtextBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.FiltercomboBox);
            this.Controls.Add(this.DelButt);
            this.Controls.Add(this.PageLabel);
            this.Controls.Add(this.PrevPageButt);
            this.Controls.Add(this.NextPageButt);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.OrderStatusButt);
            this.Controls.Add(this.PrintCheckbutt);
            this.Controls.Add(this.OrderItembutt);
            this.Controls.Add(this.FirstPricetextBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.PriceWithSaletextBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.SaletextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.StatuscomboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OrderdateTimePicker2);
            this.Controls.Add(this.DeliverydateTimePicker1);
            this.Controls.Add(this.ClientcomboBox);
            this.Controls.Add(this.UsercomboBox);
            this.Controls.Add(this.ExitButt);
            this.Controls.Add(this.SaveButt);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.prodlabl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "OrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Заказы";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox UsercomboBox;
        private System.Windows.Forms.Button ExitButt;
        private System.Windows.Forms.Button SaveButt;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label prodlabl;
        private System.Windows.Forms.ComboBox ClientcomboBox;
        private System.Windows.Forms.DateTimePicker DeliverydateTimePicker1;
        private System.Windows.Forms.DateTimePicker OrderdateTimePicker2;
        private System.Windows.Forms.ComboBox StatuscomboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox PriceWithSaletextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox FirstPricetextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button OrderItembutt;
        private System.Windows.Forms.Button PrintCheckbutt;
        private System.Windows.Forms.Button OrderStatusButt;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label PageLabel;
        private System.Windows.Forms.Button PrevPageButt;
        private System.Windows.Forms.Button NextPageButt;
        private System.Windows.Forms.Button DelButt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox SaletextBox;
        private System.Windows.Forms.ComboBox SortcomboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox SearchtextBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox FiltercomboBox;
    }
}