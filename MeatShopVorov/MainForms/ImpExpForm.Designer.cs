
namespace MeatShopVorov
{
    partial class ImpExpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImpExpForm));
            this.Importbutton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ChooseTablecomboBox = new System.Windows.Forms.ComboBox();
            this.SelectFormatcomboBox = new System.Windows.Forms.ComboBox();
            this.Exportbutton = new System.Windows.Forms.Button();
            this.ExitButt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Importbutton
            // 
            this.Importbutton.BackColor = System.Drawing.Color.DimGray;
            this.Importbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Importbutton.Location = new System.Drawing.Point(5, 68);
            this.Importbutton.Name = "Importbutton";
            this.Importbutton.Size = new System.Drawing.Size(164, 47);
            this.Importbutton.TabIndex = 2;
            this.Importbutton.Text = "Импорт Данных";
            this.Importbutton.UseVisualStyleBackColor = false;
            this.Importbutton.Click += new System.EventHandler(this.Importbutton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(79, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Выберите таблицу";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(337, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Укажите формат";
            // 
            // ChooseTablecomboBox
            // 
            this.ChooseTablecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ChooseTablecomboBox.FormattingEnabled = true;
            this.ChooseTablecomboBox.Location = new System.Drawing.Point(15, 33);
            this.ChooseTablecomboBox.Name = "ChooseTablecomboBox";
            this.ChooseTablecomboBox.Size = new System.Drawing.Size(230, 21);
            this.ChooseTablecomboBox.TabIndex = 29;
            this.ChooseTablecomboBox.SelectedIndexChanged += new System.EventHandler(this.ChooseTablecomboBox_SelectedIndexChanged);
            // 
            // SelectFormatcomboBox
            // 
            this.SelectFormatcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SelectFormatcomboBox.FormattingEnabled = true;
            this.SelectFormatcomboBox.Location = new System.Drawing.Point(271, 33);
            this.SelectFormatcomboBox.Name = "SelectFormatcomboBox";
            this.SelectFormatcomboBox.Size = new System.Drawing.Size(227, 21);
            this.SelectFormatcomboBox.TabIndex = 30;
            this.SelectFormatcomboBox.SelectedIndexChanged += new System.EventHandler(this.SelectFormatcomboBox_SelectedIndexChanged);
            // 
            // Exportbutton
            // 
            this.Exportbutton.BackColor = System.Drawing.Color.DimGray;
            this.Exportbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Exportbutton.Location = new System.Drawing.Point(345, 68);
            this.Exportbutton.Name = "Exportbutton";
            this.Exportbutton.Size = new System.Drawing.Size(161, 47);
            this.Exportbutton.TabIndex = 31;
            this.Exportbutton.Text = "Экспорт Данных";
            this.Exportbutton.UseVisualStyleBackColor = false;
            this.Exportbutton.Click += new System.EventHandler(this.Exportbutton_Click);
            // 
            // ExitButt
            // 
            this.ExitButt.BackColor = System.Drawing.Color.DimGray;
            this.ExitButt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButt.ForeColor = System.Drawing.Color.Red;
            this.ExitButt.Location = new System.Drawing.Point(155, 144);
            this.ExitButt.Name = "ExitButt";
            this.ExitButt.Size = new System.Drawing.Size(202, 43);
            this.ExitButt.TabIndex = 33;
            this.ExitButt.Text = "Выйти";
            this.ExitButt.UseVisualStyleBackColor = false;
            this.ExitButt.Click += new System.EventHandler(this.ExitButt_Click);
            // 
            // ImpExpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(510, 199);
            this.Controls.Add(this.ExitButt);
            this.Controls.Add(this.Exportbutton);
            this.Controls.Add(this.SelectFormatcomboBox);
            this.Controls.Add(this.ChooseTablecomboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Importbutton);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ImpExpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спец Возможности";
            this.Load += new System.EventHandler(this.ImpExpForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Importbutton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ChooseTablecomboBox;
        private System.Windows.Forms.ComboBox SelectFormatcomboBox;
        private System.Windows.Forms.Button Exportbutton;
        private System.Windows.Forms.Button ExitButt;
    }
}