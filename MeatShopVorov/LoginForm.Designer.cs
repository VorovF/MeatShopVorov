
namespace MeatShopVorov
{
    partial class LoginForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.ExitButton = new System.Windows.Forms.Button();
            this.LogButton = new System.Windows.Forms.Button();
            this.PassBox = new System.Windows.Forms.TextBox();
            this.LogLabel = new System.Windows.Forms.Label();
            this.PasswdLabel = new System.Windows.Forms.Label();
            this.CapchaBox = new System.Windows.Forms.TextBox();
            this.CapchaLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CapchaPictureBox = new System.Windows.Forms.PictureBox();
            this.LoginComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.CapchaPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.DimGray;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButton.ForeColor = System.Drawing.Color.Red;
            this.ExitButton.Location = new System.Drawing.Point(12, 418);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(271, 39);
            this.ExitButton.TabIndex = 1;
            this.ExitButton.Text = "Выйти";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // LogButton
            // 
            this.LogButton.BackColor = System.Drawing.Color.DimGray;
            this.LogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LogButton.ForeColor = System.Drawing.Color.Lime;
            this.LogButton.Location = new System.Drawing.Point(12, 366);
            this.LogButton.Name = "LogButton";
            this.LogButton.Size = new System.Drawing.Size(271, 39);
            this.LogButton.TabIndex = 2;
            this.LogButton.Text = "Войти";
            this.LogButton.UseVisualStyleBackColor = false;
            this.LogButton.Click += new System.EventHandler(this.LogButton_Click);
            // 
            // PassBox
            // 
            this.PassBox.Location = new System.Drawing.Point(12, 111);
            this.PassBox.Name = "PassBox";
            this.PassBox.Size = new System.Drawing.Size(271, 20);
            this.PassBox.TabIndex = 4;
            this.PassBox.UseSystemPasswordChar = true;
            // 
            // LogLabel
            // 
            this.LogLabel.AutoSize = true;
            this.LogLabel.ForeColor = System.Drawing.Color.White;
            this.LogLabel.Location = new System.Drawing.Point(15, 48);
            this.LogLabel.Name = "LogLabel";
            this.LogLabel.Size = new System.Drawing.Size(38, 13);
            this.LogLabel.TabIndex = 5;
            this.LogLabel.Text = "Логин";
            // 
            // PasswdLabel
            // 
            this.PasswdLabel.AutoSize = true;
            this.PasswdLabel.ForeColor = System.Drawing.Color.White;
            this.PasswdLabel.Location = new System.Drawing.Point(15, 93);
            this.PasswdLabel.Name = "PasswdLabel";
            this.PasswdLabel.Size = new System.Drawing.Size(45, 13);
            this.PasswdLabel.TabIndex = 6;
            this.PasswdLabel.Text = "Пароль";
            // 
            // CapchaBox
            // 
            this.CapchaBox.Location = new System.Drawing.Point(12, 250);
            this.CapchaBox.Name = "CapchaBox";
            this.CapchaBox.Size = new System.Drawing.Size(271, 20);
            this.CapchaBox.TabIndex = 7;
            this.CapchaBox.TextChanged += new System.EventHandler(this.CapchaBox_TextChanged);
            // 
            // CapchaLabel
            // 
            this.CapchaLabel.AutoSize = true;
            this.CapchaLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CapchaLabel.ForeColor = System.Drawing.Color.White;
            this.CapchaLabel.Location = new System.Drawing.Point(76, 163);
            this.CapchaLabel.Name = "CapchaLabel";
            this.CapchaLabel.Size = new System.Drawing.Size(142, 24);
            this.CapchaLabel.TabIndex = 9;
            this.CapchaLabel.Text = "Введите капчу";
            this.CapchaLabel.Click += new System.EventHandler(this.CapchaLabel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(23, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(252, 24);
            this.label1.TabIndex = 10;
            this.label1.Text = "Введите логин и пароль";
            // 
            // CapchaPictureBox
            // 
            this.CapchaPictureBox.Location = new System.Drawing.Point(12, 194);
            this.CapchaPictureBox.Name = "CapchaPictureBox";
            this.CapchaPictureBox.Size = new System.Drawing.Size(271, 50);
            this.CapchaPictureBox.TabIndex = 8;
            this.CapchaPictureBox.TabStop = false;
            this.CapchaPictureBox.Click += new System.EventHandler(this.CapchaPictureBox_Click);
            // 
            // LoginComboBox
            // 
            this.LoginComboBox.FormattingEnabled = true;
            this.LoginComboBox.Location = new System.Drawing.Point(12, 69);
            this.LoginComboBox.Name = "LoginComboBox";
            this.LoginComboBox.Size = new System.Drawing.Size(271, 21);
            this.LoginComboBox.TabIndex = 11;
            this.LoginComboBox.SelectedIndexChanged += new System.EventHandler(this.LoginComboBox_SelectedIndexChanged);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(295, 464);
            this.Controls.Add(this.LoginComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CapchaLabel);
            this.Controls.Add(this.CapchaPictureBox);
            this.Controls.Add(this.CapchaBox);
            this.Controls.Add(this.PasswdLabel);
            this.Controls.Add(this.LogLabel);
            this.Controls.Add(this.PassBox);
            this.Controls.Add(this.LogButton);
            this.Controls.Add(this.ExitButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HumaMeat\'a";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CapchaPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Button LogButton;
        private System.Windows.Forms.TextBox PassBox;
        private System.Windows.Forms.Label LogLabel;
        private System.Windows.Forms.Label PasswdLabel;
        private System.Windows.Forms.TextBox CapchaBox;
        private System.Windows.Forms.PictureBox CapchaPictureBox;
        private System.Windows.Forms.Label CapchaLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox LoginComboBox;
    }
}

