
namespace MeatShopVorov
{
    partial class SupplierForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SupplierForm));
            this.ExitButt = new System.Windows.Forms.Button();
            this.SaveButt = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.TelephonetextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.NametextBox = new System.Windows.Forms.TextBox();
            this.AddButt = new System.Windows.Forms.Button();
            this.PageLabel = new System.Windows.Forms.Label();
            this.PrevPageButt = new System.Windows.Forms.Button();
            this.NextPageButt = new System.Windows.Forms.Button();
            this.DelButt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.Red;
            this.ExitButt.Location = new System.Drawing.Point(654, 370);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(207, 50);
            this.ExitButt.TabIndex = 23;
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
            this.SaveButt.Location = new System.Drawing.Point(15, 370);
            this.SaveButt.Name = "SaveButt";
            this.SaveButt.Size = new System.Drawing.Size(207, 50);
            this.SaveButt.TabIndex = 22;
            this.SaveButt.Text = "Сохранить";
            this.SaveButt.UseVisualStyleBackColor = false;
            this.SaveButt.Click += new System.EventHandler(this.SaveButt_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 57);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(870, 247);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(655, 317);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 20;
            this.label4.Text = "Телефон";
            // 
            // TelephonetextBox
            // 
            this.TelephonetextBox.Location = new System.Drawing.Point(650, 333);
            this.TelephonetextBox.MaxLength = 25;
            this.TelephonetextBox.Name = "TelephonetextBox";
            this.TelephonetextBox.Size = new System.Drawing.Size(207, 20);
            this.TelephonetextBox.TabIndex = 19;
            this.TelephonetextBox.Text = "+7";
            this.TelephonetextBox.TextChanged += new System.EventHandler(this.TelephonetextBox_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 317);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 18;
            this.label1.Text = "Название";
            // 
            // NametextBox
            // 
            this.NametextBox.Location = new System.Drawing.Point(12, 333);
            this.NametextBox.MaxLength = 25;
            this.NametextBox.Name = "NametextBox";
            this.NametextBox.Size = new System.Drawing.Size(423, 20);
            this.NametextBox.TabIndex = 17;
            this.NametextBox.TextChanged += new System.EventHandler(this.NametextBox_TextChanged);
            // 
            // AddButt
            // 
            this.AddButt.BackColor = System.Drawing.Color.DimGray;
            this.AddButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddButt.ForeColor = System.Drawing.Color.Navy;
            this.AddButt.Location = new System.Drawing.Point(228, 370);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(207, 50);
            this.AddButt.TabIndex = 24;
            this.AddButt.Text = "Добавить";
            this.AddButt.UseVisualStyleBackColor = false;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // PageLabel
            // 
            this.PageLabel.AutoSize = true;
            this.PageLabel.BackColor = System.Drawing.Color.Black;
            this.PageLabel.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.PageLabel.Location = new System.Drawing.Point(761, 27);
            this.PageLabel.Name = "PageLabel";
            this.PageLabel.Size = new System.Drawing.Size(88, 13);
            this.PageLabel.TabIndex = 76;
            this.PageLabel.Text = "Страница 1 из 3";
            // 
            // PrevPageButt
            // 
            this.PrevPageButt.BackColor = System.Drawing.Color.Black;
            this.PrevPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrevPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.PrevPageButt.Location = new System.Drawing.Point(94, 16);
            this.PrevPageButt.Name = "PrevPageButt";
            this.PrevPageButt.Size = new System.Drawing.Size(92, 35);
            this.PrevPageButt.TabIndex = 75;
            this.PrevPageButt.Text = "Предыдущая";
            this.PrevPageButt.UseVisualStyleBackColor = false;
            this.PrevPageButt.Click += new System.EventHandler(this.PrevPageButt_Click);
            // 
            // NextPageButt
            // 
            this.NextPageButt.BackColor = System.Drawing.Color.Black;
            this.NextPageButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NextPageButt.ForeColor = System.Drawing.SystemColors.Control;
            this.NextPageButt.Location = new System.Drawing.Point(10, 16);
            this.NextPageButt.Name = "NextPageButt";
            this.NextPageButt.Size = new System.Drawing.Size(78, 35);
            this.NextPageButt.TabIndex = 74;
            this.NextPageButt.Text = "Следующая";
            this.NextPageButt.UseVisualStyleBackColor = false;
            this.NextPageButt.Click += new System.EventHandler(this.NextPageButt_Click);
            // 
            // DelButt
            // 
            this.DelButt.BackColor = System.Drawing.Color.DimGray;
            this.DelButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DelButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelButt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.DelButt.Location = new System.Drawing.Point(441, 370);
            this.DelButt.Name = "DelButt";
            this.DelButt.Size = new System.Drawing.Size(207, 50);
            this.DelButt.TabIndex = 77;
            this.DelButt.Text = "Удалить";
            this.DelButt.UseVisualStyleBackColor = false;
            this.DelButt.Click += new System.EventHandler(this.DelButt_Click);
            // 
            // SupplierForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(869, 432);
            this.Controls.Add(this.DelButt);
            this.Controls.Add(this.PageLabel);
            this.Controls.Add(this.PrevPageButt);
            this.Controls.Add(this.NextPageButt);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.ExitButt);
            this.Controls.Add(this.SaveButt);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TelephonetextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.NametextBox);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SupplierForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поставщики";
            this.Load += new System.EventHandler(this.SupplierForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButt;
        private System.Windows.Forms.Button SaveButt;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TelephonetextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox NametextBox;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label PageLabel;
        private System.Windows.Forms.Button PrevPageButt;
        private System.Windows.Forms.Button NextPageButt;
        private System.Windows.Forms.Button DelButt;
    }
}