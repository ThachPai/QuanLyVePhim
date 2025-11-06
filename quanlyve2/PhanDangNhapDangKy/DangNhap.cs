namespace quanlyve2
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // --- PH?N X? LÝ LOGIC ??NG NH?P S? ? ?ÂY ---
            // (Ví d?: ki?m tra username và password v?i database)

            // Thông báo t?m th?i
            MessageBox.Show("Ch?c n?ng ??ng nh?p ?ang ???c phát tri?n!");

            // N?u ??ng nh?p thành công, b?n có th? m? form chính (ví d?: FormMain)
            // FormMain formChinh = new FormMain();
            // formChinh.Show();
            // this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // ?n form ??ng nh?p hi?n t?i
            this.Hide();

            // T?o và hi?n th? Form2 (Form ??ng ký)
            DangKy formDangKy = new DangKy();

            // ShowDialog s? gi? Form2 luôn ? trên và t?m d?ng Form1
            // Khi Form2 ?óng, code bên d??i s? ti?p t?c ch?y
            formDangKy.ShowDialog();

            // Sau khi Form2 ?óng (dù là ??ng ký hay nh?n "Quay l?i"),
            // Hi?n th? l?i Form1
            this.Show();
        }

        private void linkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            QuenMatKhau fQuenMatKhau = new QuenMatKhau();
            fQuenMatKhau.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            QuanTriVien fQuanTriVien = new QuanTriVien();
            fQuanTriVien.ShowDialog();
        }
    }
}
