# Tasks — Módulo 2: Persistência

- [x] **T2.1** — Ler `AppDbContext.cs`, migration `InitialCreate` e `ControleFinanceiro.Api.csproj`
      diretamente do Google Drive do usuário.
- [x] **T2.2** — Identificar exposição de credencial em texto puro no `appsettings.json`.
- [x] **T2.3** — Documentar decisão: migrations continuam manuais (decisão de projeto, não gap).
- [x] **T2.4** — Definir mecanismo de correção via `dotnet user-secrets`.
- [ ] **T2.5** — *(Pendente — requer ambiente de dev)* Editar `appsettings.json` removendo a senha,
      deixando só a estrutura sem credencial.
- [ ] **T2.6** — *(Pendente — requer ambiente de dev)* Rodar:
      ```bash
      dotnet user-secrets init --project ControleFinanceiro.Api
      dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=ControleFinanceiroDb;Username=postgres;Password=SUA_NOVA_SENHA" --project ControleFinanceiro.Api
      ```
- [ ] **T2.7** — *(Pendente — requer ambiente de dev)* Rodar `dotnet run --project ControleFinanceiro.Api`
      e confirmar que a API ainda conecta ao banco normalmente (prova de que o merge de configuração
      funcionou).
- [ ] **T2.8** — *(Recomendado, ação manual do usuário, fora do código)* Trocar a senha `S1lentenemy!`
      no servidor PostgreSQL via pgAdmin, já que ficou exposta em texto puro nesta conversa.

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados pelo usuário. T2.5–T2.7 confirmados quando o usuário estiver
no ambiente de desenvolvimento original. T2.8 é recomendação de segurança, não bloqueia o restante do
projeto.
