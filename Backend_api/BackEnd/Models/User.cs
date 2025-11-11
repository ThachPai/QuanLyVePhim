using System.ComponentModel.DataAnnotations.Schema;

namespace BackEnd.Models // <-- Tự động dùng tên project "BackEnd"
{
    public class User
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }

        [NotMapped]
        public string? Password { get; set; }

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }
    }
}