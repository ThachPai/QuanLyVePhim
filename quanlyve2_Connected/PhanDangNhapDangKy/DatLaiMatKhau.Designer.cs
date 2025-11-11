namespace quanlyve2.PhanDangNhapDangKy
{
    partial class DatLaiMatKhau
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
            btnXacNhan = new Button();
            label1 = new Label();
            label2 = new Label();
            txtToken = new TextBox();
            txtMatKhauMoi = new TextBox();
            SuspendLayout();
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(272, 239);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(176, 67);
            btnXacNhan.TabIndex = 0;
            btnXacNhan.Text = "Xác Nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 97);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 1;
            label1.Text = "Nhập Token";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 147);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 2;
            label2.Text = "Nhâp MK mới";
            // 
            // txtToken
            // 
            txtToken.Location = new Point(263, 99);
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(288, 27);
            txtToken.TabIndex = 3;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(263, 147);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(288, 27);
            txtMatKhauMoi.TabIndex = 3;
            // 
            // DatLaiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtToken);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnXacNhan);
            Name = "DatLaiMatKhau";
            Text = "DatLaiMatKhau";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXacNhan;
        private Label label1;
        private Label label2;
        private TextBox txtToken;
        private TextBox txtMatKhauMoi;
    }
}