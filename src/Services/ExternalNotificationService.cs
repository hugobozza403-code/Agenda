using AgendaApi.Models;
using AgendaApi.Settings;

namespace AgendaApi.Services
{
    public class ExternalNotificationService
    {
        private readonly MessagingGatewayClient _client;
        private readonly MessagingGatewaySettings _settings;
        private readonly NotificationRoutingService _routingService;

        public ExternalNotificationService(MessagingGatewayClient client, MessagingGatewaySettings settings, NotificationRoutingService routingService)
        {
            _client = client;
            _settings = settings;
            _routingService = routingService;
        }

        public async Task NotifyNewEventAsync(Evento evt, CancellationToken ct = default)
        {
            if (!_settings.Enabled)
            {
                return;
            }

            var message = BuildMessage(evt);
            var recipients = await _routingService.GetRecipientsForEventAsync(evt);
            if (recipients == null || recipients.Count == 0)
            {
                var fallback = ResolveNumber(evt);
                if (!string.IsNullOrWhiteSpace(fallback))
                {
                    recipients = new List<string> { fallback };
                }
                else
                {
                    return;
                }
            }

            try
            {
                var token = await _client.LoginAsync(ct);
                var bearer = $"Bearer {token}";
                foreach (var n in recipients)
                {
                    try
                    {
                        await _client.SendMessageAsync(n, message, bearer, ct);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Falha ao enviar para {n}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Falha ao enviar notificação: {ex.Message}");
            }
        }

        private string ResolveNumber(Evento evt)
        {
            if (!string.IsNullOrWhiteSpace(_settings.DefaultNumber))
            {
                return _settings.DefaultNumber!;
            }

            var extra = evt.ExtraAttributes ?? new Dictionary<string, string>();
            if (extra.TryGetValue("phone", out var phone) && !string.IsNullOrWhiteSpace(phone))
            {
                return phone;
            }
            if (extra.TryGetValue("number", out var number) && !string.IsNullOrWhiteSpace(number))
            {
                return number;
            }
            return string.Empty;
        }

        private string BuildMessage(Evento evt)
        {
            var template = _settings.MessageTemplate ?? "Novo evento criado: {Title} em {StartDate}";
            return template
                .Replace("{Title}", evt.Title)
                .Replace("{StartDate}", evt.StartDate.ToString("dd/MM/yyyy HH:mm"));
        }
    }
}