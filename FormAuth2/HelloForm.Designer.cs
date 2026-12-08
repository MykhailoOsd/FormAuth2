namespace FormAuth2
{
    partial class HelloForm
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
            lblHello = new Label();
            SuspendLayout();
            // 
            // lblHello
            // 
            lblHello.BackColor = Color.Transparent;
            lblHello.Dock = DockStyle.Fill;
            lblHello.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblHello.ForeColor = Color.RoyalBlue;
            lblHello.Location = new Point(0, 0);
            lblHello.Margin = new Padding(4, 0, 4, 0);
            lblHello.Name = "lblHello";
            lblHello.Size = new Size(498, 292);
            lblHello.TabIndex = 0;
            lblHello.Text = "Привіт";
            lblHello.TextAlign = ContentAlignment.MiddleCenter;
            lblHello.Click += lblHello_Click;
            // 
            // HelloForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(498, 292);
            Controls.Add(lblHello);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HelloForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Привіт!";
            ResumeLayout(false);
        }

        #endregion

        private Label lblHello;
    }
}