using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BackEnd.Data; // <-- Đã đổi tên
using BackEnd.Models; // <-- Đã đổi tên
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BackEnd.Controllers // <-- Đã đổi tên
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        //===========================================
        // API ĐĂNG KÝ
        //===========================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User userRequest)
        {
            if (await _context.Users.AnyAsync(u => u.Email == userRequest.Email || u.Username == userRequest.Username))
            {
                return BadRequest(new { message = "Email hoặc Tên đăng nhập đã tồn tại." });
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(userRequest.Password);

            var newUser = new User
            {
                FullName = userRequest.FullName,
                Email = userRequest.Email,
                Username = userRequest.Username,
                PasswordHash = passwordHash
            };

            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đăng ký thành công!", userId = newUser.Id });
        }

        //===========================================
        // API ĐĂNG NHẬP
        //===========================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == loginRequest.EmailOrUsername ||
                u.Username == loginRequest.EmailOrUsername
            );

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác!" });
            }

            string token = CreateToken(user);
            return Ok(new { message = "Đăng nhập thành công!", token = token });
        }

        //===========================================
        // API QUÊN MẬT KHẨU (Bước 1: Yêu cầu)
        //===========================================
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return Ok(new { message = "Nếu email này tồn tại, hướng dẫn reset sẽ được gửi." });
            }

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));

            user.ResetToken = token;
            user.ResetTokenExpires = DateTime.Now.AddMinutes(15);
            await _context.SaveChangesAsync();

            // GIẢ LẬP GỬI EMAIL: In ra Console
            Console.WriteLine("================ PASSWORD RESET TOKEN ================");
            Console.WriteLine($"Token cho {user.Email}: {token}");
            Console.WriteLine("====================================================");

            return Ok(new { message = "Nếu email này tồn tại, hướng dẫn reset sẽ được gửi." });
        }

        //===========================================
        // API QUÊN MẬT KHẨU (Bước 2: Đặt lại)
        //===========================================
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.ResetToken == request.Token &&
                u.ResetTokenExpires > DateTime.Now);

            if (user == null)
            {
                return BadRequest(new { message = "Token không hợp lệ hoặc đã hết hạn." });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpires = null;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đặt lại mật khẩu thành công." });
        }

        //===========================================
        // HÀM PHỤ TRỢ: TẠO TOKEN ĐĂNG NHẬP (JWT)
        //===========================================
        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var appSettingsToken = _config.GetSection("AppSettings:Token").Value;
            if (string.IsNullOrEmpty(appSettingsToken))
            {
                throw new Exception("AppSettings:Token không được cấu hình trong appsettings.json");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettingsToken));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }

    //===========================================
    // CÁC CLASS MODEL DÙNG ĐỂ NHẬN REQUEST
    //===========================================
    public class LoginRequest
    {
        public string? EmailOrUsername { get; set; }
        public string? Password { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public string? Email { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string? Token { get; set; }
        public string? NewPassword { get; set; }
    }
}