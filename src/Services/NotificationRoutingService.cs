namespace AgendaApi.Services
{
    using AgendaApi.Models;
    using AgendaApi.Repositories;

    public class NotificationRoutingService
    {
        private readonly INotificationRoutingRepository _repository;

        public NotificationRoutingService(INotificationRoutingRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<string>> GetRecipientsForEventAsync(Evento evt)
        {
            var result = new List<string>();

            var byUserAndProject = await _repository.GetByUserAndProjectAsync(evt.UserId, evt.ProjectId);
            if (byUserAndProject?.Numbers != null && byUserAndProject.Numbers.Count > 0)
            {
                result.AddRange(byUserAndProject.Numbers);
                return result.Distinct().ToList();
            }

            var byUser = await _repository.GetByUserAsync(evt.UserId);
            if (byUser?.Numbers != null && byUser.Numbers.Count > 0)
            {
                result.AddRange(byUser.Numbers);
            }

            var byProject = await _repository.GetByProjectAsync(evt.ProjectId);
            if (byProject?.Numbers != null && byProject.Numbers.Count > 0)
            {
                result.AddRange(byProject.Numbers);
            }

            return result.Distinct().ToList();
        }
    }
}