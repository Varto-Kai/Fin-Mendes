# Plan — Módulo 1: Domínio Financeiro

## Decisão de escopo
Retrofit puro. Nenhuma linha de código do domínio será alterada nesta iteração — a spec documenta o
que existe. Mudanças de comportamento (ver `spec.md` §5) ficam reservadas para uma spec futura
(ex.: `08-refinamento-dominio`, a criar quando o projeto priorizar isso).

## Estrutura de arquivos (confirmada via leitura do projeto)
```
ControleFinanceiro.Domain/
├── ControleFinanceiro.Domain.csproj
├── Models/
│   ├── Wallet.cs
│   ├── Pix.cs
│   ├── BudgetResult.cs
│   └── TrackerResult.cs
└── Services/
    ├── Budget.cs
    └── Tracker.cs

ControleFinanceiro.Tests/
├── ControleFinanceiro.Tests.csproj
└── Services/
    ├── BudgetTests.cs
    └── TrackerTests.cs
```

## Dependências
- `ControleFinanceiro.Domain`: nenhuma dependência externa (POCO puro).
- `ControleFinanceiro.Tests`: xUnit.

## Ação nesta iteração
Nenhuma ação de código. Este módulo serve como **linha de base congelada** — qualquer spec futura de
outro módulo (ex. Persistência, Webhooks) deve referenciar este contrato e não pode assumir comportamento
diferente do documentado em `spec.md` sem abrir uma spec de mudança explícita.

## Riscos identificados para módulos downstream
- O `WebhooksController` (Módulo 3) e `BudgetController` (Módulo 4) consomem este domínio. Qualquer
  validação de entrada (ex. `daysLeft <= 0`) que hoje existe *fora* do domínio precisa estar documentada
  explicitamente nas specs desses módulos, já que o domínio em si não protege contra isso.
