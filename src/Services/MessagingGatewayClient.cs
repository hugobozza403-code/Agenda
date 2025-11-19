using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Net.Http.Headers;
using AgendaApi.Settings;

namespace AgendaApi.Services
{
    public class MessagingGatewayClient
    {
        private readonly HttpClient _httpClient;
        private readonly MessagingGatewaySettings _settings;

        private class LoginRequest
        {
            public string email { get; set; } = string.Empty;
            public string password { get; set; } = string.Empty;
        }

        private class LoginResponse
        {
            public string token { get; set; } = string.Empty;
        }

        private class SendMessageRequest
        {
            public string number { get; set; } = string.Empty;
            public string message { get; set; } = string.Empty;
            public string token { get; set; } = string.Empty;
        }

        public MessagingGatewayClient(HttpClient httpClient, MessagingGatewaySettings settings)
        {
            _httpClient = httpClient;
            _settings = settings;
            if (_httpClient.BaseAddress == null && !string.IsNullOrWhiteSpace(_settings.BaseUrl))
            {
                _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
            }
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<string> LoginAsync(CancellationToken ct = default)
        {
            var email = _settings.Email ?? string.Empty;
            var password = _settings.Password ?? string.Empty;
            var payload = JsonSerializer.Serialize(new { email = email, password = password });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await _httpClient.PostAsync(_settings.ExecuteLoginPath, content, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var text = await resp.Content.ReadAsStringAsync(ct);
                throw new HttpRequestException($"Login falhou: {(int)resp.StatusCode} {text}");
            }
            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.TryGetProperty("token", out var t) ? t.GetString() : string.Empty;
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("Token vazio na resposta de login.");
            }
            return token!;
        }

        public async Task SendMessageAsync(string number, string message, string bearerToken, CancellationToken ct = default)
        {
            var payload = JsonSerializer.Serialize(new { number = number, message = message, token = bearerToken });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var resp = await _httpClient.PostAsync(_settings.SendMessagePath, content, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var text = await resp.Content.ReadAsStringAsync(ct);
                throw new HttpRequestException($"Envio de mensagem falhou: {(int)resp.StatusCode} {text}");
            }
        }
    }
}