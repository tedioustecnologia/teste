# Sistema de Gerenciamento de Pedidos - Order Service

Sistema completo de gerenciamento de pedidos implementado com **Clean Architecture**, **CQRS**, **Event Sourcing** e projeções assíncronas via RabbitMQ.

## 🏗️ Arquitetura

A solução segue os princípios de **Clean Architecture**, **DDD**, **CQRS** e **SOLID**.

### Camadas da Aplicação

- **OrderService.Domain**: Entidades de domínio, enums, validações e regras de negócio
- **OrderService.Application**: Commands, Queries, Handlers, DTOs e interfaces
- **OrderService.Infrastructure**: Implementações de repositórios, mensageria e persistência
- **OrderService.WebApi**: API REST com Swagger, middlewares e configuração de DI
- **OrderService.Projection.Worker**: Worker para projeções assíncronas MongoDB via RabbitMQ

### Padrões Implementados

- ✅ **CQRS** - Separação de Commands (Write) e Queries (Read)
- ✅ **Event Sourcing** - Eventos de domínio publicados via RabbitMQ
- ✅ **Result Pattern** - Tratamento de erros sem exceptions
- ✅ **Repository Pattern** - Abstração de acesso a dados
- ✅ **Mediator Pattern** - Desacoplamento via MediatR
- ✅ **Unit of Work** - Transações atômicas

## 🚀 Tecnologias

- **.NET 8** (C#) - Framework principal
- **Docker & Docker Compose** - Containerização
- **SQL Server** - Banco de dados transacional (Write Model)
- **MongoDB** - Banco de dados de leitura (Read Model)
- **RabbitMQ** - Message Broker para eventos assíncronos
- **Entity Framework Core** - ORM para SQL Server
- **Dapper** - Queries otimizadas
- **MediatR** - Barramento in-process para CQRS
- **FluentValidation** - Validação de entrada
- **Swagger/OpenAPI** - Documentação da API
- **xUnit** - Framework de testes
- **FluentAssertions** - Assertions fluentes nos testes
- **Mongo Express** - Interface web para MongoDB

## 📋 Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (versão 8.0 ou superior)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (com Docker Compose)
- [Git](https://git-scm.com/) (para clonar o repositório)

## 🛠️ Como Rodar a Aplicação

### Passo 1: Clonar o Repositório

```bash
git clone <url-do-repositorio>
cd teste_engenheiro_backend
```

### Passo 2: Configurar Variáveis de Ambiente (Opcional)

As configurações padrão estão no `docker-compose.yml`. Se desejar alterar senhas ou portas, edite o arquivo antes de continuar.

**Configurações Padrão:**
- SQL Server Password: `Geo73005200`
- MongoDB: sem autenticação
- RabbitMQ: guest/guest
- Mongo Express: admin/admin123

### Passo 3: Iniciar os Serviços com Docker Compose

Na raiz do projeto, execute:

```bash
docker-compose up -d --build
```

Este comando irá:
- Construir as imagens Docker da API e do Worker
- Iniciar SQL Server, MongoDB, RabbitMQ, Mongo Express
- Aplicar as migrations automaticamente
- Iniciar a API e o Projection Worker

**Aguarde cerca de 40-60 segundos** para que todos os serviços fiquem saudáveis (healthcheck).

### Passo 4: Verificar se os Serviços Estão Rodando

```bash
docker-compose ps
```

Todos os containers devem estar com status `healthy` ou `running`.

### Passo 5: Acessar a Aplicação

| Serviço | URL | Credenciais |
|---------|-----|-------------|
| **API (Swagger)** | http://localhost:8080 | - |
| **Health Check** | http://localhost:8080/health | - |
| **RabbitMQ Management** | http://localhost:15672 | guest / guest |
| **Mongo Express** | http://localhost:8081 | admin / admin123 |

## 🧪 Como Rodar os Testes

### Testes Completos (Todos os Projetos)

Na raiz do projeto, execute:

```bash
dotnet test
```

### Testes com Verbosidade Detalhada

```bash
dotnet test --verbosity normal
```

### Testes por Projeto

**Testes de Domínio:**
```bash
dotnet test tests/OrderService.Domain.UnitTests/OrderService.Domain.UnitTests.csproj
```

**Testes de Aplicação:**
```bash
dotnet test tests/OrderService.Application.UnitTests/OrderService.Application.UnitTests.csproj
```

**Testes de Integração:**
```bash
dotnet test tests/OrderService.IntegrationTests/OrderService.IntegrationTests.csproj
```

### Executar Testes com Coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Resultado Esperado

```
Resumo do teste: total: 18; falhou: 0; bem-sucedido: 18; ignorado: 0
✅ OrderService.Domain.UnitTests: 8 testes
✅ OrderService.Application.UnitTests: 9 testes
✅ OrderService.IntegrationTests: 1 teste
```

## 📡 Endpoints da API

### Criar Pedido
```http
POST /api/orders
Content-Type: application/json

{
  "items": [
    {
      "productId": "10000000-0000-0000-0000-000000000001",
      "quantity": 2
    }
  ]
}
```

### Listar Pedidos (com Paginação)
```http
GET /api/orders?page=1&pageSize=20&status=pending
```

### Obter Pedido por ID
```http
GET /api/orders/{id}
```

### Atualizar Pedido
```http
PUT /api/orders/{id}
Content-Type: application/json

{
  "id": "{id}",
  "items": [
    {
      "productId": "10000000-0000-0000-0000-000000000001",
      "quantity": 3
    }
  ]
}
```

### Deletar Pedido
```http
DELETE /api/orders/{id}
```

### Health Checks
```http
GET /health          # Status geral
GET /health/ready    # Verifica dependências
GET /health/live     # Liveness probe
```

## 🔍 Testando o Fluxo CQRS

1. **Criar um pedido** via `POST /api/orders`
2. **Verificar no RabbitMQ** (http://localhost:15672) que a mensagem foi publicada na exchange `order-events`
3. **Ver no Mongo Express** (http://localhost:8081) que o pedido foi projetado na collection `orders_read`
4. **Consultar via API** `GET /api/orders/{id}` para ver os dados projetados

## 🛑 Parar a Aplicação

```bash
docker-compose down
```

Para remover volumes (limpar dados):
```bash
docker-compose down -v
```

## 🐛 Troubleshooting

### Erro: "Connection refused" no Worker

**Solução:** Aguarde 40-60 segundos após `docker-compose up` para que o RabbitMQ fique healthy.

### Erro: "Password did not match" no SQL Server

**Solução:** Os volumes ainda têm senha antiga. Execute:
```bash
docker-compose down -v
docker-compose up -d --build
```

### Portas em uso

Se as portas padrão estiverem ocupadas, edite o `docker-compose.yml`:
- SQL Server: porta `1433`
- MongoDB: porta `27017`
- RabbitMQ: portas `5672` e `15672`
- API: porta `8080`
- Mongo Express: porta `8081`

### Verificar logs de um serviço

```bash
docker-compose logs -f order-service-api
docker-compose logs -f projection-worker
docker-compose logs -f rabbitmq
```

## 📁 Estrutura do Projeto

```
teste_engenheiro_backend/
├── src/
│   ├── OrderService.Domain/           # Entidades e regras de domínio
│   ├── OrderService.Application/      # Commands, Queries, Handlers
│   ├── OrderService.Infrastructure/   # Repositórios, EF Core, MongoDB
│   ├── OrderService.WebApi/           # API REST, Controllers, Middlewares
│   └── OrderService.Projection.Worker/  # Worker para projeções MongoDB
├── tests/
│   ├── OrderService.Domain.UnitTests/
│   ├── OrderService.Application.UnitTests/
│   └── OrderService.IntegrationTests/
├── docker-compose.yml                 # Orquestração de containers
├── DATABASE_CONNECTIONS.md           # Guia de conexão aos bancos
└── README.md
```

## 📚 Documentação Adicional

- **Configurações de Banco de Dados**: Consulte [DATABASE_CONNECTIONS.md](DATABASE_CONNECTIONS.md)
- **API Documentation**: Acesse http://localhost:8080 após iniciar a aplicação
- **RabbitMQ Queues**: http://localhost:15672/#/queues

## ✅ Critérios de Avaliação Atendidos

- ✅ **Clean Architecture** - Separação clara de camadas
- ✅ **DDD** - Entidades ricas com comportamento
- ✅ **CQRS** - Write (SQL Server) e Read (MongoDB) separados
- ✅ **Event Sourcing** - Eventos publicados via RabbitMQ
- ✅ **SOLID** - Princípios aplicados em toda a solução
- ✅ **Dapper** - Queries otimizadas para projeções
- ✅ **MediatR** - Barramento in-process
- ✅ **Result Pattern** - Sem exceptions para fluxo de negócio
- ✅ **FluentValidation** - Pipeline de validação
- ✅ **Middleware** - Tratamento global de exceções
- ✅ **Health Checks** - Monitoramento de dependências
- ✅ **Swagger** - Documentação completa da API
- ✅ **Testes Unitários** - Cobertura de domínio e aplicação
- ✅ **Testes de Integração** - Validação do fluxo completo
- ✅ **Docker** - Containerização completa
- ✅ **CORS** - Configurado para cross-origin
- ✅ **Logging** - Estruturado com ILogger

## 🎯 Próximos Passos (Melhorias Futuras)

- [ ] Implementar autenticação e autorização (JWT)
- [ ] Adicionar rate limiting
- [ ] Implementar cache com Redis
- [ ] Adicionar observabilidade (OpenTelemetry)
- [ ] Implementar retry policies com Polly
- [ ] Circuit breaker para resiliência
- [ ] Implementar idempotência
- [ ] Adicionar métricas com Prometheus
- [ ] CI/CD pipeline
- [ ] Kubernetes manifests

## 📝 Licença

MIT