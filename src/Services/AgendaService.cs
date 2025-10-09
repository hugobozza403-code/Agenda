namespace AgendaApi.Service
{
    using System.ComponentModel;
    using AgendaApi.Models;
    using AgendaApi.Repositories;
    using Microsoft.AspNetCore.Http.HttpResults;

    public class AgendaService
    {

        private readonly IAgendaRepository _repository;

        public AgendaService(IAgendaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Evento>> GetAllEventsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Evento?> GetEventByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Evento?> CreateEventAsync(Evento item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("O evento não pode ser nulo.", nameof(item));
            }
            
            await this.validateEvent(item);

            return await _repository.CreateAsync(item);
        }

        private async Task validateEvent(Evento item)
        {
            var existingEvents = await this.GetEventsSameHourTime(item);
            Console.WriteLine("existingEvents: " + existingEvents.Count);
            if (existingEvents != null && existingEvents.Any())
            {
                var existingEvent = existingEvents.First();
                throw new InvalidOperationException(
                    $"Já existe um evento para este usuário e projeto no mesmo horário do novo evento. " +
                    $"ID={existingEvent.Id}, Title={existingEvent.Title ?? "Desconhecido"}, " +
                    $"StartDate={existingEvent.StartDate:dd/MM/yyyy HH:mm}."
                );
            }

            var listEvents = await this.GetEventsOverEvent(item);
            
            Console.WriteLine("GetEventsOverEvent: " + listEvents.Count);
            if (listEvents != null && listEvents.Any())
            {
                var existingEvent = listEvents.First();
                throw new InvalidOperationException(
                    $"Já existe um evento para este usuário e projeto que conflita com o horário informado. " +
                    $"ID={existingEvent.Id}, Title={existingEvent.Title ?? "Desconhecido"}, " +
                    $"StartDate={existingEvent.StartDate:dd/MM/yyyy HH:mm}, " +
                    $"EndDate={existingEvent.EndDate:dd/MM/yyyy HH:mm}."
                );
            }
        }

        public async Task<List<Evento>> GetEventsOverEvent(Evento novoEvento)
        {
            if (novoEvento == null)
            {
                throw new ArgumentNullException("O evento não pode ser nulo.", nameof(novoEvento));
            }

            var listReturn = new List<Evento>();
            // Pega todos os eventos do mesmo usuário e projeto
            var listEvents = (await this.GetEventsByUserIdAndProjectIdAsync(novoEvento.UserId, novoEvento.ProjectId));
            if (novoEvento.Id != null)
            {
                listEvents = listEvents.Where(e => e.Id != novoEvento.Id).ToList();
            }

            Console.WriteLine("listEvents: " + listEvents.Count);

            foreach (var existingEvent in listEvents)
            {
                // Verifica se há sobreposição de horários
                // 9h < 11h && 10h > 11h
                // Adiciona o existingEvent se houver conflito de horário com o novo evento
                if (novoEvento.StartDate < existingEvent.EndDate && novoEvento.EndDate > existingEvent.StartDate)
                {
                    listReturn.Add(existingEvent);
                }
            }

            return listReturn;
        }

        // Verifica se já existe um evento para o mesmo usuário, projeto e data/hora
        public async Task<List<Evento>> GetEventsSameHourTime(Evento item)
        {
            Console.WriteLine("GetEventsSameHourTime - Início: " + (item.Id == null));
            var existingEvents = await GetEventsByUserIdAndProjectIdAsync(item.UserId, item.ProjectId);
            existingEvents = existingEvents.Where(x => x.StartDate.Date == item.StartDate.Date).ToList();
            return existingEvents
                .Where(e =>
                    e.StartDate.Hour == item.StartDate.Hour &&
                    e.StartDate.Minute == item.StartDate.Minute &&
                    (item.Id == null || e.Id != item.Id) // Ignora o próprio evento em caso de atualização
                )
                .ToList();
        }

        public async Task<Evento?> UpdateEventAsync(string id, Evento item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("O evento não pode ser nulo.", nameof(item));
            }

            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }

            await this.validateEvent(item);

            return await _repository.UpdateAsync(id, item);
        }

        public async Task DeleteEventAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            await _repository.DeleteAsync(id);
        }

        public async Task<List<Evento>> GetEventsByUserIdAsync(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("O ID do usuário deve ser um valor positivo.", nameof(userId));
            }

            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task<List<Evento>> GetEventsByProjectIdAsync(long projectId)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException("O ID do projeto deve ser um valor positivo.", nameof(projectId));
            }

            return await _repository.GetByProjectIdAsync(projectId);
        }
        
        public async Task<List<Evento>> GetEventsByUserIdAndProjectIdAsync(long userId, long projectId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("O ID do usuário deve ser um valor positivo.", nameof(userId));
            }

            if (projectId <= 0)
            {
                throw new ArgumentException("O ID do projeto deve ser um valor positivo.", nameof(projectId));
            }

            return await _repository.GetByUserIdAndProjectIdAsync(userId, projectId);
        }

        public async Task<List<Evento>> GetEventsByExtraAttributeAsync(string key, string value)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("A chave do atributo extra não pode ser nula ou vazia.", nameof(key));
            }

            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("O valor do atributo extra não pode ser nulo ou vazio.", nameof(value));
            }

            return await _repository.GetByExtraAttributeAsync(key, value);
        }

    }
}