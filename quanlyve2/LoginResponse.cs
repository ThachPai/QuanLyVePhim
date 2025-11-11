namespace quanlyve2
{
    public class LoginResponse
    {
        // Tên thuộc tính (message, token) phải khớp 100%
        // với JSON trả về từ API Backend
        public string? message { get; set; }
        public string? token { get; set; }
    }
}