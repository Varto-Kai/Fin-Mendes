# Fin-Mendes 💰

Aplicação de controle financeiro pessoal/familiar com integração bancária em tempo real.

## 📋 Estrutura do Projeto

```
├── ControleFinanceiro.Api/       # API REST (.NET 10)
│   ├── Controllers/               # Endpoints (Budget, Webhook)
│   ├── Services/                  # Integrações (MercadoPago, Inter)
│   ├── Models/                    # DTOs e Payloads
│   ├── Data/                      # DbContext e Migrations
│   ├── Program.cs                 # Configuração e startup
│   └── appsettings.json           # Configurações
│
├── ControleFinanceiro.Domain/    # Camada de Negócio
│   ├── Models/                    # Entidades (Wallet, Pix, etc)
│   └── Services/                  # Lógica de negócio (Budget, Tracker)
│
├── ControleFinanceiro.Tests/     # Testes Unitários
│   └── Services/                  # Testes dos serviços
│
└── Specs/                         # Documentação técnica
    ├── 01-dominio-financeiro/     # Definição de entidades e regras
    ├── 02-persistencia/           # Estratégia de banco de dados
    ├── 03-webhooks-multibanco/    # Integração de transações
    ├── 04-orcamento-api/          # API de orçamentos
    ├── 05-integracao-mercadopago/ # Pagamentos com Mercado Pago
    ├── 06-integracao-inter/       # Pagamentos com Inter
    └── 07-infraestrutura-tunnel/  # Setup de deploy e túnel
```

## 🚀 Funcionalidades

- ✅ Controle de carteiras (wallets)
- ✅ Rastreamento de transações Pix
- ✅ Orçamentos (budgets) com monitoramento
- ✅ Webhooks para bancos multibanco
- ✅ Integração Mercado Pago
- ✅ Integração Inter
- ✅ Acesso via túnel seguro

## 🛠️ Stack Técnico

- **Backend:** .NET 10 com ASP.NET Core
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Testes:** xUnit + Coverlet
- **Integrações:** MercadoPago SDK, Inter API

## 📦 Como Executar

### Requisitos
- .NET 10 SDK
- PostgreSQL 13+
- Git

### Desenvolvimento

```bash
# Clone o repositório
git clone https://github.com/Varto-Kai/Fin-Mendes.git
cd FinancasMendes

# Restaure as dependências
dotnet restore

# Execute as migrations
cd ControleFinanceiro.Api
dotnet ef database update

# Inicie a aplicação
dotnet run

# Acesse em http://localhost:5000
```

### Testes

```bash
cd ControleFinanceiro.Tests
dotnet test
```

## 📚 Documentação

Veja a pasta [Specs/](./Specs/) para:
- Especificações técnicas
- Planos de implementação
- Tasks e checklist de desenvolvimento

## 🔐 Variáveis de Ambiente

```env
ConnectionStrings__DefaultConnection=Host=localhost;Database=ControleFinanceiroDb;Username=postgres;Password=<sua_senha>
MercadoPago__AccessToken=<seu_token>
Inter__ClientId=<seu_client_id>
Inter__ClientSecret=<seu_client_secret>
```

## 👤 Autor

Victor Mendes - [GitHub](https://github.com/Varto-Kai)

## 📄 Licença

MIT
