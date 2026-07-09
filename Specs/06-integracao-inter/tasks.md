# Tasks — Módulo 6: Integração Banco Inter (mTLS)

- [x] **T6.1** — Confirmar estado atual do `InterBankService.cs` (não utilizado por nenhum controller).
- [x] **T6.2** — Confirmar ausência de certificado `.pfx` real e de credenciais configuradas.
- [x] **T6.3** — Definir migração de configuração para `user-secrets`.
- [x] **T6.4** — Decidir modelo reativo (registro de webhook) em vez de consulta ativa de extrato.
- [x] **T6.5** — Especificar endpoint administrativo de registro.
- [ ] **T6.6** — *(Pendente — ambiente de dev)* Criar `.gitignore` com `Certificates/*.pfx`.
- [ ] **T6.7** — *(Pendente — ambiente de dev)* Gerar certificado `.pfx` no Internet Banking PJ do
      Inter (Configurações → Aplicações → Nova Aplicação).
- [ ] **T6.8** — *(Pendente — ambiente de dev)* Configurar `user-secrets` com as 4 chaves do Inter.
- [ ] **T6.9** — *(Pendente — ambiente de dev)* Refatorar `InterBankService` para usar
      `IConfiguration`.
- [ ] **T6.10** — *(Pendente — ambiente de dev)* Ajustar `ObterTokenAsync` para extrair o
      `access_token` do JSON de resposta (hoje retorna corpo cru).
- [ ] **T6.11** — *(Pendente — ambiente de dev)* Implementar `RegistrarWebhookAsync`, confirmando
      rota/verbo/corpo na documentação oficial vigente da API Pix do Inter.
- [ ] **T6.12** — *(Pendente — ambiente de dev)* Criar `InterAdminController` com
      `POST /api/inter/registrar-webhook`.
- [ ] **T6.13** — *(Pendente — ambiente de dev, requer Módulo 7 concluído)* Registrar a URL fixa do
      Cloudflare Tunnel como webhook, chamando o endpoint administrativo uma única vez.
- [ ] **T6.14** — *(Pendente — ambiente de dev)* Teste de ponta a ponta: Pix real de centavos via
      Inter → conferir `Pixes`/`Wallets` no pgAdmin.

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados. T6.6–T6.12 podem ser feitos independentemente do Módulo 7;
T6.13 depende do Módulo 7 estar concluído (precisa da URL fixa).
