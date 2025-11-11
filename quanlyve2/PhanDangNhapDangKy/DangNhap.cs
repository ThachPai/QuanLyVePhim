using System;
using System.Windows.Forms;
using System.Text.Json; // <-- Cần dùng để đọc Token

namespace quanlyve2 // (Giữ nguyên namespace gốc của bạn)
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        // === HÀM NÀY ĐÃ ĐƯỢC NÂNG CẤP ===
        // Đã thêm "async void"
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Chuẩn bị dữ liệu (dùng class từ AuthModels.cs)
            // (Sử dụng đúng tên biến "txtUsername" của bạn)
            var requestData = new LoginRequest
            {
                EmailOrUsername = txtUsername.Text,
                Password = txtPassword.Text
            };

            try
            {
                // 2. Gọi API (dùng hàm từ ApiClient.cs)
                var response = await ApiClient.PostAsync("login", requestData);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đăng nhập thành công!");
                    this.Hide();

                    // 3. Lấy token từ responseString và lưu lại
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseString, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    // Lưu Token vào "ví" toàn cục
                    GlobalToken.Token = loginResponse?.token;

                    // 4. Mở form chính (Đổi "MainChinh" nếu tên Form của bạn khác)
                    MainChinh formChinh = new MainChinh();
                    formChinh.Show();
                }
                else
                {
                    // Hiển thị lỗi (ví dụ: "Tên đăng nhập hoặc mật khẩu không chính xác!")
                    MessageBox.Show(responseString, "Lỗi Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Lỗi này xảy ra khi API backend của bạn bị tắt
                MessageBox.Show($"Lỗi kết nối đến server: {ex.Message}", "Lỗi Mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === CÁC HÀM CŨ GIỮ NGUYÊN ===

        // Mở Form Đăng Ký
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            DangKy formDangKy = new DangKy();
            formDangKy.ShowDialog();
            this.Show();
        }

        // Mở Form Quên Mật Khẩu
        private void linkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            QuenMatKhau fQuenMatKhau = new QuenMatKhau();
            fQuenMatKhau.ShowDialog();
        }

        // Mở Form Quản Trị Viên
        private void button2_Click(object sender, EventArgs e)
        {
            QuanTriVien fQuanTriVien = new QuanTriVien();
            fQuanTriVien.ShowDialog();
        }
    }
}