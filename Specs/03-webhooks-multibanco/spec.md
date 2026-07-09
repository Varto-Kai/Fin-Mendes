# Spec — Módulo 3: Webhooks Multi-banco

**Status:** Documentação do estado atual + correções pontuais de robustez em escopo.
**Projeto de origem:** `ControleFinanceiro.Api` (`Controllers/WebhookController.cs` → renomear para
`WebhooksController.cs`)

## 🚨 Ação Urgente (fora do fluxo normal de tasks — tratar quando houver tempo dedicado)

Ao ler os arquivos deste módulo, foi encontrado um **Access Token de produção do Mercado Pago exposto
em texto puro** no arquivo `Services/MercadoPagoService.cs`:
```csharp
var accessToken = "APP_USR-544816362185990-060821-acec9f65174185d45f5249d0f3a76ae6-3459078463";
```
Esse token dá acesso à API de produção da conta real do Mercado Pago do usuário e está exposto nesta
conversa e no arquivo lido do Google Drive.

**Ação necessária (não é tarefa de código, é ação manual no painel do Mercado Pago):**
1. Acessar o painel de desenvolvedores do Mercado Pago → Credenciais de produção.
2. Revogar/regenerar o Access Token exposto.
3. Guardar o novo token de forma segura (será formalizado como `user-secret` no Módulo 5, seguindo o
   mesmo padrão adotado no Módulo 2 para o Postgres).

Esta ação **não bloqueia** o restante deste módulo, mas deve ser feita assim que o usuário tiver um
tempo dedicado para isso.

## 1. Propósito

Receber notificações de Pix de múltiplos bancos/PSPs numa única rota HTTP, traduzindo o formato
específico de cada provedor para o modelo de domínio comum (`Pix`), sem que o `Tracker` (Módulo 1)
precise saber de onde veio a notificação.

## 2. Estado atual (confirmado via leitura do projeto)

### Rota
```
POST /api/webhooks/{banco}/pix
```
`{banco}` é lido dinamicamente da URL (`inter` ou `mercadopago`, case-insensitive via `.ToLower()`).

### Tradução de payload por banco

**Inter** — payload já vem "mastigado":
```json
{ "tipo": "DEBITO", "valor": 150.00, "descricao": "Supermercado", ... }
```
Regra: rejeita (`400`) se `tipo != "DEBITO"`. Usa `valor` e `descricao` diretamente.

**Mercado Pago** — payload enxuto, exige consulta adicional:
```json
{ "action": "payment.created", "data": { "id": "9988776655" } }
```
Regra: extrai `data.id`. **Estado atual: valor é mockado em `45.50m`** (chamada real ao
`MercadoPagoService.ConsultarPagamentoAsync` ainda não é usada — ver Módulo 5).

**Banco desconhecido:** retorna `400 Bad Request` com mensagem informativa.

### Fluxo após tradução (comum aos dois bancos)
```
1. Cria Pix { Amount = valorCobrado, Category = descricaoDaCompra }
2. Busca Wallet (primeira encontrada, ou cria uma com valores fixos se não existir)
3. Tracker.Process(pix) — aplica regras do Módulo 1
4. Salva Pix e Wallet no banco (Módulo 2)
5. Retorna 200 OK com resumo (mensagem, descrição, alerta, novo gasto diário)
```

## 3. Mudanças em escopo nesta spec

### 3.1 Renomear arquivo do controller
`Controllers/WebhookController.cs` → `Controllers/WebhooksController.cs` (nome do arquivo passa a
bater com o nome da classe `WebhooksController`). Sem mudança de comportamento.

### 3.2 Tratamento de payload malformado
**Problema atual:** `payload.GetProperty("tipo")`, `payload.GetProperty("valor")`,
`payload.GetProperty("data").GetProperty("id")` lançam exceção não tratada se a propriedade não existir,
resultando em `500 Internal Server Error` sem mensagem útil.

**Correção:** substituir `GetProperty` por `TryGetProperty`, validando a presença de cada campo esperado
antes de acessá-lo. Se faltar um campo obrigatório, retornar `400 Bad Request` com mensagem indicando
qual campo está ausente e de qual banco era esperado.

Campos obrigatórios por banco:
- **Inter:** `tipo`, `valor`, `descricao`
- **Mercado Pago:** `data.id`

## 4. Fora de escopo / gaps conhecidos (registrados, não resolvidos aqui)

1. **Idempotência.** Notificações duplicadas (reenvio do banco) processam o mesmo Pix mais de uma vez.
   Resolver isso exige guardar um identificador externo (`transacao_id`/`payment_id`) no modelo `Pix`,
   o que é uma mudança de schema — tratar em spec futura dedicada a confiabilidade de webhooks.
2. **Autenticidade da notificação.** Não há validação de que a requisição realmente veio do banco
   (Mercado Pago tem header `x-signature`; Inter usa mTLS). Tratado nas specs de integração bancária
   específicas: Módulo 5 (Mercado Pago) e Módulo 6 (Inter).
3. **Mock do Mercado Pago (`45.50m`)** — substituição pela consulta real: Módulo 5.

## 5. Critério de aceite desta spec

- [x] Rota e tradução de payload por banco documentadas fielmente.
- [x] Ação urgente de segurança (token exposto) registrada separadamente.
- [x] Gaps de idempotência e autenticidade registrados e atribuídos a specs futuras.
- [ ] (Pendente — ambiente de dev) Arquivo renomeado para `WebhooksController.cs`.
- [ ] (Pendente — ambiente de dev) `GetProperty` substituído por `TryGetProperty` com retorno `400` claro.
- [ ] (Pendente — ação manual, urgente) Token do Mercado Pago revogado/regenerado.
