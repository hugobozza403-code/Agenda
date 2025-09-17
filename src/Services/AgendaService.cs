namespace AGENDA.Services
{
    using System.ComponentModel;
    using AGENDA.Models;
    using AGENDA.Repositories;
    using Microsoft.AspNetCore.Http.HttpResults;

    public class AgendaService
    {
        private readonly IAgendaRepository _agendaRepository;
        private readonly IHolidayRepository _holidayRepository;
        private readonly IBlockedPeriodRepository _blockedDaysRepository;

        public AgendaService(IAgendaRepository repository, IHolidayRepository holidayRepository, IBlockedPeriodRepository blockedDaysRepository)
        {
            _agendaRepository = repository;
            _holidayRepository = holidayRepository;
            _blockedDaysRepository = blockedDaysRepository;
        }

        public async Task<List<Evento>> GetAllEventsAsync()
        {
            return await _agendaRepository.GetAllAsync();
        }

        public async Task<Evento?> GetEventByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            return await _agendaRepository.GetByIdAsync(id);
        }

        public async Task<Evento?> CreateEventAsync(Evento item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("O evento não pode ser nulo.", nameof(item));
            }
            
            await this.validateEvent(item);

            return await _agendaRepository.CreateAsync(item);
        }

        private async Task validateEvent(Evento item)
        {
            
            var startDate = DateOnly.FromDateTime(item.StartDate);

            // Verificar se é feriado
            if (await _holidayRepository.IsHolidayAsync(startDate))
            {
                // recuperar o feriado para informar o nome
                var holidays = await _holidayRepository.GetByDateAsync(startDate);
                // montar o nome de todos os feriados encontrados
                var holidayNames = holidays != null && holidays.Any() ? string.Join(", ", holidays.Select(h => h.Name)) : "Desconhecido";
                throw new InvalidOperationException($"A data do evento não pode ser em um feriado. Data: {startDate:dd/MM/yyyy}. Feriado(s): {holidayNames}");
            }

            if (IsEventDateOutOfRange(item))
            {
                throw new InvalidOperationException($"A data do evento deve estar dentro do intervalo " +
                    $"de 30 dias a partir de hoje. Data: {item.StartDate:dd/MM/yyyy}.");
            }

            // verificar se existe um BlockedDays para o mesmo usuário, data
            if (await _blockedDaysRepository.IsBlockedDayAsync(item))
            {
                throw new InvalidOperationException($"A data do evento não pode ser em um dia bloqueado. Data: {item.StartDate:dd/MM/yyyy}.");
            }

            // Verifica se já existe um evento para o mesmo usuário, projeto e data/hora
            var existingEvents = await this.GetEventsSameHourTime(item);

            if (existingEvents != null && existingEvents.Any())
            {
                var existingEvent = existingEvents.First();
                throw new InvalidOperationException(
                    $"Já existe um evento para este usuário e projeto no mesmo horário do novo evento. " +
                    $"ID={existingEvent.Id}, Title={existingEvent.Title ?? "Desconhecido"}, " +
                    $"StartDate={existingEvent.StartDate:dd/MM/yyyy HH:mm}."
                );
            }

            // Verifica se há eventos que se sobrepõem ao novo evento
            var listEvents = await this.GetEventsOverEvent(item);
            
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


        /// <summary>
        /// Verifica se a data esteja fora do intervalo de 30 dias em relação à 
        /// data atual (tanto para o passado quanto para o futuro).
        /// </summary>
        private bool IsEventDateOutOfRange(Evento novoEvento)
        {
            DateTime startDate = novoEvento.StartDate;
            var dataLimiteInferior = DateTime.UtcNow.AddDays(-30);
            var dataLimiteSuperior = DateTime.UtcNow.AddDays(30);
            return startDate < dataLimiteInferior || startDate > dataLimiteSuperior;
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
                if (novoEvento.StartDate < existingEvent.EndDate
                    && novoEvento.EndDate > existingEvent.StartDate)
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

            return await _agendaRepository.UpdateAsync(id, item);
        }

        public async Task DeleteEventAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            await _agendaRepository.DeleteAsync(id);
        }

        public async Task<List<Evento>> GetEventsByUserIdAsync(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("O ID do usuário deve ser um valor positivo.", nameof(userId));
            }

            return await _agendaRepository.GetByUserIdAsync(userId);
        }

        public async Task<List<Evento>> GetEventsByProjectIdAsync(long projectId)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException("O ID do projeto deve ser um valor positivo.", nameof(projectId));
            }

            return await _agendaRepository.GetByProjectIdAsync(projectId);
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

            return await _agendaRepository.GetByUserIdAndProjectIdAsync(userId, projectId);
        }

    }
}