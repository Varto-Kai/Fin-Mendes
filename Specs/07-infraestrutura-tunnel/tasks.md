# Tasks — Módulo 7: Infraestrutura de Túnel (ngrok com dev domain fixo)

- [x] **T7.1** — Identificar causa raiz da falha do teste de 1 centavo (URL variável do ngrok free).
- [x] **T7.2** — Pesquisar e confirmar disponibilidade do dev domain gratuito e fixo do ngrok (2026).
- [x] **T7.3** — Descartar Cloudflare Tunnel por exigir domínio próprio (restrição financeira do
      usuário).
- [x] **T7.4** — Definir manutenção do início manual do túnel (consistente com Módulo 2).
- [ ] **T7.5** — *(Pendente — ambiente de dev)* Localizar o dev domain no dashboard do ngrok.
- [ ] **T7.6** — *(Pendente — ambiente de dev)* Criar `ngrok.yml` local com authtoken e dev domain,
      adicionar ao `.gitignore` (Módulo 6).
- [ ] **T7.7** — *(Pendente — ambiente de dev)* Iniciar túnel com `ngrok start controle-financeiro
      --config ngrok.yml` e confirmar acesso ao Swagger pela URL fixa.
- [ ] **T7.8** — *(Pendente — ambiente de dev)* Reiniciar o túnel (fechar/abrir terminal) e confirmar
      que a URL não mudou.
- [ ] **T7.9** — *(Pendente — ambiente de dev)* Atualizar webhook do Mercado Pago com a URL fixa.
- [ ] **T7.10** — *(Pendente — ambiente de dev, requer Módulo 6 concluído)* Registrar webhook do Inter
      com a URL fixa via `POST /api/inter/registrar-webhook`.
- [ ] **T7.11** — *(Pendente — ambiente de dev)* Teste de ponta a ponta final: Pix real de centavos
      (Mercado Pago e/ou Inter) após reinício do túnel, confirmando que tudo funciona sem
      reconfiguração manual de URL.

## Definição de pronto (DoD) deste módulo
Spec, plan e tasks revisados e aprovados. T7.5–T7.11 confirmados quando o usuário estiver no ambiente
de desenvolvimento. Este módulo fecha o ciclo de infraestrutura pendente desde o início do projeto.
