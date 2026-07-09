# Plan — Módulo 2: Persistência

## Decisão de escopo
Documentação do estado atual (`AppDbContext`, migrations, pacotes) + correção pontual de segurança
(remoção de credencial em texto puro). Nenhuma mudança de schema, nenhuma automação de migration.

## Estrutura de arquivos (confirmada via leitura do projeto)
```
ControleFinanceiro.Api/
├── ControleFinanceiro.Api.csproj
├── appsettings.json                  # ALTERAR: remover senha em texto puro
├── Data/
│   └── AppDbContext.cs
└── Migrations/
    ├── 20260609003318_InitialCreate.cs
    ├── 20260609003318_InitialCreate.Designer.cs
    └── AppDbContextModelSnapshot.cs
```

## Mudanças de código nesta iteração

### `appsettings.json`
**Antes:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=ControleFinanceiroDb;Username=postgres;Password=S1lentenemy!"
}
```
**Depois:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=ControleFinanceiroDb;Username=postgres"
}
```

### Configuração local (fora do código, feita via terminal — user-secrets)
```bash
dotnet user-secrets init --project ControleFinanceiro.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection:Password" "SUA_NOVA_SENHA" --project ControleFinanceiro.Api
```

**Observação técnica importante:** o formato de `user-secrets` acima usa notação de sub-chave
(`ConnectionStrings:DefaultConnection:Password`), o que **não substitui automaticamente** a connection
string inteira — o .NET faz merge de configuração por chave, não por string completa. Isso significa que
o `appsettings.json` precisa ficar com a connection string **sem** o parâmetro `Password=...`, e o EF
Core / Npgsql precisa que a senha seja injetada via um mecanismo que concatene os dois. **Alternativa
mais simples e tecnicamente correta:** guardar a connection string **inteira** (com senha) como um único
segredo:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=ControleFinanceiroDb;Username=postgres;Password=SUA_NOVA_SENHA" --project ControleFinanceiro.Api
```
Isso sobrescreve completamente a chave `ConnectionStrings:DefaultConnection` vinda do `appsettings.json`
quando em ambiente `Development` — sem precisar de nenhuma mudança no `Program.cs`.

## Dependências
Nenhuma dependência nova. `user-secrets` já vem embutido no SDK do .NET (comando `dotnet user-secrets`).

## Riscos e mitigação
| Risco | Mitigação |
|---|---|
| Senha já exposta nesta conversa e no Drive | Rotacionar a senha no PostgreSQL (ação manual do usuário) |
| Esquecer de rodar `user-secrets set` na próxima máquina | Documentado em `tasks.md` como passo obrigatório de setup |
| Ambiente `Production` não usa `user-secrets` (só `Development`) | Fora de escopo — projeto ainda não tem pipeline de produção definido |
