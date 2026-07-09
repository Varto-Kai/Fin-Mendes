# Spec — Módulo 2: Persistência

**Status:** Documentação do estado atual + correção de segurança em escopo (credencial exposta).
**Projeto de origem:** `ControleFinanceiro.Api` (pastas `Data/`, `Migrations/`) + `appsettings.json`

## 1. Propósito

Persistir `Wallet` e `Pix` (definidos no Módulo 1 — Domínio) em um banco PostgreSQL real via
Entity Framework Core, para que os dados sobrevivam a reinicializações da API.

## 2. Estado atual (confirmado via leitura do projeto)

### `AppDbContext` (`Data/AppDbContext.cs`)
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Pix> Pixes { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
}
```
Mapeamento direto das duas entidades do domínio, sem configuração adicional (sem `Fluent API`, sem
`Data Annotations` além do que já existe nas classes).

### Migration aplicada: `20260609003318_InitialCreate`
Cria duas tabelas no PostgreSQL:

| Tabela | Colunas |
|---|---|
| `Pixes` | `Id` (identity, PK), `Amount` (numeric), `Category` (text, not null) |
| `Wallets` | `Id` (identity, PK), `DailyLimit` (numeric), `DailySpent` (numeric), `ProjectedBalance` (numeric) |

Nenhuma foreign key entre `Pixes` e `Wallets` — são tabelas independentes (reflete o `WebhooksController`
atual, que busca `Wallets.FirstOrDefault()` sem relacionar com o `Pix` salvo).

### Pacotes (`ControleFinanceiro.Api.csproj`)
- `Npgsql.EntityFrameworkCore.PostgreSQL` v10.0.2
- `Microsoft.EntityFrameworkCore.Design` v10.0.8
- Target framework: `net10.0`

### Aplicação de migrations
**Decisão confirmada:** manual, por design. O `Program.cs` **não** chama `Database.Migrate()` no
startup. O desenvolvedor roda `dotnet ef database update` manualmente. Isso é intencional — o usuário
trabalha sempre no mesmo ambiente de desenvolvimento fixo, então a automação de migration no startup
não é necessária. **Isto não é um débito técnico, é uma decisão de projeto.**

## 3. Problema de segurança encontrado e correção em escopo

**Achado:** `appsettings.json` continha a connection string com a senha do PostgreSQL em texto puro:
```json
"DefaultConnection": "Host=localhost;Database=ControleFinanceiroDb;Username=postgres;Password=S1lentenemy!"
```

**Correção definida (em escopo desta spec):**
1. Remover a senha real de `appsettings.json`, deixando apenas a estrutura sem credencial sensível:
   ```json
   "DefaultConnection": "Host=localhost;Database=ControleFinanceiroDb;Username=postgres"
   ```
2. Configurar `dotnet user-secrets` no projeto `ControleFinanceiro.Api` para guardar a senha real
   localmente (fora do controle de versão), via:
   ```bash
   dotnet user-secrets init --project ControleFinanceiro.Api
   dotnet user-secrets set "ConnectionStrings:DefaultConnection:Password" "SUA_SENHA_REAL" --project ControleFinanceiro.Api
   ```
   (O .NET faz merge automático de `user-secrets` sobre `appsettings.json` em ambiente `Development`,
   sem precisar de código adicional no `Program.cs`.)
3. **Ação recomendada (fora do escopo técnico, mas registrada):** trocar a senha `S1lentenemy!` no
   PostgreSQL, já que ela ficou exposta em texto puro nesta conversa e no arquivo lido do Drive. Não é
   uma ação de código — é uma ação manual do usuário no `pgAdmin`/servidor Postgres.
4. Escopo explicitamente **não** incluído: publicar o projeto no GitHub. Usuário confirmou que não
   pretende subir o repositório por enquanto — a proteção via `user-secrets` é para reduzir risco local,
   não para viabilizar publicação pública.

## 4. Critério de aceite desta spec

- [x] `AppDbContext`, migration e pacotes documentados fielmente.
- [x] Decisão de migration manual registrada como decisão de projeto (não gap).
- [x] Plano de correção da credencial exposta definido.
- [ ] (Pendente do usuário, no ambiente de dev) `appsettings.json` atualizado sem senha.
- [ ] (Pendente do usuário, no ambiente de dev) `user-secrets` configurado e testado com `dotnet run`.
- [ ] (Recomendado, fora de escopo técnico) Senha do Postgres rotacionada.
