# Plan — Módulo 7: Infraestrutura de Túnel (ngrok com dev domain fixo)

## Decisão de escopo
Resolver o problema de URL variável usando o recurso gratuito "dev domain" do ngrok, descartando
Cloudflare Tunnel (exigiria domínio próprio pago). Nenhuma mudança na API em si — é puramente
configuração de infraestrutura local.

## Estrutura de arquivos
```
FinancasMendes/                              # raiz da solução, fora dos projetos .NET
└── ngrok.yml                                # CRIAR — nunca commitar (contém authtoken)
```

## Passos de configuração (fora do código C#)

1. Login no dashboard do ngrok (`dashboard.ngrok.com`).
2. Localizar o dev domain já atribuído (Cloud Edge → Domains, ou tela inicial de "Getting Started").
3. Criar `ngrok.yml` na raiz do projeto (`FinancasMendes/`), com o `authtoken` já configurado
   anteriormente (Módulo original — `ngrok config add-authtoken`) e o dev domain fixo.
4. Rodar:
   ```bash
   ngrok start controle-financeiro --config ngrok.yml
   ```
5. Confirmar no terminal do ngrok que a URL exibida em "Forwarding" é a mesma sempre, mesmo após
   fechar e reabrir o túnel.

## Atualização dos cadastros de webhook (uma única vez)
- Mercado Pago: painel → Webhooks → substituir URL antiga por
  `https://SEU-DEV-DOMAIN.ngrok-free.dev/api/webhooks/mercadopago/pix`.
- Inter: chamar `POST /api/inter/registrar-webhook` (Módulo 6) com a mesma URL fixa (rota
  `/api/webhooks/inter/pix`).

## Dependências
Nenhuma dependência de código. Apenas configuração do ngrok (já instalado, conforme conversa
original) e um arquivo `ngrok.yml` novo.

## Riscos
| Risco | Mitigação |
|---|---|
| Sintaxe do `ngrok.yml` pode ter mudado de versão desde o treinamento deste agente | Confirmar contra `ngrok config check` ou documentação oficial vigente ao implementar |
| `ngrok.yml` commitado por engano expõe o `authtoken` | Adicionar ao `.gitignore` já criado no Módulo 6, incluindo também `ngrok.yml` |
| Dev domain pode não ter sido atribuído ainda (conta muito nova) | Verificar no dashboard; se ausente, contatar suporte do ngrok ou verificar se precisa de ação manual de ativação |
