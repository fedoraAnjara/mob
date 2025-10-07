using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ChatMobileClient.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient();
        }

        public async Task<User> Login(string username, string password)
        {
            var loginDto = new { Username = username, Password = password };
            string json = JsonSerializer.Serialize(loginDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("http://localhost:8080/api/login", content);
            if (response.IsSuccessStatusCode)
            {
                string result = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<User>(result, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return null;
        }

        public async Task<Message[]> GetMessages()
        {
            var response = await _client.GetAsync("http://localhost:8080/api/messages");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Message[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return Array.Empty<Message>();
        }

        public async Task SendMessage(int userId, string contentText)
        {
            var msgDto = new { UserId = userId, Content = contentText };
            string json = JsonSerializer.Serialize(msgDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await _client.PostAsync("http://localhost:8080/api/messages", content);
        }
    }

    // Models
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
    }

    public class Message
    {
        public int MessageId { get; set; }
        public string User { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
