# Exemplos de Configuração de Projetos

Este documento demonstra como configurar diferentes tipos de projetos para permitir múltiplas reservas por horário.

## 1. Configuração para Restaurante

### Cenário
Um restaurante que aceita até 10 reservas simultâneas para o mesmo horário.

### Configuração
```json
{
  "projectId": 1001,
  "projectName": "Restaurante Bella Vista",
  "maxSimultaneousEvents": 10,
  "allowOverlappingEvents": true,
  "minimumGapBetweenEvents": 0,
  "isActive": true,
  "extraConfiguration": {
    "type": "restaurant",
    "table_capacity": 4,
    "reservation_duration": 120
  }
}
```

### Como usar
```bash
# Criar configuração via API
POST /api/projectconfiguration/restaurant-template
{
  "projectId": 1001,
  "projectName": "Restaurante Bella Vista",
  "maxReservations": 10,
  "tableCapacity": 4,
  "reservationDuration": 120
}
```

## 2. Configuração para Consultório Médico

### Cenário
Um consultório que aceita até 3 pacientes simultâneos (para diferentes médicos).

### Configuração
```json
{
  "projectId": 2001,
  "projectName": "Clínica São José",
  "maxSimultaneousEvents": 3,
  "allowOverlappingEvents": false,
  "minimumGapBetweenEvents": 15,
  "isActive": true,
  "extraConfiguration": {
    "type": "medical_clinic",
    "doctors_count": 3,
    "appointment_duration": 30
  }
}
```

## 3. Configuração para Sala de Reuniões

### Cenário
Uma empresa com múltiplas salas de reunião, permitindo até 5 reuniões simultâneas.

### Configuração
```json
{
  "projectId": 3001,
  "projectName": "Salas de Reunião - Empresa XYZ",
  "maxSimultaneousEvents": 5,
  "allowOverlappingEvents": true,
  "minimumGapBetweenEvents": 0,
  "isActive": true,
  "extraConfiguration": {
    "type": "meeting_rooms",
    "rooms_count": 5,
    "max_participants_per_room": 12
  }
}
```

## 4. Configuração Tradicional (Agenda Única)

### Cenário
Agenda pessoal tradicional - apenas um evento por horário.

### Configuração
```json
{
  "projectId": 4001,
  "projectName": "Agenda Pessoal",
  "maxSimultaneousEvents": 1,
  "allowOverlappingEvents": false,
  "minimumGapBetweenEvents": 0,
  "isActive": true,
  "extraConfiguration": {
    "type": "personal_agenda"
  }
}
```

## 5. Configuração Ilimitada

### Cenário
Eventos públicos onde não há limite de participantes.

### Configuração
```json
{
  "projectId": 5001,
  "projectName": "Eventos Públicos",
  "maxSimultaneousEvents": 0,
  "allowOverlappingEvents": true,
  "minimumGapBetweenEvents": 0,
  "isActive": true,
  "extraConfiguration": {
    "type": "public_events",
    "unlimited": true
  }
}
```

## Endpoints da API

### Gerenciar Configurações
- `GET /api/projectconfiguration` - Listar todas as configurações
- `GET /api/projectconfiguration/{id}` - Obter configuração por ID
- `GET /api/projectconfiguration/project/{projectId}` - Obter configuração por projeto
- `POST /api/projectconfiguration` - Criar nova configuração
- `PUT /api/projectconfiguration/{id}` - Atualizar configuração
- `DELETE /api/projectconfiguration/{id}` - Deletar configuração
- `GET /api/projectconfiguration/active` - Listar configurações ativas

### Template para Restaurante
- `POST /api/projectconfiguration/restaurant-template` - Criar configuração específica para restaurante

## Comportamento do Sistema

### MaxSimultaneousEvents = 1 (Padrão)
- Comportamento tradicional
- Apenas um evento por horário
- Validações de conflito aplicadas

### MaxSimultaneousEvents > 1
- Permite múltiplos eventos no mesmo horário
- Valida se não excede o limite configurado
- Ideal para restaurantes, clínicas, etc.

### MaxSimultaneousEvents = 0
- Eventos ilimitados
- Nenhuma validação de quantidade
- Ideal para eventos públicos

### AllowOverlappingEvents = true
- Permite sobreposição de horários
- Eventos podem ter horários conflitantes
- Útil para cenários flexíveis

### AllowOverlappingEvents = false
- Não permite sobreposição
- Mantém validações de conflito de horário
- Mais restritivo

## Exemplo de Uso - Restaurante

1. **Criar configuração do restaurante:**
```bash
POST /api/projectconfiguration/restaurant-template
{
  "projectId": 1001,
  "projectName": "Restaurante Bella Vista",
  "maxReservations": 10
}
```

2. **Criar múltiplas reservas para o mesmo horário:**
```bash
# Primeira reserva
POST /api/agenda
{
  "title": "Reserva - Mesa 1",
  "description": "Família Silva - 4 pessoas",
  "startDate": "2024-01-15T19:00:00",
  "duration": 120,
  "status": "Confirmado",
  "projectId": 1001,
  "userId": 1
}

# Segunda reserva (mesmo horário)
POST /api/agenda
{
  "title": "Reserva - Mesa 2", 
  "description": "Casal Santos - 2 pessoas",
  "startDate": "2024-01-15T19:00:00",
  "duration": 120,
  "status": "Confirmado",
  "projectId": 1001,
  "userId": 2
}

# ... até 10 reservas simultâneas
```

3. **Tentativa de 11ª reserva será rejeitada:**
```bash
# Esta reserva falhará
POST /api/agenda
{
  "title": "Reserva - Mesa 11",
  "description": "Grupo Oliveira - 6 pessoas", 
  "startDate": "2024-01-15T19:00:00",
  "duration": 120,
  "status": "Confirmado",
  "projectId": 1001,
  "userId": 11
}

# Resposta: 400 Bad Request
# "O limite máximo de 10 evento(s) simultâneo(s) para este projeto já foi atingido no horário 15/01/2024 19:00."
```