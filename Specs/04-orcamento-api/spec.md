# Spec — Módulo 4: Orçamento API

**Status:** Documentação do estado atual + validação de entrada adicional em escopo.
**Projeto de origem:** `ControleFinanceiro.Api` (`Controllers/BudgetController.cs`,
`Models/BudgetRequest.cs`)

## 1. Propósito

Permitir configurar o orçamento mensal (renda, custos fixos, dias restantes), calcular o limite diário
via `Budget.Calculate` (Módulo 1) e persistir o resultado na `Wallet` (Módulo 2), para que o
`WebhooksController` (Módulo 3) use um limite real em vez de valores fixos "fake".

## 2. Estado atual (confirmado via leitura do projeto)

### Rota
```
POST /api/budget/setup
```

### `BudgetRequest` (DTO de entrada)
| Campo | Tipo |
|---|---|
| `Income` | `decimal` |
| `FixedCosts` | `decimal` |
| `DaysLeft` | `int` |

### Fluxo
```
1. Valida DaysLeft <= 0 → 400 Bad Request
2. Budget.Calculate(Income, FixedCosts, DaysLeft) → BudgetResult
3. Busca Wallet (primeira encontrada)
   - Se não existir: cria nova com DailyLimit/ProjectedBalance calculados, DailySpent = 0
   - Se existir: atualiza DailyLimit/ProjectedBalance, RESETA DailySpent = 0
4. Salva no banco (SaveChanges)
5. Retorna 200 OK com SaldoDisponivelTotal e LimiteDiarioCalculado
```

## 3. Mudança em escopo nesta spec

### 3.1 Validação de `FixedCosts > Income`
**Problema atual:** não há validação — um `FixedCosts` maior que `Income` gera `Available` e
`DailyLimit` negativos, salvos silenciosamente na carteira.

**Correção:** adicionar validação na API, retornando `400 Bad Request` com mensagem clara
(ex.: `"FixedCosts não pode ser maior que Income"`) antes de chamar `Budget.Calculate`. Segue o mesmo
padrão de mensagem clara por campo adotado no Módulo 3, para consistência entre controllers. O domínio
(`Budget.Calculate`) permanece congelado — a validação vive só na camada de API.

## 4. Premissas arquiteturais documentadas (não são gaps)

1. **Carteira única (single-wallet).** `Wallets.FirstOrDefault()` assume que existe no máximo uma
   carteira no sistema — não há conceito de usuário/múltiplas carteiras. Consistente com a mesma
   suposição feita pelo `WebhooksController` (Módulo 3). Isso é adequado para um app de uso pessoal.

## 5. Fora de escopo / gaps conhecidos (registrados, não resolvidos aqui)

1. **Reset de `DailySpent` a cada reconfiguração de orçamento.** Se `/api/budget/setup` for chamado no
   meio do ciclo (ex.: ajustar renda no dia 15), o gasto já realizado no mês é descartado (`DailySpent`
   volta a zero). Isso é uma decisão de regra de negócio — como tratar reconfiguração no meio do
   ciclo —, não uma validação de entrada. Fica registrado para uma spec futura de refinamento do
   domínio financeiro (mesma categoria dos gaps do Módulo 1, §5).

## 6. Critério de aceite desta spec

- [x] Rota, DTO e fluxo documentados fielmente.
- [x] Premissa de carteira única documentada como decisão arquitetural, não gap.
- [x] Gap de reset de `DailySpent` registrado para spec futura.
- [ ] (Pendente — ambiente de dev) Validação de `FixedCosts > Income` implementada com mensagem clara.
- [ ] (Pendente — ambiente de dev) Teste manual: enviar `FixedCosts > Income` no Swagger e confirmar
      `400` com mensagem legível.
