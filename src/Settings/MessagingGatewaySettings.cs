namespace AgendaApi.Settings
{
    public class MessagingGatewaySettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string ExecuteLoginPath { get; set; } = "/api/ExecuteLogin";
        public string SendMessagePath { get; set; } = "/api/SendMessage";
        public bool Enabled { get; set; } = false;
        public string? DefaultNumber { get; set; }
        public string? MessageTemplate { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}