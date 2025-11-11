using System;
using System.Windows.Forms;
// (Không cần using HttpClient hay Json, vì ApiClient đã lo)

namespace quanlyve2 // (Giữ nguyên namespace gốc của bạn)
{
    public partial class DangKy : Form
    {
        public DangKy()
        {
            InitializeComponent();
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // === HÀM NÀY ĐÃ ĐƯỢC NÂNG CẤP ===
        // Đã thêm "async void"
        private async void btnDangKy_Click(object sender, EventArgs e)
        {
            // 1. Giữ nguyên phần kiểm tra của bạn (Rất tốt!)
            if (txtPasswordDangKy.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp. Vui lòng nhập lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUserNameDangKy.Text) ||
                string.IsNullOrWhiteSpace(txtPasswordDangKy.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Chuẩn bị dữ liệu để gửi đi (dùng class từ AuthModels.cs)
            // (Sử dụng đúng tên biến của bạn)
            var requestData = new RegisterRequest
            {
                FullName = txtHoTen.Text,
                Email = txtEmail.Text,
                Username = txtUserNameDangKy.Text,
                Password = txtPasswordDangKy.Text
            };

            try
            {
                // 3. Gọi API (dùng hàm từ ApiClient.cs)
                var response = await ApiClient.PostAsync("register", requestData);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đăng ký tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form để quay lại Đăng nhập
                }
                else
                {
                    // Hiển thị lỗi trả về từ API (ví dụ: "Email đã tồn tại")
                    MessageBox.Show(responseString, "Lỗi Đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Lỗi này xảy ra khi API backend của bạn bị tắt
                MessageBox.Show($"Lỗi kết nối đến server: {ex.Message}", "Lỗi Mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}