# Tasks — Módulo 4: Orçamento API

- [x] **T4.1** — Ler `BudgetController.cs` e `BudgetRequest.cs` do Google Drive do usuário.
- [x] **T4.2** — Identificar ausência de validação `FixedCosts > Income`.
- [x] **T4.3** — Documentar premissa de carteira única como decisão arquitetural.
- [x] **T4.4** — Registrar gap de reset de `DailySpent` no meio do ciclo.
- [ ] **T4.5** — *(Pendente — ambiente de dev)* Implementar validação `FixedCosts > Income` retornando
      `400 Bad Request` com mensagem clara, antes da chamada a `Budget.Calculate`.
- [ ] **T4.6** — *(Pendente — ambiente de dev)* Testar manualmente no Swagger: enviar
      `{ "income": 1000, "fixedCosts": 2000, "daysLeft": 30 }` e confirmar `400` com mensagem legível
      (hoje resultaria em `DailyLimit` negativo salvo silenciosamente).

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados pelo usuário. T4.5–T4.6 confirmados quando o usuário estiver
no ambiente de desenvolvimento.
