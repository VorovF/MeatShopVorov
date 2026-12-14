
namespace MeatShopVorov
{
    partial class OrderItemForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderItemForm));
            this.ExitButt = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ProductcomboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Addbutt = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.PricetextBox = new System.Windows.Forms.TextBox();
            this.QuantitytextBox = new System.Windows.Forms.TextBox();
            this.SaveButt = new System.Windows.Forms.Button();
            this.DelButt = new System.Windows.Forms.Button();
            this.NextPageButt = new System.Windows.Forms.Button();
            this.PrevPageButt = new System.Windows.Forms.Button();
            this.PageLabel = new System.Windows.Forms.Label();
            this.GroupBoxProuduct = new System.Windows.Forms.GroupBox();
            this.DiscountLabel = new System.Windows.Forms.Label();
            this.PriceLabel = new System.Windows.Forms.Label();
            this.ManufacturerLabel = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.DescLabel = new System.Windows.Forms.Label();
            this.picImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.GroupBoxProuduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            this.SuspendLayout();
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.Red;
            this.ExitButt.Location = new System.Drawing.Point(654, 388);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(215, 55);
            this.ExitButt.TabIndex = 39;
            this.ExitButt.Text = "Выйти";
            this.ExitButt.UseVisualStyleBackColor = false;
            this.ExitButt.Click += new System.EventHandler(this.ExitButt_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Black;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.DarkGray;
            this.dataGridView1.Location = new System.Drawing.Point(0, 53);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(879, 289);
            this.dataGridView1.TabIndex = 40;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // ProductcomboBox
            // 
            this.ProductcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ProductcomboBox.FormattingEnabled = true;
            this.ProductcomboBox.Location = new System.Drawing.Point(71, 361);
            this.ProductcomboBox.Name = "ProductcomboBox";
            this.ProductcomboBox.Size = new System.Drawing.Size(235, 21);
            this.ProductcomboBox.TabIndex = 46;
            this.ProductcomboBox.SelectedIndexChanged += new System.EventHandler(this.ProductcomboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(163, 345);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 45;
            this.label1.Text = "Продукты";
            // 
            // Addbutt
            // 
            this.Addbutt.BackColor = System.Drawing.Color.DimGray;
            this.Addbutt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Addbutt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Addbutt.ForeColor = System.Drawing.Color.Navy;
            this.Addbutt.Location = new System.Drawing.Point(12, 387);
            this.Addbutt.Name = "Addbutt";
            this.Addbutt.Size = new System.Drawing.Size(208, 55);
            this.Addbutt.TabIndex = 47;
            this.Addbutt.Text = "Добавить";
            this.Addbutt.UseVisualStyleBackColor = false;
            this.Addbutt.Click += new System.EventHandler(this.Addbutt_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(672, 345);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 49;
            this.label2.Text = "Цена";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(408, 345);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 51;
            this.label3.Text = "Количество";
            // 
            // PricetextBox
            // 
            this.PricetextBox.Location = new System.Drawing.Point(583, 362);
            this.PricetextBox.MaxLength = 25;
            this.PricetextBox.Name = "PricetextBox";
            this.PricetextBox.Size = new System.Drawing.Size(237, 20);
            this.PricetextBox.TabIndex = 52;
            this.PricetextBox.TextChanged += new System.EventHandler(this.PricetextBox_TextChanged);
            // 
            // QuantitytextBox
            // 
            this.QuantitytextBox.Location = new System.Drawing.Point(329, 361);
            this.QuantitytextBox.MaxLength = 25;
            this.QuantitytextBox.Name = "QuantitytextBox";
            this.QuantitytextBox.Size = new System.Drawing.Size(224, 20);
            this.QuantitytextBox.TabIndex = 53;
            this.QuantitytextBox.TextChanged += new System.EventHandler(this.QuantitytextBox_TextChanged);
            // 
            // SaveButt
            // 
            this.SaveButt.BackColor = System.Drawing.Color.DimGray;
            this.SaveButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SaveButt.ForeColor = System.Drawing.Color.Lime;
            this.SaveButt.Location = new System.Drawing.Point(226, 388);
            this.SaveButt.Name = "SaveButt";
            this.SaveButt.Size = new System.Drawing.Size(208, 55);
            this.SaveButt.TabIndex = 54;
            this.SaveButt.Text = "Сохранить";
            this.SaveButt.UseVisualStyleBackColor = false;
            this.SaveButt.Click += new System.EventHandler(this.SaveButt_Click);
            // 
            // DelButt
            // 
            this.DelButt.BackColor = System.Drawing.Color.DimGray;
            this.DelButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DelButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelButt.ForeColor = System.Drawing.Color.MintCream;
            this.DelButt.Location = new System.Drawing.Point(440, 388);
            this.DelButt.Name = "DelButt";
            this.DelButt.Size = new System.Drawing.Size(208, 55);
            this.DelButt.TabIndex = 55;
            this.DelButt.Text = "Удалить";
            this.DelButt.UseVisualStyleBackColor = false;
            this.DelButt.Click += new System.EventHandler(this.Delbutt_Click);
            // 
            // NextPageButt
            // 
            this.NextPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NextPageButt.ForeColor = System.Drawing.Color.White;
            this.NextPageButt.Location = new System.Drawing.Point(12, 12);
            this.NextPageButt.Name = "NextPageButt";
            this.NextPageButt.Size = new System.Drawing.Size(78, 35);
            this.NextPageButt.TabIndex = 56;
            this.NextPageButt.Text = "Следующая";
            this.NextPageButt.UseVisualStyleBackColor = true;
            this.NextPageButt.Click += new System.EventHandler(this.NextPageButt_Click);
            // 
            // PrevPageButt
            // 
            this.PrevPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrevPageButt.ForeColor = System.Drawing.Color.White;
            this.PrevPageButt.Location = new System.Drawing.Point(96, 12);
            this.PrevPageButt.Name = "PrevPageButt";
            this.PrevPageButt.Size = new System.Drawing.Size(92, 35);
            this.PrevPageButt.TabIndex = 57;
            this.PrevPageButt.Text = "Предыдущая";
            this.PrevPageButt.UseVisualStyleBackColor = true;
            this.PrevPageButt.Click += new System.EventHandler(this.PrevPageButt_Click);
            // 
            // PageLabel
            // 
            this.PageLabel.AutoSize = true;
            this.PageLabel.BackColor = System.Drawing.Color.Black;
            this.PageLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.PageLabel.Location = new System.Drawing.Point(753, 23);
            this.PageLabel.Name = "PageLabel";
            this.PageLabel.Size = new System.Drawing.Size(88, 13);
            this.PageLabel.TabIndex = 58;
            this.PageLabel.Text = "Страница 1 из 3";
            // 
            // GroupBoxProuduct
            // 
            this.GroupBoxProuduct.Controls.Add(this.DiscountLabel);
            this.GroupBoxProuduct.Controls.Add(this.PriceLabel);
            this.GroupBoxProuduct.Controls.Add(this.ManufacturerLabel);
            this.GroupBoxProuduct.Controls.Add(this.NameLabel);
            this.GroupBoxProuduct.Controls.Add(this.DescLabel);
            this.GroupBoxProuduct.Controls.Add(this.picImage);
            this.GroupBoxProuduct.Location = new System.Drawing.Point(0, 186);
            this.GroupBoxProuduct.Name = "GroupBoxProuduct";
            this.GroupBoxProuduct.Size = new System.Drawing.Size(879, 156);
            this.GroupBoxProuduct.TabIndex = 59;
            this.GroupBoxProuduct.TabStop = false;
            this.GroupBoxProuduct.Text = "Выбранный товар";
            // 
            // DiscountLabel
            // 
            this.DiscountLabel.AutoSize = true;
            this.DiscountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.DiscountLabel.Location = new System.Drawing.Point(491, 31);
            this.DiscountLabel.Name = "DiscountLabel";
            this.DiscountLabel.Size = new System.Drawing.Size(83, 24);
            this.DiscountLabel.TabIndex = 11;
            this.DiscountLabel.Text = "Discount";
            // 
            // PriceLabel
            // 
            this.PriceLabel.AutoSize = true;
            this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.PriceLabel.Location = new System.Drawing.Point(173, 103);
            this.PriceLabel.Name = "PriceLabel";
            this.PriceLabel.Size = new System.Drawing.Size(53, 24);
            this.PriceLabel.TabIndex = 10;
            this.PriceLabel.Text = "Price";
            // 
            // ManufacturerLabel
            // 
            this.ManufacturerLabel.AutoSize = true;
            this.ManufacturerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.ManufacturerLabel.Location = new System.Drawing.Point(173, 79);
            this.ManufacturerLabel.Name = "ManufacturerLabel";
            this.ManufacturerLabel.Size = new System.Drawing.Size(86, 24);
            this.ManufacturerLabel.TabIndex = 9;
            this.ManufacturerLabel.Text = "Manufact";
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.NameLabel.Location = new System.Drawing.Point(173, 31);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(61, 24);
            this.NameLabel.TabIndex = 8;
            this.NameLabel.Text = "Name";
            // 
            // DescLabel
            // 
            this.DescLabel.AutoSize = true;
            this.DescLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.DescLabel.Location = new System.Drawing.Point(173, 55);
            this.DescLabel.Name = "DescLabel";
            this.DescLabel.Size = new System.Drawing.Size(53, 24);
            this.DescLabel.TabIndex = 7;
            this.DescLabel.Text = "Desc";
            // 
            // picImage
            // 
            this.picImage.Location = new System.Drawing.Point(19, 19);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(120, 120);
            this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picImage.TabIndex = 6;
            this.picImage.TabStop = false;
            // 
            // OrderItemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(879, 450);
            this.Controls.Add(this.GroupBoxProuduct);
            this.Controls.Add(this.PageLabel);
            this.Controls.Add(this.PrevPageButt);
            this.Controls.Add(this.NextPageButt);
            this.Controls.Add(this.DelButt);
            this.Controls.Add(this.SaveButt);
            this.Controls.Add(this.QuantitytextBox);
            this.Controls.Add(this.PricetextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Addbutt);
            this.Controls.Add(this.ProductcomboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ExitButt);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "OrderItemForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Состав заказа";
            this.Load += new System.EventHandler(this.OrderItemForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.GroupBoxProuduct.ResumeLayout(false);
            this.GroupBoxProuduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButt;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox ProductcomboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Addbutt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox PricetextBox;
        private System.Windows.Forms.TextBox QuantitytextBox;
        private System.Windows.Forms.Button SaveButt;
        private System.Windows.Forms.Button DelButt;
        private System.Windows.Forms.Button NextPageButt;
        private System.Windows.Forms.Button PrevPageButt;
        private System.Windows.Forms.Label PageLabel;
        private System.Windows.Forms.GroupBox GroupBoxProuduct;
        private System.Windows.Forms.Label DiscountLabel;
        private System.Windows.Forms.Label PriceLabel;
        private System.Windows.Forms.Label ManufacturerLabel;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Label DescLabel;
        private System.Windows.Forms.PictureBox picImage;
    }
}