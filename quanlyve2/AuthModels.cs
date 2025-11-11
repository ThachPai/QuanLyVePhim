namespace quanlyve2
{
    // Dùng cho API Đăng ký
    public class RegisterRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    // Dùng cho API Đăng nhập
    public class LoginRequest
    {
        public string? EmailOrUsername { get; set; }
        public string? Password { get; set; }
    }

    // Dùng cho API Quên Mật khẩu (Bước 1)
    public class ForgotPasswordRequest
    {
        public string? Email { get; set; }
    }

    // Dùng cho API Quên Mật khẩu (Bước 2)
    public class ResetPasswordRequest
    {
        public string? Token { get; set; }
        public string? NewPassword { get; set; }
    }
}