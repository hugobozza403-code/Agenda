using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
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
        }

        public async Task<string> LoginAsync(CancellationToken ct = default)
        {
            var body = new LoginRequest { email = _settings.Email ?? string.Empty, password = _settings.Password ?? string.Empty };
            var resp = await _httpClient.PostAsJsonAsync(_settings.ExecuteLoginPath, body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var text = await resp.Content.ReadAsStringAsync(ct);
                throw new HttpRequestException($"Login falhou: {(int)resp.StatusCode} {text}");
            }
            var payload = await resp.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: ct) ?? new LoginResponse();
            if (string.IsNullOrWhiteSpace(payload.token))
            {
                throw new InvalidOperationException("Token vazio na resposta de login.");
            }
            return payload.token;
        }

        public async Task SendMessageAsync(string number, string message, string bearerToken, CancellationToken ct = default)
        {
            var body = new SendMessageRequest { number = number, message = message, token = bearerToken };
            var resp = await _httpClient.PostAsJsonAsync(_settings.SendMessagePath, body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var text = await resp.Content.ReadAsStringAsync(ct);
                throw new HttpRequestException($"Envio de mensagem falhou: {(int)resp.StatusCode} {text}");
            }
        }
    }
}