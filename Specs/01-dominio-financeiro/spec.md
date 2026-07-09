# Spec — Módulo 1: Domínio Financeiro

**Status:** Documentação fiel ao código existente (retrofit). Nenhuma regra de negócio foi alterada nesta spec.
**Projeto de origem:** `ControleFinanceiro.Domain`
**Testado por:** `ControleFinanceiro.Tests`

## 1. Propósito

Este módulo contém as regras de negócio puras do sistema: cálculo de orçamento mensal (`Budget`) e
processamento de uma transação Pix contra a carteira do dia (`Tracker`). Não depende de banco de dados,
API ou qualquer infraestrutura externa — é testável 100% em memória.

## 2. Modelos de dados

### `Wallet` (`Models/Wallet.cs`)
| Campo | Tipo | Descrição |
|---|---|---|
| `Id` | `int` | Chave primária (uso futuro em persistência) |
| `DailyLimit` | `decimal` | Limite de gasto permitido no dia |
| `DailySpent` | `decimal` | Quanto já foi gasto no dia |
| `ProjectedBalance` | `decimal` | Saldo projetado até o fim do ciclo |

### `Pix` (`Models/Pix.cs`)
| Campo | Tipo | Descrição |
|---|---|---|
| `Id` | `int` | Chave primária |
| `Amount` | `decimal` | Valor da transação |
| `Category` | `string` | Categoria/descrição (default: `string.Empty`) |

### `BudgetResult` (`Models/BudgetResult.cs`)
| Campo | Tipo | Descrição |
|---|---|---|
| `Available` | `decimal` | `income - fixedCosts` |
| `DailyLimit` | `decimal` | `Available / daysLeft` |

### `TrackerResult` (`Models/TrackerResult.cs`)
| Campo | Tipo | Descrição |
|---|---|---|
| `DailySpent` | `decimal` | Novo total gasto no dia após a transação |
| `Overspent` | `decimal` | Quanto excedeu o limite diário (0 se não excedeu) |
| `NewBalance` | `decimal` | Saldo projetado após a transação |
| `AlertTriggered` | `bool` | `true` se o limite diário foi ultrapassado |

## 3. Comportamento especificado

### `Budget.Calculate(income, fixedCosts, daysLeft)` → `BudgetResult`
```
Available  = income - fixedCosts
DailyLimit = Available / daysLeft
```
Sem validação de entrada nesta classe (ver §5 — a validação de `daysLeft <= 0` existe hoje só na camada de API, não aqui).

**Caso testado (contrato confirmado):**
- `income=5000, fixedCosts=2000, daysLeft=30` → `Available=3000, DailyLimit=100`

### `Tracker.Process(pix)` → `TrackerResult`
```
newSpent   = wallet.DailySpent + pix.Amount
overspent  = 0
newBalance = wallet.ProjectedBalance
alert      = false

se newSpent > wallet.DailyLimit:
    overspent  = newSpent - wallet.DailyLimit
    newBalance = wallet.ProjectedBalance - overspent
    alert      = true
```

**Ponto importante do comportamento atual:** `NewBalance` só é reduzido quando há estouro de limite
(`overspent`). Um gasto dentro do limite diário não reduz `ProjectedBalance` neste código. Isso é
documentado como comportamento atual, não como requisito desejado (ver §5).

**Caso testado (contrato confirmado):**
- `wallet={DailyLimit:100, DailySpent:0, ProjectedBalance:500}`, `pix.Amount=150`
  → `DailySpent=150, Overspent=50, NewBalance=450, AlertTriggered=true`

## 4. Cobertura de testes atual

| Teste | Arquivo | Cobre |
|---|---|---|
| `Calculate_GeneratesLimits` | `BudgetTests.cs` | Caminho feliz do `Budget.Calculate` |
| `Process_OverLimit_Alerts` | `TrackerTests.cs` | Caminho de estouro de limite no `Tracker.Process` |

Não há teste para: caminho onde o gasto **não** excede o limite (`alert=false`).

## 5. Fora de escopo / débito técnico conhecido

Estes pontos foram identificados ao ler o código, mas **não serão alterados nesta spec** — ficam registrados
para uma spec futura de refinamento do domínio:

1. **`Budget.Calculate` não valida `daysLeft <= 0`.** Se chamado diretamente (fora do `BudgetController`,
   que hoje faz essa validação), `daysLeft=0` causa `DivideByZeroException` (divisão de `decimal` por zero
   lança exceção, diferente de `double`).
2. **`Budget.Calculate` não valida `fixedCosts > income`.** Retorna `Available` e `DailyLimit` negativos
   silenciosamente.
3. **`Tracker.Process` não valida `pix.Amount` negativo** (ex.: estorno/reembolso). Matematicamente o
   valor apenas subtrai de `newSpent`, sem tratamento especial — pode gerar `DailySpent` negativo.
4. **`NewBalance` não é reduzido por gastos dentro do limite diário** — só reflete o valor excedente
   quando há estouro (ver §3). Isso pode não refletir a intenção real de "saldo projetado".
5. **Nenhum teste cobre o caminho `AlertTriggered=false`.**

## 6. Critério de aceite desta spec

- [x] Toda classe do domínio documentada com fidelidade ao código-fonte lido em `2026-07-07`.
- [x] Casos de teste existentes mapeados.
- [x] Lacunas conhecidas registradas sem alteração de comportamento.
