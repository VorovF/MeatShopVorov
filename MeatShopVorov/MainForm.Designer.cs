
namespace MeatShopVorov
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ExitButt = new System.Windows.Forms.Button();
            this.MainLabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ListsButt = new System.Windows.Forms.Button();
            this.UsersButt = new System.Windows.Forms.Button();
            this.ClientButt = new System.Windows.Forms.Button();
            this.OrderButt = new System.Windows.Forms.Button();
            this.SpecButt = new System.Windows.Forms.Button();
            this.ProductButt = new System.Windows.Forms.Button();
            this.CreateReportButt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.White;
            this.ExitButt.Location = new System.Drawing.Point(341, 325);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(132, 45);
            this.ExitButt.TabIndex = 0;
            this.ExitButt.Text = "Выйти";
            this.ExitButt.UseVisualStyleBackColor = false;
            this.ExitButt.Click += new System.EventHandler(this.ExitButt_Click);
            // 
            // MainLabel
            // 
            this.MainLabel.AutoSize = true;
            this.MainLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MainLabel.ForeColor = System.Drawing.Color.White;
            this.MainLabel.Location = new System.Drawing.Point(257, 17);
            this.MainLabel.Name = "MainLabel";
            this.MainLabel.Size = new System.Drawing.Size(158, 24);
            this.MainLabel.TabIndex = 2;
            this.MainLabel.Text = "Учет Магазина";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::MeatShopVorov.Properties.Resources.Logo_NOPhone;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(198, 44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(275, 275);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // ListsButt
            // 
            this.ListsButt.BackColor = System.Drawing.Color.DimGray;
            this.ListsButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ListsButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ListsButt.ForeColor = System.Drawing.Color.White;
            this.ListsButt.Location = new System.Drawing.Point(12, 61);
            this.ListsButt.Name = "ListsButt";
            this.ListsButt.Size = new System.Drawing.Size(180, 45);
            this.ListsButt.TabIndex = 3;
            this.ListsButt.Text = "Справочники";
            this.ListsButt.UseVisualStyleBackColor = false;
            this.ListsButt.Click += new System.EventHandler(this.ListsButt_Click);
            // 
            // UsersButt
            // 
            this.UsersButt.BackColor = System.Drawing.Color.DimGray;
            this.UsersButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UsersButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.UsersButt.ForeColor = System.Drawing.Color.White;
            this.UsersButt.Location = new System.Drawing.Point(12, 112);
            this.UsersButt.Name = "UsersButt";
            this.UsersButt.Size = new System.Drawing.Size(180, 45);
            this.UsersButt.TabIndex = 8;
            this.UsersButt.Text = "Пользователи";
            this.UsersButt.UseVisualStyleBackColor = false;
            this.UsersButt.Click += new System.EventHandler(this.UsersButt_Click);
            // 
            // ClientButt
            // 
            this.ClientButt.BackColor = System.Drawing.Color.DimGray;
            this.ClientButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClientButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClientButt.ForeColor = System.Drawing.Color.White;
            this.ClientButt.Location = new System.Drawing.Point(12, 215);
            this.ClientButt.Name = "ClientButt";
            this.ClientButt.Size = new System.Drawing.Size(180, 45);
            this.ClientButt.TabIndex = 10;
            this.ClientButt.Text = "Клиенты";
            this.ClientButt.UseVisualStyleBackColor = false;
            this.ClientButt.Click += new System.EventHandler(this.ClientButt_Click);
            // 
            // OrderButt
            // 
            this.OrderButt.BackColor = System.Drawing.Color.DimGray;
            this.OrderButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OrderButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OrderButt.ForeColor = System.Drawing.Color.White;
            this.OrderButt.Location = new System.Drawing.Point(12, 164);
            this.OrderButt.Name = "OrderButt";
            this.OrderButt.Size = new System.Drawing.Size(180, 45);
            this.OrderButt.TabIndex = 9;
            this.OrderButt.Text = "Заказы";
            this.OrderButt.UseVisualStyleBackColor = false;
            this.OrderButt.Click += new System.EventHandler(this.Order_Click);
            // 
            // SpecButt
            // 
            this.SpecButt.BackColor = System.Drawing.Color.DimGray;
            this.SpecButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SpecButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SpecButt.ForeColor = System.Drawing.Color.White;
            this.SpecButt.Location = new System.Drawing.Point(12, 266);
            this.SpecButt.Name = "SpecButt";
            this.SpecButt.Size = new System.Drawing.Size(180, 44);
            this.SpecButt.TabIndex = 11;
            this.SpecButt.Text = "Спец возможности";
            this.SpecButt.UseVisualStyleBackColor = false;
            this.SpecButt.Click += new System.EventHandler(this.SpecButt_Click);
            // 
            // ProductButt
            // 
            this.ProductButt.BackColor = System.Drawing.Color.DimGray;
            this.ProductButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ProductButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProductButt.ForeColor = System.Drawing.Color.White;
            this.ProductButt.Location = new System.Drawing.Point(12, 316);
            this.ProductButt.Name = "ProductButt";
            this.ProductButt.Size = new System.Drawing.Size(180, 45);
            this.ProductButt.TabIndex = 12;
            this.ProductButt.Text = "Продукты";
            this.ProductButt.UseVisualStyleBackColor = false;
            this.ProductButt.Click += new System.EventHandler(this.ProductButt_Click);
            // 
            // CreateReportButt
            // 
            this.CreateReportButt.BackColor = System.Drawing.Color.DimGray;
            this.CreateReportButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CreateReportButt.Location = new System.Drawing.Point(198, 323);
            this.CreateReportButt.Name = "CreateReportButt";
            this.CreateReportButt.Size = new System.Drawing.Size(106, 47);
            this.CreateReportButt.TabIndex = 33;
            this.CreateReportButt.Text = "Создание отчета";
            this.CreateReportButt.UseVisualStyleBackColor = false;
            this.CreateReportButt.Click += new System.EventHandler(this.CreateReportButt_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(485, 374);
            this.Controls.Add(this.CreateReportButt);
            this.Controls.Add(this.ProductButt);
            this.Controls.Add(this.SpecButt);
            this.Controls.Add(this.ClientButt);
            this.Controls.Add(this.OrderButt);
            this.Controls.Add(this.UsersButt);
            this.Controls.Add(this.ListsButt);
            this.Controls.Add(this.MainLabel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ExitButt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню / HumaMeat\'a";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButt;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label MainLabel;
        private System.Windows.Forms.Button ListsButt;
        private System.Windows.Forms.Button UsersButt;
        private System.Windows.Forms.Button ClientButt;
        private System.Windows.Forms.Button OrderButt;
        private System.Windows.Forms.Button SpecButt;
        private System.Windows.Forms.Button ProductButt;
        private System.Windows.Forms.Button CreateReportButt;
    }
}