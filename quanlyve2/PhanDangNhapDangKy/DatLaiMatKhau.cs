using System;
using System.Windows.Forms;

// Đảm bảo namespace này khớp 100% với các file khác
// (Nếu bạn tạo file trong thư mục con, nó sẽ tự động đúng)
namespace quanlyve2.PhanDangNhapDangKy
{
    // Class này kế thừa từ 'Form'
    public partial class DatLaiMatKhau : Form
    {
        // Hàm này 'vẽ' giao diện
        public DatLaiMatKhau()
        {
            InitializeComponent();
        }

        // Hàm click cho nút 'btnXacNhan'
        private async void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtToken.Text) || string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Token và Mật khẩu mới.");
                return;
            }

            // Dùng class từ AuthModels.cs
            var requestData = new ResetPasswordRequest
            {
                Token = txtToken.Text,
                NewPassword = txtMatKhauMoi.Text
            };

            try
            {
                // Gọi API "reset-password"
                var response = await ApiClient.PostAsync("reset-password", requestData);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đặt lại mật khẩu thành công! Vui lòng quay lại đăng nhập.",
                                    "Thành công",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                    this.Close(); // Đóng form này
                }
                else
                {
                    MessageBox.Show($"Lỗi: {responseString}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối server: {ex.Message}", "Lỗi Mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}