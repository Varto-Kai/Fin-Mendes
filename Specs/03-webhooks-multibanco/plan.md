# Plan — Módulo 3: Webhooks Multi-banco

## Decisão de escopo
Renomear arquivo do controller + tratamento de payload malformado. Idempotência e autenticidade ficam
fora (gaps registrados). Mock do Mercado Pago permanece (Módulo 5 trata da integração real).

## Estrutura de arquivos
```
ControleFinanceiro.Api/
├── Controllers/
│   ├── WebhookController.cs      # RENOMEAR → WebhooksController.cs
│   └── BudgetController.cs       # (Módulo 4, não mexer aqui)
└── Models/
    └── PixWebhookPayload.cs      # DTO do Inter, hoje sem uso real (controller lê via JsonElement)
```

**Observação:** `PixWebhookPayload.cs` existe mas não é mais usado pelo `WebhooksController` atual —
o controller migrou para receber `JsonElement` genérico para suportar múltiplos bancos. Este DTO ficou
órfão. Não será removido nesta spec (fora de escopo), mas fica registrado como observação para uma
limpeza futura de código morto.

## Mudança de código: tratamento de payload malformado

**Abordagem:** usar `TryGetProperty` em vez de `GetProperty`, retornando `400 Bad Request` com mensagem
específica de qual campo faltou e de qual banco era esperado.

Pseudo-lógica (a implementação real será feita quando o código for editado no ambiente do usuário):
```
se banco == "inter":
    se não payload.TryGetProperty("tipo", out tipoProp):
        retornar 400 "Campo 'tipo' ausente no payload do Inter"
    se não payload.TryGetProperty("valor", out valorProp):
        retornar 400 "Campo 'valor' ausente no payload do Inter"
    se não payload.TryGetProperty("descricao", out descProp):
        retornar 400 "Campo 'descricao' ausente no payload do Inter"
    ... validação de tipo == "DEBITO" continua igual

se banco == "mercadopago":
    se não payload.TryGetProperty("data", out dataProp)
       ou não dataProp.TryGetProperty("id", out idProp):
        retornar 400 "Campo 'data.id' ausente no payload do Mercado Pago"
```

## Dependências
Nenhuma dependência nova — `System.Text.Json.JsonElement.TryGetProperty` já faz parte do BCL usado
atualmente (`JsonElement.GetProperty`).

## Riscos
| Risco | Mitigação |
|---|---|
| Token do Mercado Pago exposto continua ativo até o usuário revogar | Ação urgente documentada em `spec.md`, fora do fluxo normal de tasks |
| Renomear arquivo pode quebrar referências implícitas (nenhuma no C#, mas verificar `.csproj`/glob includes) | `.csproj` usa glob padrão do SDK (`<Compile Include="**/*.cs">` implícito), renomear arquivo não requer edição do `.csproj` |
