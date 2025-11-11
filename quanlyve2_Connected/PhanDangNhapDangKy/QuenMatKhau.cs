using quanlyve2.PhanDangNhapDangKy;
using System;
using System.Windows.Forms;
// (Không cần using HttpClient hay Json, vì ApiClient đã lo)
// Đảm bảo namespace này khớp với các file khác (ví dụ: .PhanDangNhapDangKy)
namespace quanlyve2
{
    public partial class QuenMatKhau : Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
        }

        // === Hàm cho nút "Quay Lại" (tên là button1) ===
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // === Hàm này để trống ===
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Để trống
        }

        // === HÀM MỚI ĐƯỢC THÊM VÀO (LOGIC GỌI API) ===
        // (Kiểm tra file .Designer.cs xem nút "Gửi mã OTP" có đúng tên là "button2" không)
        private async void button2_Click(object sender, EventArgs e)
        {
            // 1. Chuẩn bị dữ liệu (dùng class từ AuthModels.cs)
            var requestData = new ForgotPasswordRequest
            {
                Email = textBox1.Text // Lấy email từ ô textBox1 của bạn
            };

            try
            {
                // 2. Gọi API "forgot-password" (dùng hàm từ ApiClient.cs)
                var response = await ApiClient.PostAsync("forgot-password", requestData);

                // 3. Thông báo cho người dùng
                MessageBox.Show("Yêu cầu đã được gửi. Vui lòng kiểm tra Console của Backend (cửa sổ màu đen) để lấy Token Reset.");

                // 4. Mở Form Bước 2 (DatLaiMatKhau)
                // (Bạn BẮT BUỘC phải tạo Form này)
                DatLaiMatKhau formReset = new DatLaiMatKhau();
                formReset.ShowDialog();

                // 5. Đóng form này lại
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối server: {ex.Message}", "Lỗi Mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}