using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace quanlyve2
{
    public static class ApiClient
    {
        
        // (Bạn tìm số này trong file 'launchSettings.json' của project Backend)
        private static readonly string BASE_URL = "https://localhost:7148/api/auth";

        private static HttpClient _client;

        static ApiClient()
        {
            // Code này để bỏ qua lỗi chứng chỉ SSL (lỗi tự ký của localhost)
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };
            _client = new HttpClient(handler);
        }

        // Hàm chung để gọi POST
        public static async Task<HttpResponseMessage> PostAsync(string endpoint, object data)
        {
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(data),
                Encoding.UTF8,
                "application/json"
            );
            return await _client.PostAsync($"{BASE_URL}/{endpoint}", jsonContent);
        }
    }
}