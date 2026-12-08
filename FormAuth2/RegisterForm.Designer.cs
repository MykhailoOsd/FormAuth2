namespace FormAuth2
{
    partial class RegisterForm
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
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            txtPassword2 = new TextBox();
            chkRobot = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblTitle = new Label();
            lblName1 = new Label();
            lblPassword1 = new Label();
            lblPassword2 = new Label();
            SuspendLayout();
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(60, 125);
            txtLogin.Margin = new Padding(4);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(280, 34);
            txtLogin.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(60, 200);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 34);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword2
            // 
            txtPassword2.Location = new Point(60, 275);
            txtPassword2.Margin = new Padding(4);
            txtPassword2.Name = "txtPassword2";
            txtPassword2.Size = new Size(280, 34);
            txtPassword2.TabIndex = 2;
            txtPassword2.UseSystemPasswordChar = true;
            // 
            // chkRobot
            // 
            chkRobot.AutoSize = true;
            chkRobot.BackColor = Color.Transparent;
            chkRobot.Cursor = Cursors.Hand;
            chkRobot.ForeColor = Color.DimGray;
            chkRobot.Location = new Point(60, 330);
            chkRobot.Margin = new Padding(4);
            chkRobot.Name = "chkRobot";
            chkRobot.Size = new Size(134, 32);
            chkRobot.TabIndex = 3;
            chkRobot.Text = "\tЯ не робот";
            chkRobot.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.RoyalBlue;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(210, 395);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 45);
            btnSave.TabIndex = 4;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gainsboro;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.DimGray;
            btnCancel.Location = new Point(60, 395);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 45);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.RoyalBlue;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(398, 80);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Реєстрація";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName1
            // 
            lblName1.AutoSize = true;
            lblName1.BackColor = Color.Transparent;
            lblName1.ForeColor = Color.DimGray;
            lblName1.Location = new Point(60, 100);
            lblName1.Name = "lblName1";
            lblName1.Size = new Size(166, 28);
            lblName1.TabIndex = 7;
            lblName1.Text = "Ім’я користувача";
            // 
            // lblPassword1
            // 
            lblPassword1.AutoSize = true;
            lblPassword1.BackColor = Color.Transparent;
            lblPassword1.ForeColor = Color.DimGray;
            lblPassword1.Location = new Point(60, 175);
            lblPassword1.Name = "lblPassword1";
            lblPassword1.Size = new Size(81, 28);
            lblPassword1.TabIndex = 8;
            lblPassword1.Text = "Пароль";
            // 
            // lblPassword2
            // 
            lblPassword2.AutoSize = true;
            lblPassword2.BackColor = Color.Transparent;
            lblPassword2.ForeColor = Color.DimGray;
            lblPassword2.Location = new Point(60, 250);
            lblPassword2.Name = "lblPassword2";
            lblPassword2.Size = new Size(189, 28);
            lblPassword2.TabIndex = 9;
            lblPassword2.Text = "Підтвердіть пароль";
            // 
            // RegisterForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            CancelButton = btnCancel;
            ClientSize = new Size(398, 472);
            Controls.Add(lblPassword2);
            Controls.Add(lblPassword1);
            Controls.Add(lblName1);
            Controls.Add(lblTitle);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkRobot);
            Controls.Add(txtPassword2);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Реєстрація";
            Load += this.RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtPassword2;
        private CheckBox chkRobot;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblName1;
        private Label lblPassword1;
        private Label lblPassword2;
    }
}