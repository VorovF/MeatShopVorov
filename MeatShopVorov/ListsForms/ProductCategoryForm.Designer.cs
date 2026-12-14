
namespace MeatShopVorov
{
    partial class ProductCategoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductCategoryForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.SaveButt = new System.Windows.Forms.Button();
            this.ExitButt = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.DelButt = new System.Windows.Forms.Button();
            this.AddButt = new System.Windows.Forms.Button();
            this.PageLabel = new System.Windows.Forms.Label();
            this.PrevPageButt = new System.Windows.Forms.Button();
            this.NextPageButt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(867, 260);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // SaveButt
            // 
            this.SaveButt.BackColor = System.Drawing.Color.DimGray;
            this.SaveButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SaveButt.ForeColor = System.Drawing.Color.Lime;
            this.SaveButt.Location = new System.Drawing.Point(12, 356);
            this.SaveButt.Name = "SaveButt";
            this.SaveButt.Size = new System.Drawing.Size(207, 50);
            this.SaveButt.TabIndex = 1;
            this.SaveButt.Text = "Сохранить";
            this.SaveButt.UseVisualStyleBackColor = false;
            this.SaveButt.Click += new System.EventHandler(this.SaveButt_Click);
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.Red;
            this.ExitButt.Location = new System.Drawing.Point(647, 356);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(207, 50);
            this.ExitButt.TabIndex = 2;
            this.ExitButt.Text = "Выйти";
            this.ExitButt.UseVisualStyleBackColor = false;
            this.ExitButt.Click += new System.EventHandler(this.ExitButt_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 326);
            this.textBox1.MaxLength = 25;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(840, 20);
            this.textBox1.TabIndex = 3;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // DelButt
            // 
            this.DelButt.BackColor = System.Drawing.Color.DimGray;
            this.DelButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DelButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelButt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.DelButt.Location = new System.Drawing.Point(434, 356);
            this.DelButt.Name = "DelButt";
            this.DelButt.Size = new System.Drawing.Size(207, 50);
            this.DelButt.TabIndex = 4;
            this.DelButt.Text = "Удалить";
            this.DelButt.UseVisualStyleBackColor = false;
            this.DelButt.Click += new System.EventHandler(this.DelButt_Click);
            // 
            // AddButt
            // 
            this.AddButt.BackColor = System.Drawing.Color.DimGray;
            this.AddButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddButt.ForeColor = System.Drawing.Color.Navy;
            this.AddButt.Location = new System.Drawing.Point(225, 356);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(207, 50);
            this.AddButt.TabIndex = 5;
            this.AddButt.Text = "Добавить";
            this.AddButt.UseVisualStyleBackColor = false;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // PageLabel
            // 
            this.PageLabel.AutoSize = true;
            this.PageLabel.BackColor = System.Drawing.Color.Black;
            this.PageLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.PageLabel.Location = new System.Drawing.Point(754, 20);
            this.PageLabel.Name = "PageLabel";
            this.PageLabel.Size = new System.Drawing.Size(88, 13);
            this.PageLabel.TabIndex = 73;
            this.PageLabel.Text = "Страница 1 из 3";
            // 
            // PrevPageButt
            // 
            this.PrevPageButt.BackColor = System.Drawing.Color.Black;
            this.PrevPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrevPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.PrevPageButt.Location = new System.Drawing.Point(96, 9);
            this.PrevPageButt.Name = "PrevPageButt";
            this.PrevPageButt.Size = new System.Drawing.Size(92, 35);
            this.PrevPageButt.TabIndex = 72;
            this.PrevPageButt.Text = "Предыдущая";
            this.PrevPageButt.UseVisualStyleBackColor = false;
            this.PrevPageButt.Click += new System.EventHandler(this.PrevPageButt_Click);
            // 
            // NextPageButt
            // 
            this.NextPageButt.BackColor = System.Drawing.Color.Black;
            this.NextPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NextPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.NextPageButt.Location = new System.Drawing.Point(12, 9);
            this.NextPageButt.Name = "NextPageButt";
            this.NextPageButt.Size = new System.Drawing.Size(78, 35);
            this.NextPageButt.TabIndex = 71;
            this.NextPageButt.Text = "Следующая";
            this.NextPageButt.UseVisualStyleBackColor = false;
            this.NextPageButt.Click += new System.EventHandler(this.NextPageButt_Click);
            // 
            // ProductCategoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(864, 414);
            this.Controls.Add(this.PageLabel);
            this.Controls.Add(this.PrevPageButt);
            this.Controls.Add(this.NextPageButt);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.DelButt);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.ExitButt);
            this.Controls.Add(this.SaveButt);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ProductCategoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Категории Продуктов";
            this.Load += new System.EventHandler(this.ProductCategoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button SaveButt;
        private System.Windows.Forms.Button ExitButt;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button DelButt;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label PageLabel;
        private System.Windows.Forms.Button PrevPageButt;
        private System.Windows.Forms.Button NextPageButt;
    }
}