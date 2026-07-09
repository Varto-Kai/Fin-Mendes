# Spec — Módulo 5: Integração Mercado Pago

**Status:** Substituição do mock por integração real + validação de autenticidade em escopo.
**Projeto de origem:** `ControleFinanceiro.Api` (`Services/MercadoPagoService.cs`,
`Controllers/WebhooksController.cs`)
**Pré-requisito:** Token de produção antigo revogado/regenerado (ação urgente do Módulo 3, U3.1).

## 1. Propósito

Substituir o valor mockado (`45.50m`) usado hoje para pagamentos do Mercado Pago por uma consulta real
à API deles, validando que a notificação realmente veio do Mercado Pago antes de processar.

## 2. Estado atual (confirmado via leitura do projeto)

`MercadoPagoService.cs` já tem `ConsultarPagamentoAsync(long paymentId)`, que faz `GET
/v1/payments/{paymentId}` e retorna o corpo da resposta como `string` bruta — mas esse método **não é
chamado** pelo `WebhooksController` hoje; o controller usa `45.50m` fixo.

O Access Token está hardcoded na classe (tratado no Módulo 3 como ação urgente de segurança).

## 3. Mudanças em escopo nesta spec

### 3.1 Mover o token para configuração segura
Token deixa de ser hardcoded. Passa a vir de `IConfiguration`, injetada no `MercadoPagoService` via
construtor, lido de `MercadoPago:AccessToken` — configurado localmente via:
```bash
dotnet user-secrets set "MercadoPago:AccessToken" "SEU_NOVO_TOKEN" --project ControleFinanceiro.Api
```
Mesmo padrão adotado no Módulo 2 para a senha do Postgres.

### 3.2 Validação de assinatura do webhook (`x-signature`)
O Mercado Pago envia os headers `x-signature` e `x-request-id` em toda notificação, permitindo validar
que ela realmente veio deles, usando uma **chave secreta de webhook** (diferente do Access Token —
gerada separadamente no painel, em Webhooks → "Assinatura secreta").

**Comportamento especificado:** o `WebhooksController`, ao receber uma notificação com `banco =
mercadopago`, deve validar a assinatura antes de processar. Se inválida ou ausente, retornar
`401 Unauthorized`.

⚠️ **Nota de implementação:** o algoritmo exato de montagem do "manifest" (string usada para gerar o
HMAC) deve ser confirmado na documentação oficial do Mercado Pago no momento da implementação — APIs de
assinatura podem mudar de versão. Este documento especifica o *comportamento esperado* (rejeitar
notificação sem assinatura válida), não o algoritmo byte-a-byte, que deve ser verificado contra a doc
oficial vigente durante T5.x.

A chave secreta do webhook será guardada como `MercadoPago:WebhookSecret`, também via `user-secrets`.

### 3.3 Consulta real ao pagamento, com verificação de status
Ao receber `data.id` no payload, o controller chama `MercadoPagoService.ConsultarPagamentoAsync`.

**Mudança de design:** o método passa a retornar um objeto tipado (não mais `string` bruta), por
exemplo:
```csharp
public record MercadoPagoPaymentResult(decimal Amount, string Description, string Status);
```
Extraído do JSON de resposta: `transaction_amount` → `Amount`; `description` → `Description` (fallback
`"Mercado Pago Pagamento {id}"` se vazio); `status` → `Status`.

**Regra de processamento:**
- Se `Status == "approved"` → processa normalmente (cria `Pix`, chama `Tracker`, salva).
- Se `Status != "approved"` (`pending`, `rejected`, etc.) → retorna `200 OK` **sem processar** (evita
  contar pagamento que ainda não foi confirmado; se for aprovado depois, o Mercado Pago dispara uma
  nova notificação de webhook, que será processada normalmente nesse momento).

### 3.4 Tratamento de erro na consulta
Se `ConsultarPagamentoAsync` falhar (API do MP fora do ar, token inválido, timeout), o controller
retorna `502 Bad Gateway` com mensagem indicando falha na consulta ao Mercado Pago — não deixa a
exceção estourar como `500` genérico.

## 4. Fluxo completo após esta spec

```
1. Recebe POST /api/webhooks/mercadopago/pix
2. Valida assinatura (x-signature) → 401 se inválida
3. Extrai data.id
4. Consulta MercadoPagoService.ConsultarPagamentoAsync(id)
   - Falha → 502 Bad Gateway
   - Sucesso, Status != "approved" → 200 OK, sem processar
   - Sucesso, Status == "approved" → segue fluxo normal (Pix → Tracker → salvar → 200 OK)
```

## 5. Critério de aceite desta spec

- [x] Estado atual do `MercadoPagoService` documentado.
- [x] Plano de migração do token para `user-secrets` definido.
- [x] Comportamento de validação de assinatura especificado (algoritmo a confirmar na doc oficial).
- [x] Regra de status do pagamento (`approved` vs demais) definida.
- [x] Tratamento de erro de consulta (`502`) definido.
- [ ] (Pendente — ambiente de dev) Token novo configurado via `user-secrets`.
- [ ] (Pendente — ambiente de dev) Chave secreta do webhook obtida no painel e configurada via
      `user-secrets`.
- [ ] (Pendente — ambiente de dev) `MercadoPagoService` refatorado para usar `IConfiguration` e retornar
      `MercadoPagoPaymentResult`.
- [ ] (Pendente — ambiente de dev) Validação de assinatura implementada, conferida contra doc oficial.
- [ ] (Pendente — ambiente de dev) `WebhooksController` atualizado para chamar a consulta real e aplicar
      a regra de status.
- [ ] (Pendente — ambiente de dev) Teste de ponta a ponta com um Pix real de centavos, incluindo
      conferência do saldo salvo no PostgreSQL.
