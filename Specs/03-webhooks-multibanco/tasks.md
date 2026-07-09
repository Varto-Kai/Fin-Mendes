# Tasks — Módulo 3: Webhooks Multi-banco

## 🚨 Urgente (separado do fluxo normal — fazer quando houver tempo dedicado)
- [ ] **U3.1** — Revogar/regenerar o Access Token do Mercado Pago exposto em `MercadoPagoService.cs`
      no painel de desenvolvedores (Credenciais de produção).

## Tarefas normais
- [x] **T3.1** — Ler `WebhookController.cs`, `BudgetController.cs`, `MercadoPagoService.cs`,
      `InterBankService.cs`, `PixWebhookPayload.cs`, `BudgetRequest.cs` do Google Drive do usuário.
- [x] **T3.2** — Identificar exposição do token do Mercado Pago (registrado em U3.1).
- [x] **T3.3** — Documentar tradução de payload por banco (Inter vs Mercado Pago).
- [x] **T3.4** — Registrar gaps de idempotência e autenticidade, atribuindo a specs futuras.
- [x] **T3.5** — Definir abordagem de tratamento de payload malformado (`TryGetProperty` + `400`).
- [ ] **T3.6** — *(Pendente — ambiente de dev)* Renomear `WebhookController.cs` para
      `WebhooksController.cs`.
- [ ] **T3.7** — *(Pendente — ambiente de dev)* Implementar validação de campos obrigatórios por banco,
      retornando `400 Bad Request` com mensagem clara em vez de deixar `GetProperty` estourar `500`.
- [ ] **T3.8** — *(Pendente — ambiente de dev)* Testar manualmente com payload malformado (ex.: Inter
      sem `valor`, Mercado Pago sem `data.id`) e confirmar que a resposta agora é `400` com mensagem
      legível, e não `500`.

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados pelo usuário. T3.6–T3.8 confirmados quando o usuário estiver
no ambiente de desenvolvimento. U3.1 é ação de segurança urgente e independente do cronograma deste
módulo.
