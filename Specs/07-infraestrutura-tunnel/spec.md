# Spec — Módulo 7: Infraestrutura de Túnel (ngrok com dev domain fixo)

**Status:** Substituição da configuração instável do ngrok por dev domain fixo gratuito.
**Decisão revisada:** Cloudflare Tunnel foi descartado — exigiria domínio próprio, fora de cogitação
por restrição financeira do usuário. O ngrok resolveu o problema de URL variável nativamente em 2026.

## 1. Propósito

Eliminar o problema raiz do teste de 1 centavo que falhou: a URL pública do ngrok mudava a cada
reinício do túnel (plano gratuito), quebrando o cadastro de webhook no Mercado Pago e, futuramente, no
Inter (Módulo 6).

## 2. Descoberta que mudou o escopo deste módulo

Pesquisa feita durante esta sessão confirmou: desde 2026, **toda conta gratuita do ngrok recebe
automaticamente um "dev domain"** — um subdomínio fixo do tipo `seu-nome-unico.ngrok-free.dev` que
**não muda** entre reinícios do túnel, ao contrário do domínio aleatório padrão
(`https://9490551445c1.ngrok-free.app`, que muda a cada `ngrok http` novo). Isso está disponível sem
custo e sem necessidade de domínio próprio.

## 3. Mudanças em escopo nesta spec

### 3.1 Obter e configurar o dev domain fixo
1. Acessar o dashboard do ngrok (`dashboard.ngrok.com`) → seção de domínios → localizar o dev domain
   já atribuído automaticamente à conta (`ngrok-free.dev`).
2. Criar um arquivo de configuração local `ngrok.yml` (fora do controle de versão, mesmo padrão de
   segurança dos Módulos 2/5/6 — nunca commitar tokens):
   ```yaml
   version: "3"
   agent:
       authtoken: SEU_AUTHTOKEN
   endpoints:
     - name: controle-financeiro
       url: https://SEU-DEV-DOMAIN.ngrok-free.dev
       upstream:
         url: 5003
   ```
3. Iniciar o túnel com:
   ```bash
   ngrok start controle-financeiro --config ngrok.yml
   ```
   (Sintaxe exata do `ngrok.yml` v3 a confirmar contra a documentação vigente do ngrok no momento da
   implementação — o formato de config evoluiu nos últimos anos.)

### 3.2 Início do túnel: mantém-se manual
Consistente com a decisão do Módulo 2 (migrations manuais) — o usuário trabalha sempre no mesmo
ambiente de desenvolvimento fixo, então não há necessidade de automatizar o início do ngrok como
serviço do Windows. Continua sendo um comando rodado manualmente no terminal ao começar a trabalhar no
projeto.

### 3.3 Atualização única dos cadastros de webhook
Com a URL agora fixa, os seguintes cadastros são atualizados **uma última vez**:
- Painel do Mercado Pago → Webhooks → URL de produção → `https://SEU-DEV-DOMAIN.ngrok-free.dev/api/webhooks/mercadopago/pix`
- `POST /api/inter/registrar-webhook` (Módulo 6) → chamado uma vez com a mesma URL fixa + rota do Inter

Depois dessa atualização, reiniciar o túnel (fechar e abrir o terminal do ngrok) não quebra mais a
integração — diferente do comportamento observado anteriormente.

## 4. Fora de escopo

- Cloudflare Tunnel — descartado nesta spec por exigir domínio próprio.
- Domínio customizado pago do ngrok (plano Hobbyist, `seu-nome.ngrok.app`) — não necessário, o dev
  domain gratuito já resolve o problema.
- Início automático do túnel como serviço do sistema operacional — mantido manual.

## 5. Critério de aceite desta spec

- [x] Causa raiz da falha do teste de 1 centavo identificada (URL variável do plano gratuito antigo).
- [x] Solução gratuita (dev domain) identificada e documentada.
- [x] Decisão de manter início manual do túnel registrada.
- [ ] (Pendente — ambiente de dev) Dev domain localizado no dashboard do ngrok.
- [ ] (Pendente — ambiente de dev) `ngrok.yml` criado localmente (fora do Git/Drive, contém authtoken).
- [ ] (Pendente — ambiente de dev) Túnel iniciado com o dev domain fixo, testado com
      `GET /swagger` pelo link fixo.
- [ ] (Pendente — ambiente de dev) Webhook do Mercado Pago atualizado com a URL fixa.
- [ ] (Pendente — ambiente de dev, requer Módulo 6 T6.12 concluído) Webhook do Inter registrado com a
      URL fixa via `POST /api/inter/registrar-webhook`.
- [ ] (Pendente — ambiente de dev) Teste de ponta a ponta: reiniciar o túnel (fechar/abrir terminal) e
      confirmar que a URL continua a mesma e o webhook continua funcionando sem reconfiguração.
