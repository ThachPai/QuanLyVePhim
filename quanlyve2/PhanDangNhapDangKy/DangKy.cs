using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlyve2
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

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            string email = txtEmail.Text;
            string username = txtUserNameDangKy.Text;
            string password = txtPasswordDangKy.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // 1. Kiểm tra mật khẩu có khớp không
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp. Vui lòng nhập lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Dừng thực hiện
            }

            // 2. Kiểm tra các trường khác (ví dụ: không được để trống)
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- PHẦN XỬ LÝ LOGIC ĐĂNG KÝ SẼ Ở ĐÂY ---
            // (Ví dụ: lưu thông tin người dùng mới vào database)

            // 3. Thông báo thành công và đóng form
            MessageBox.Show("Đăng ký tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Đóng Form2 để quay lại Form1 (Đăng nhập)
            this.Close();
        }
    }
}
