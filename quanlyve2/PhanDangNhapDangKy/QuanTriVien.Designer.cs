
namespace quanlyve2
{
    partial class QuanTriVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuanTriVien));
            panel1 = new Panel();
            button1 = new Button();
            linkQuenMK = new LinkLabel();
            btnDangNhap = new Button();
            txtMatKhau = new TextBox();
            label3 = new Label();
            txtDangNhap = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(linkQuenMK);
            panel1.Controls.Add(btnDangNhap);
            panel1.Controls.Add(txtMatKhau);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtDangNhap);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(273, 142);
            panel1.Name = "panel1";
            panel1.Size = new Size(750, 476);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(133, 52);
            button1.TabIndex = 10;
            button1.Text = "Quay Lại";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // linkQuenMK
            // 
            linkQuenMK.AutoSize = true;
            linkQuenMK.Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point, 0);
            linkQuenMK.Location = new Point(89, 301);
            linkQuenMK.Name = "linkQuenMK";
            linkQuenMK.Size = new Size(157, 28);
            linkQuenMK.TabIndex = 9;
            linkQuenMK.TabStop = true;
            linkQuenMK.Text = "Quên mật khẩu?";
            linkQuenMK.LinkClicked += linkQuenMK_LinkClicked;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.Black;
            btnDangNhap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.WhiteSmoke;
            btnDangNhap.Location = new Point(89, 343);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(595, 46);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            // 
            // txtMatKhau
            // 
            txtMatKhau.BackColor = Color.LightGray;
            txtMatKhau.Location = new Point(89, 243);
            txtMatKhau.Multiline = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(595, 52);
            txtMatKhau.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(89, 203);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 3;
            label3.Text = "Mật khẩu";
            // 
            // txtDangNhap
            // 
            txtDangNhap.BackColor = Color.LightGray;
            txtDangNhap.Location = new Point(89, 145);
            txtDangNhap.Multiline = true;
            txtDangNhap.Name = "txtDangNhap";
            txtDangNhap.Size = new Size(595, 55);
            txtDangNhap.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(89, 117);
            label2.Name = "label2";
            label2.Size = new Size(134, 25);
            label2.TabIndex = 1;
            label2.Text = "Tên đăng nhập";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(299, 25);
            label1.Name = "label1";
            label1.Size = new Size(169, 30);
            label1.TabIndex = 0;
            label1.Text = "QUẢN TRỊ VIÊN";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(474, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(111, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // QuanTriVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1328, 784);
            Controls.Add(panel1);
            Name = "QuanTriVien";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }



        #endregion

        private Panel panel1;
        private Button btnDangNhap;
        private TextBox txtMatKhau;
        private Label label3;
        private TextBox txtDangNhap;
        private Label label2;
        private Label label1;
        private LinkLabel linkQuenMK;
        private Button button1;
        private PictureBox pictureBox1;
    }
}