# Spec — Módulo 6: Integração Banco Inter (mTLS)

**Status:** Estado atual documentado + implementação do uso real do serviço em escopo.
**Projeto de origem:** `ControleFinanceiro.Api` (`Services/InterBankService.cs`)

## 1. Propósito

Autenticar com a API do Banco Inter via mTLS (certificado `.pfx`) e registrar a URL de webhook do
sistema junto ao Inter, para que notificações reais de Pix cheguem em `/api/webhooks/inter/pix`
(rota já existente, Módulo 3) sem depender de cadastro manual em painel visual (o Inter não tem
painel de cadastro de webhook como o Mercado Pago — é feito via chamada de API).

## 2. Estado atual (confirmado via leitura do projeto)

`InterBankService.cs` existe, mas **nenhum controller o utiliza hoje**. Contém:
- Construtor que tenta carregar `Certificates/seu-certificado-inter.pfx` com senha hardcoded
  (`"senha-do-certificado"`), com `try/catch` que só loga aviso se falhar (não impede o app de subir).
- `ObterTokenAsync(clientId, clientSecret)` — monta requisição OAuth2 `client_credentials` com escopos
  `extrato.read webhook.read webhook.write`, chama `POST /oauth/v2/token`, retorna o corpo cru da
  resposta como `string`.

Nenhum arquivo `.pfx` real existe no projeto ainda. Nenhum `client_id`/`client_secret` real foi
configurado em lugar nenhum.

## 3. Mudanças em escopo nesta spec

### 3.1 Configuração segura (mesmo padrão dos Módulos 2 e 5)
Mover para `user-secrets`:
- `Inter:ClientId`
- `Inter:ClientSecret`
- `Inter:CertificateFileName` (nome do arquivo `.pfx` dentro de `Certificates/`)
- `Inter:CertificatePassword`

```bash
dotnet user-secrets set "Inter:ClientId" "SEU_CLIENT_ID" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:ClientSecret" "SEU_CLIENT_SECRET" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:CertificateFileName" "certificado-inter.pfx" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:CertificatePassword" "SENHA_REAL_DO_PFX" --project ControleFinanceiro.Api
```

### 3.2 `.gitignore` preventivo
Ainda sem repositório Git público (confirmado pelo usuário), mas criado por hábito de segurança:
```
Certificates/*.pfx
```
Impede que o certificado seja commitado acidentalmente caso o projeto vá para o Git no futuro.

### 3.3 Registro do webhook via API (uso real do serviço)
**Decisão de design:** o Banco Inter não tem painel visual de cadastro de webhook (diferente do
Mercado Pago) — o cadastro é feito chamando a própria API deles. Nesta spec, adicionamos um método
`RegistrarWebhookAsync(string webhookUrl, string chavePix)` ao `InterBankService`, que:
1. Obtém um token via `ObterTokenAsync` (usando client id/secret internos, lidos da configuração).
2. Chama o endpoint de registro de webhook do Inter, passando a URL pública do sistema.

⚠️ **Nota de implementação:** o endpoint exato (rota, verbo HTTP, formato do corpo) deve ser
confirmado na documentação oficial do Banco Inter (Pix API v2/v3) no momento da implementação — esta
spec especifica o *comportamento esperado* (registrar programaticamente a URL de webhook), não o
contrato de API byte-a-byte.

**Consulta de extrato (alternativa B da discussão original):** registrada como possibilidade futura,
não implementada nesta spec — a decisão foi priorizar o modelo reativo (webhook), consistente com a
arquitetura já usada para o Mercado Pago.

### 3.4 Endpoint administrativo para disparar o registro
Como o registro de webhook não acontece automaticamente a cada notificação (é uma configuração feita
uma vez, ou toda vez que a URL pública mudar), adicionamos uma rota administrativa simples:
```
POST /api/inter/registrar-webhook
Body: { "webhookUrl": "https://...", "chavePix": "..." }
```
Chama `InterBankService.RegistrarWebhookAsync`. Não requer autenticação adicional nesta spec (é uma
rota de uso pessoal, chamada manualmente pelo próprio usuário via Swagger).

**Nota de sinergia com o Módulo 7:** como o Módulo 7 troca o ngrok por Cloudflare Tunnel com **URL
fixa**, essa rota administrativa só precisa ser chamada **uma vez** (não a cada reinício do túnel,
como seria necessário com ngrok gratuito).

## 4. Autenticidade das notificações recebidas
Diferente do Mercado Pago (que usa header `x-signature`), o Inter garante autenticidade via mTLS **na
conexão de saída deles para o seu webhook** — ou seja, a garantia de segurança está do lado de quem
registra (você, com seu certificado, ao chamar a API deles), não em um header que o
`WebhooksController` precise validar na entrada. Não é necessário replicar a lógica de assinatura do
Módulo 5 aqui.

## 5. Critério de aceite desta spec

- [x] Estado atual do `InterBankService` documentado (não utilizado hoje).
- [x] Plano de configuração segura via `user-secrets` definido.
- [x] Decisão de implementar registro de webhook via API (não consulta de extrato).
- [x] Endpoint administrativo especificado.
- [ ] (Pendente — ambiente de dev) `.gitignore` criado.
- [ ] (Pendente — ambiente de dev) Certificado `.pfx` real obtido no Internet Banking PJ do Inter.
- [ ] (Pendente — ambiente de dev) `user-secrets` configurado com as 4 chaves do Inter.
- [ ] (Pendente — ambiente de dev) `InterBankService` refatorado para usar `IConfiguration`.
- [ ] (Pendente — ambiente de dev) `RegistrarWebhookAsync` implementado, endpoint confirmado na doc
      oficial do Inter.
- [ ] (Pendente — ambiente de dev) Endpoint administrativo `POST /api/inter/registrar-webhook` criado.
- [ ] (Pendente — ambiente de dev) Teste de ponta a ponta com Pix real de centavos via Inter.
