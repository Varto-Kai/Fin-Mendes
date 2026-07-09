# Tasks — Módulo 5: Integração Mercado Pago

- [x] **T5.1** — Confirmar estado atual do `MercadoPagoService.cs` (método existente não usado pelo
      controller).
- [x] **T5.2** — Definir migração do token para `user-secrets`.
- [x] **T5.3** — Especificar comportamento de validação de assinatura (`x-signature`).
- [x] **T5.4** — Definir regra de processamento por `status` do pagamento.
- [x] **T5.5** — Definir tratamento de erro de consulta (`502 Bad Gateway`).
- [ ] **T5.6** — *(Pendente — requer U3.1 concluído)* Confirmar que o Access Token antigo foi
      revogado/regenerado antes de configurar o novo.
- [ ] **T5.7** — *(Pendente — ambiente de dev)* Obter a chave secreta do webhook no painel do Mercado
      Pago (Webhooks → Assinatura secreta).
- [ ] **T5.8** — *(Pendente — ambiente de dev)* Configurar `user-secrets` com `AccessToken` e
      `WebhookSecret`.
- [ ] **T5.9** — *(Pendente — ambiente de dev)* Implementar `MercadoPagoPaymentResult` e refatorar
      `ConsultarPagamentoAsync` para retorno tipado.
- [ ] **T5.10** — *(Pendente — ambiente de dev)* Implementar `ValidarAssinatura`, conferindo o
      algoritmo exato na documentação oficial vigente do Mercado Pago.
- [ ] **T5.11** — *(Pendente — ambiente de dev)* Atualizar `WebhooksController` para chamar a consulta
      real, validar assinatura e aplicar a regra de status.
- [ ] **T5.12** — *(Pendente — ambiente de dev)* Reabrir túnel (ngrok ou já Cloudflare Tunnel, conforme
      Módulo 7) e reconfigurar a URL no painel do Mercado Pago.
- [ ] **T5.13** — *(Pendente — ambiente de dev)* Teste de ponta a ponta: Pix real de centavos →
      conferir webhook processado → conferir `Pixes`/`Wallets` no pgAdmin.

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados. T5.6–T5.13 confirmados quando o usuário estiver no ambiente
de desenvolvimento, na ordem listada (T5.6 antes de T5.8, etc.).
