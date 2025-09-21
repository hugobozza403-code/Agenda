namespace AGENDA.Services
{
    using AGENDA.Models;
    using AGENDA.Repositories;

    /// <summary>
    /// Service for managing agenda events.
    /// </summary>
    public class AgendaService
    {
        private readonly IAgendaRepository _agendaRepository;
        private readonly HolidayService _holidayService;
        private readonly BlockedPeriodService _blockedPeriordService;

        public AgendaService(IAgendaRepository repository, HolidayService holidayService, BlockedPeriodService blockePeriodService)
        {
            _agendaRepository = repository;
            _holidayService = holidayService;
            _blockedPeriordService = blockePeriodService;
        }

        /// <summary>
        /// Return all events.
        /// </summary>
        public async Task<List<Evento>> GetAllEventsAsync()
        {
            return await _agendaRepository.GetAllAsync();
        }

        /// <summary>
        /// Return event by id.
        /// </summary>
        public async Task<Evento?> GetEventByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            return await _agendaRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Create a new event.
        /// </summary>
        public async Task<Evento?> CreateEventAsync(Evento item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "O evento não pode ser nulo.");
            }

            await this.ValidateEvent(item);

            return await _agendaRepository.CreateAsync(item);
        }

        /// <summary>
        /// Validate the event before creation or update.
        /// </summary>
        private async Task ValidateEvent(Evento item)
        {
            var errors = new List<string>();
            var startDate = DateOnly.FromDateTime(item.StartDate);

            // Verificar se é feriado
            if (await _holidayService.IsHolidayAsync(startDate))
            {
                string holidayNames = await GetHolidaysByDate(startDate);
                errors.Add($"A data do evento não pode ser em um feriado. Data: {startDate:dd/MM/yyyy}. Feriado(s): {holidayNames}");
            }

            if (IsEventDateOutOfRange(item))
            {
                Console.WriteLine("Evento com data fora do intervalo permitido.");
                errors.Add($"A data do evento deve estar dentro do intervalo " +
                    $"de 30 dias a partir de hoje. Data: {item.StartDate:dd/MM/yyyy}.");
            }

            // Verifica se já existe um evento para o mesmo usuário, projeto e data/hora
            var existingEvents = await this.GetEventsSameHourTime(item);

            if (existingEvents != null && existingEvents.Any())
            {
                var existingEvent = existingEvents.First();
                errors.Add($"Já existe um evento para este usuário e projeto na mesma DATA e HORA do novo evento. " +
                    $"ID={existingEvent.Id}, Title={existingEvent.Title ?? "Desconhecido"}, " +
                    $"StartDate={existingEvent.StartDate:dd/MM/yyyy HH:mm}."
                );
            }

            // Verifica se há eventos que se sobrepõem ao novo evento
            var listEvents = await this.GetEventsOverEvent(item);

            if (listEvents != null && listEvents.Any())
            {
                var existingEvent = listEvents.First();
                errors.Add($"Já existe um evento para este usuário e projeto que CONFLITA com o horário informado. " +
                    $"ID={existingEvent.Id}, Title={existingEvent.Title ?? "Desconhecido"}, " +
                    $"StartDate={existingEvent.StartDate:dd/MM/yyyy HH:mm}, " +
                    $"EndDate={existingEvent.EndDate:dd/MM/yyyy HH:mm}."
                );
            }

            // Verifica se o evento conflita com algum período bloqueado
            var count = 0;
            var lst = await _blockedPeriordService.GetByUserIdAsync(item.UserId);

            // Verifica bloqueios por data
            count = GetBlockedPeriodByDate(lst, item).Result.Count;
            if (count > 0)
            {
                errors.Add($"A data do evento não pode ser dentro de um período de dias " +
                    $"bloqueado pelo usuário. Data: {item.StartDate:dd/MM/yyyy}.");
            }

            // Verifica bloqueios por dia da semana
            count = GetBlockedWeekDay(lst, item).Result.Count;
            if (count > 0)
            {
                errors.Add(@"A data do evento não pode ser em um dia da semana bloqueado pelo " +
                    $"usuário. Data: {item.StartDate:dd/MM/yyyy}.");
            }

            // Verifica bloqueios por horário
            count = GetBlockedTimeRange(lst, item).Result.Count;

            if (count > 0)
            {
                errors.Add($"A hora do evento não pode ser dentro de um horário bloqueado pelo  " +
                    $"usuário. Hora: {item.StartDate:HH:mm}.");
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(string.Join(" | ", errors));
            }
        }

        private async Task<string> GetHolidaysByDate(DateOnly startDate)
        {
            // recuperar o feriado para informar o nome
            var holidays = await _holidayService.GetByDateAsync(startDate);
            // montar o nome de todos os feriados encontrados
            var holidayNames = holidays != null && holidays.Any() ? string.Join(", ", holidays.Select(h => h.Name)) : "Desconhecido";
            return holidayNames;
        }


        /// <summary>
        /// Checks if the event date is outside the range of 30 days from the current date.
        /// </summary>
        private bool IsEventDateOutOfRange(Evento novoEvento)
        {
            DateTime startDate = novoEvento.StartDate;
            var dataLimiteInferior = DateTime.Now.AddDays(-30);
            var dataLimiteSuperior = DateTime.Now.AddDays(30);
            // Date: 03/11/2025
            Console.WriteLine($"Data limite inferior: {dataLimiteInferior:dd/MM/yyyy}");
            Console.WriteLine($"Data limite superior: {dataLimiteSuperior:dd/MM/yyyy}");
            Console.WriteLine($"Data do evento: {startDate:dd/MM/yyyy}");

            Console.WriteLine($"startDate < dataLimiteInferior: {startDate < dataLimiteInferior}");
            Console.WriteLine($"startDate > dataLimiteSuperior: {startDate > dataLimiteSuperior}");
            
            return startDate < dataLimiteInferior || startDate > dataLimiteSuperior;
        }

        /// <summary>
        /// Returns a list of events that overlap with the specified event's time range.
        /// </summary>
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

        /// <summary>
        /// Returns a list of events that occur at the same hour and minute as the specified event for the same user and project.
        /// </summary>
        public async Task<List<Evento>> GetEventsSameHourTime(Evento item)
        {
            var existingEvents = await GetEventsByUserIdAndProjectIdAsync(item.UserId, item.ProjectId);

            return existingEvents
                .Where(e =>
                    e.StartDate.Hour == item.StartDate.Hour &&
                    e.StartDate.Minute == item.StartDate.Minute &&
                    (item.Id == null || e.Id != item.Id) // Ignora o próprio evento em caso de atualização
                )
                .ToList();
        }

        /// <summary>
        /// Updates an existing event.
        /// </summary>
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

            await this.ValidateEvent(item);

            return await _agendaRepository.UpdateAsync(id, item);
        }

        /// <summary>
        /// Deletes an event by its ID.
        /// </summary>
        public async Task DeleteEventAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("O ID do evento não pode ser nulo ou vazio.", nameof(id));
            }
            await _agendaRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Retrieves a list of events for a specific user.
        /// </summary>
        public async Task<List<Evento>> GetEventsByUserIdAsync(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("O ID do usuário deve ser um valor positivo.", nameof(userId));
            }

            return await _agendaRepository.GetByUserIdAsync(userId);
        }

        /// <summary>
        /// Retrieves a list of events for a specific project.  
        /// </summary>
        public async Task<List<Evento>> GetEventsByProjectIdAsync(long projectId)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException("O ID do projeto deve ser um valor positivo.", nameof(projectId));
            }

            return await _agendaRepository.GetByProjectIdAsync(projectId);
        }

        /// <summary>
        /// Retrieves a list of events for a specific user and project.
        /// </summary>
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

        public async Task<bool> IsBlockedDayAsync(Evento newEvent)
        {
            var count = 0;
            var lst = await _blockedPeriordService.GetByUserIdAsync(newEvent.UserId);
            if (lst == null || lst.Count == 0)
            {
                return false;
            }

            // Verifica bloqueios por data
            count = GetBlockedPeriodByDate(lst, newEvent).Result.Count;
            if (count > 0)
            {
                return true;
            }

            // Verifica bloqueios por dia da semana
            count = GetBlockedWeekDay(lst, newEvent).Result.Count;
            if (count > 0)
            {
                return true;
            }

            // Verifica bloqueios por horário
            count = GetBlockedTimeRange(lst, newEvent).Result.Count;

            if (count > 0)
            {
                return true;
            }

            return false;
        }


        /// <summary>
        /// Validates if the new event conflicts with any blocked periods.
        /// </summary>
        public async void ValidateBlockedPeriod(Evento newEvent)
        {
            var count = 0;
            var errors = new List<string>();
            
            var lst = await _blockedPeriordService.GetByUserIdAsync(newEvent.UserId);
            if (lst == null || lst.Count == 0)
            {
                return;
            }

            // Verifica bloqueios por data
            count = GetBlockedPeriodByDate(lst, newEvent).Result.Count;
            if (count > 0)
            {
                errors.Add($@"A data do evento não pode ser
                    dentro de um período de dias bloqueado pelo usuário. Data: {newEvent.StartDate:dd/MM/yyyy}.");
            }

            // Verifica bloqueios por dia da semana
            count = GetBlockedWeekDay(lst, newEvent).Result.Count;
            if (count > 0)
            {
                errors.Add($@"A data do evento não pode ser
                    em um dia da semana bloqueado pelo usuário. Data: {newEvent.StartDate:dd/MM/yyyy}.");
            }

            // Verifica bloqueios por horário
            count = GetBlockedTimeRange(lst, newEvent).Result.Count;

            if (count > 0)
            {
                errors.Add($@"A hora do evento não pode ser
                    dentro de um horário bloqueado pelo usuário. Hora: {newEvent.StartDate:HH:mm}.");
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
            }

            return;
        }

        private Task<List<BlockedPeriod>> GetBlockedPeriodByDate(List<BlockedPeriod> blockedPeriods, Evento newEvent)
        {
            var lst = blockedPeriods.Where(x => x.Type == BlockType.DateRange
                    && x.StartDate <= DateOnly.FromDateTime(newEvent.StartDate)
                    && x.EndDate >= DateOnly.FromDateTime(newEvent.EndDate)).ToList();
            return Task.FromResult(lst);
        }

        private Task<List<BlockedPeriod>> GetBlockedWeekDay(List<BlockedPeriod> blockedPeriods, Evento newEvent)
        {
            var lst = blockedPeriods.Where(x => x.Type == BlockType.WeekDays
                    && x.BlockedDays != null
                    && x.BlockedDays.Contains(newEvent.StartDate.DayOfWeek)).ToList();
            return Task.FromResult(lst);
        }

        private Task<List<BlockedPeriod>> GetBlockedTimeRange(List<BlockedPeriod> blockedPeriods, Evento newEvent)
        {
            var lst = blockedPeriods.Where(x => x.Type == BlockType.TimeRange
                    && x.StartTime <= TimeOnly.FromDateTime(newEvent.StartDate)
                    && x.EndTime >= TimeOnly.FromDateTime(newEvent.StartDate)).ToList();
            return Task.FromResult(lst);
        }

    }
}