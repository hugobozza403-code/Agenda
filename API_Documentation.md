# Documentação da API de Agenda

## Visão Geral

Esta API permite gerenciar eventos de uma agenda, incluindo operações de criação, leitura, atualização e exclusão (CRUD) de eventos. A API utiliza MongoDB como banco de dados e implementa validações para evitar conflitos de horários.

## URL Base

- **Desenvolvimento**: `http://localhost:5195`
- **HTTPS**: `https://localhost:7015`
- **Base Path**: `/api/agenda`

## Swagger/OpenAPI

A documentação interativa está disponível em: `http://localhost:5195/swagger`

## Modelo de Dados

### Evento

```json
{
  "id": "string (ObjectId MongoDB - 24 caracteres)",
  "title": "string (obrigatório)",
  "description": "string (obrigatório)",
  "startDate": "datetime (ISO 8601)",
  "endDate": "datetime (calculado automaticamente)",
  "duration": "number (duração em minutos)",
  "status": "string (obrigatório)",
  "projectId": "number (obrigatório)",
  "userId": "number (obrigatório)",
  "extraAttributes": {
    "chave1": "valor1",
    "chave2": "valor2"
  }
}
```

### Campos Obrigatórios
- `title`: Título do evento
- `description`: Descrição do evento
- `startDate`: Data e hora de início
- `duration`: Duração em minutos
- `status`: Status do evento
- `projectId`: ID do projeto (número positivo)
- `userId`: ID do usuário (número positivo)

### Campos Opcionais
- `extraAttributes`: Atributos adicionais (dicionário chave-valor)

### Campos Calculados
- `endDate`: Calculado automaticamente como `startDate + duration`
- `id`: Gerado automaticamente pelo MongoDB

## Endpoints

### 1. Listar Todos os Eventos

**GET** `/api/agenda`

**Descrição**: Retorna todos os eventos cadastrados.

**Resposta de Sucesso (200)**:
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "title": "Reunião de Projeto",
    "description": "Discussão sobre o andamento do projeto",
    "startDate": "2024-01-15T14:00:00Z",
    "endDate": "2024-01-15T15:00:00Z",
    "duration": 60,
    "status": "Agendado",
    "projectId": 1,
    "userId": 123,
    "extraAttributes": {
      "sala": "A101",
      "participantes": "5"
    }
  }
]
```

### 2. Buscar Evento por ID

**GET** `/api/agenda/{id}`

**Parâmetros**:
- `id` (path): ID do evento (string de 24 caracteres)

**Resposta de Sucesso (200)**:
```json
{
  "id": "507f1f77bcf86cd799439011",
  "title": "Reunião de Projeto",
  "description": "Discussão sobre o andamento do projeto",
  "startDate": "2024-01-15T14:00:00Z",
  "endDate": "2024-01-15T15:00:00Z",
  "duration": 60,
  "status": "Agendado",
  "projectId": 1,
  "userId": 123,
  "extraAttributes": {}
}
```

**Resposta de Erro (404)**:
```json
{
  "message": "Evento não encontrado"
}
```

### 3. Buscar Eventos por Projeto

**GET** `/api/agenda/project/{projectId}`

**Parâmetros**:
- `projectId` (path): ID do projeto (number)

**Resposta de Sucesso (200)**:
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "title": "Reunião de Projeto",
    "description": "Discussão sobre o andamento do projeto",
    "startDate": "2024-01-15T14:00:00Z",
    "endDate": "2024-01-15T15:00:00Z",
    "duration": 60,
    "status": "Agendado",
    "projectId": 1,
    "userId": 123,
    "extraAttributes": {}
  }
]
```

**Resposta de Erro (404)**:
```json
{
  "message": "Nenhum evento encontrado para este projeto"
}
```

### 4. Buscar Eventos por Usuário

**GET** `/api/agenda/user/{userId}`

**Parâmetros**:
- `userId` (path): ID do usuário (number)

**Resposta de Sucesso (200)**:
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "title": "Reunião de Projeto",
    "description": "Discussão sobre o andamento do projeto",
    "startDate": "2024-01-15T14:00:00Z",
    "endDate": "2024-01-15T15:00:00Z",
    "duration": 60,
    "status": "Agendado",
    "projectId": 1,
    "userId": 123,
    "extraAttributes": {}
  }
]
```

### 5. Buscar Eventos por Atributo Extra

**GET** `/api/agenda/extra-attribute/{key}/{value}`

**Descrição**: Retorna todos os eventos que possuem um atributo extra específico com o valor informado.

**Parâmetros**:
- `key` (path): Chave do atributo extra (string)
- `value` (path): Valor do atributo extra (string)

**Exemplo de Uso**:
- `/api/agenda/extra-attribute/Contact/999832173127` - Busca eventos com Contact = "999832173127"
- `/api/agenda/extra-attribute/sala/A101` - Busca eventos com sala = "A101"

**Resposta de Sucesso (200)**:
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "title": "Reunião de Projeto",
    "description": "Discussão sobre o andamento do projeto",
    "startDate": "2024-01-15T14:00:00Z",
    "endDate": "2024-01-15T15:00:00Z",
    "duration": 60,
    "status": "Agendado",
    "projectId": 1,
    "userId": 123,
    "extraAttributes": {
      "Contact": "999832173127",
      "sala": "A101"
    }
  }
]
```

**Resposta de Erro (404)**:
```json
{
  "message": "Nenhum evento encontrado com Contact=999832173127"
}
```

**Resposta de Erro (400) - Parâmetros Inválidos**:
```json
{
  "message": "A chave do atributo extra não pode ser nula ou vazia."
}
```

### 6. Criar Novo Evento

**POST** `/api/agenda`

**Headers**:
```
Content-Type: application/json
```

**Body**:
```json
{
  "title": "Nova Reunião",
  "description": "Reunião para discutir novos requisitos",
  "startDate": "2024-01-16T10:00:00Z",
  "duration": 90,
  "status": "Agendado",
  "projectId": 1,
  "userId": 123,
  "extraAttributes": {
    "sala": "B202",
    "tipo": "presencial"
  }
}
```

**Resposta de Sucesso (201)**:
```json
{
  "id": "507f1f77bcf86cd799439012",
  "title": "Nova Reunião",
  "description": "Reunião para discutir novos requisitos",
  "startDate": "2024-01-16T10:00:00Z",
  "endDate": "2024-01-16T11:30:00Z",
  "duration": 90,
  "status": "Agendado",
  "projectId": 1,
  "userId": 123,
  "extraAttributes": {
    "sala": "B202",
    "tipo": "presencial"
  }
}
```

**Resposta de Erro (400) - Dados Inválidos**:
```json
{
  "message": "O ID do usuário deve ser um valor positivo."
}
```

**Resposta de Erro (409) - Conflito de Horário**:
```json
{
  "message": "Já existe um evento para este usuário e projeto no mesmo horário do novo evento. ID=507f1f77bcf86cd799439011, Title=Reunião Existente, StartDate=16/01/2024 10:00."
}
```

### 7. Atualizar Evento

**PUT** `/api/agenda/{id}`

**Parâmetros**:
- `id` (path): ID do evento (string de 24 caracteres)

**Headers**:
```
Content-Type: application/json
```

**Body**:
```json
{
  "title": "Reunião Atualizada",
  "description": "Descrição atualizada",
  "startDate": "2024-01-16T14:00:00Z",
  "duration": 120,
  "status": "Confirmado",
  "projectId": 1,
  "userId": 123,
  "extraAttributes": {
    "sala": "C303"
  }
}
```

**Resposta de Sucesso (200)**:
```json
{
  "title": "Reunião Atualizada",
  "description": "Descrição atualizada",
  "startDate": "2024-01-16T14:00:00Z",
  "duration": 120,
  "status": "Confirmado",
  "projectId": 1,
  "userId": 123,
  "extraAttributes": {
    "sala": "C303"
  }
}
```

**Resposta de Erro (404)**:
```json
{
  "message": "Evento não encontrado"
}
```

### 8. Excluir Evento

**DELETE** `/api/agenda/{id}`

**Parâmetros**:
- `id` (path): ID do evento (string de 24 caracteres)

**Resposta de Sucesso (204)**:
```
No Content
```

**Resposta de Erro (404)**:
```json
{
  "message": "Evento não encontrado"
}
```

## Validações e Regras de Negócio

### 1. Validação de Conflitos de Horário

A API implementa duas validações principais:

#### Mesmo Horário Exato
- Não é permitido criar eventos com o mesmo horário de início (hora e minuto) para o mesmo usuário e projeto.

#### Sobreposição de Horários
- Não é permitido criar eventos que se sobreponham com eventos existentes para o mesmo usuário e projeto.
- A validação considera o período completo do evento (startDate até endDate).

### 2. Validações de Entrada

- `userId` e `projectId` devem ser números positivos
- `id` deve ter exatamente 24 caracteres (formato ObjectId do MongoDB)
- Campos obrigatórios não podem ser nulos ou vazios

## Códigos de Status HTTP

- **200 OK**: Operação realizada com sucesso
- **201 Created**: Recurso criado com sucesso
- **204 No Content**: Recurso excluído com sucesso
- **400 Bad Request**: Dados de entrada inválidos
- **404 Not Found**: Recurso não encontrado
- **409 Conflict**: Conflito de horário detectado

## Exemplos de Uso com JavaScript/Fetch

### Listar Todos os Eventos
```javascript
const response = await fetch('http://localhost:5195/api/agenda');
const eventos = await response.json();
console.log(eventos);
```

### Criar Novo Evento
```javascript
const novoEvento = {
  title: 'Reunião de Sprint',
  description: 'Planejamento da próxima sprint',
  startDate: '2024-01-17T09:00:00Z',
  duration: 60,
  status: 'Agendado',
  projectId: 1,
  userId: 123
};

const response = await fetch('http://localhost:5195/api/agenda', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify(novoEvento)
});

if (response.ok) {
  const eventoCreated = await response.json();
  console.log('Evento criado:', eventoCreated);
} else {
  const error = await response.json();
  console.error('Erro:', error.message);
}
```

### Atualizar Evento
```javascript
const eventoAtualizado = {
  title: 'Reunião de Sprint - Atualizada',
  description: 'Planejamento da próxima sprint com novos requisitos',
  startDate: '2024-01-17T10:00:00Z',
  duration: 90,
  status: 'Confirmado',
  projectId: 1,
  userId: 123
};

const response = await fetch('http://localhost:5195/api/agenda/507f1f77bcf86cd799439012', {
  method: 'PUT',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify(eventoAtualizado)
});

if (response.ok) {
  const evento = await response.json();
  console.log('Evento atualizado:', evento);
}
```

### Excluir Evento
```javascript
const response = await fetch('http://localhost:5195/api/agenda/507f1f77bcf86cd799439012', {
  method: 'DELETE'
});

if (response.status === 204) {
  console.log('Evento excluído com sucesso');
}
```

## CORS

A API está configurada para aceitar requisições de qualquer origem durante o desenvolvimento (`WithOrigins("*")`).

## Observações Importantes

1. **Formato de Data**: Use o formato ISO 8601 (ex: `2024-01-15T14:00:00Z`)
2. **IDs MongoDB**: Os IDs são strings de 24 caracteres hexadecimais
3. **Duração**: Sempre em minutos
4. **EndDate**: É calculado automaticamente e não deve ser enviado nas requisições
5. **Validações**: A API valida conflitos de horário automaticamente
6. **ExtraAttributes**: Campo flexível para atributos personalizados

## Troubleshooting

### Erro 409 - Conflito de Horário
Verifique se não há eventos existentes no mesmo horário ou que se sobreponham para o mesmo usuário e projeto.

### Erro 400 - Dados Inválidos
Verifique se todos os campos obrigatórios estão preenchidos e se os tipos de dados estão corretos.

### Erro 404 - Não Encontrado
Verifique se o ID do evento está correto e se o evento realmente existe no banco de dados.