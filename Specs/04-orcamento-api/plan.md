# Plan — Módulo 4: Orçamento API

## Decisão de escopo
Uma única mudança de código: validação de `FixedCosts > Income` na camada de API. Nenhuma mudança no
domínio. Gap de reset de `DailySpent` registrado, não resolvido.

## Estrutura de arquivos
```
ControleFinanceiro.Api/
├── Controllers/
│   └── BudgetController.cs      # ALTERAR: adicionar validação FixedCosts > Income
└── Models/
    └── BudgetRequest.cs          # sem alteração
```

## Mudança de código: validação de entrada

Pseudo-lógica (implementação real no ambiente do usuário):
```
[HttpPost("setup")]
SetupBudget(BudgetRequest request):
    se request.DaysLeft <= 0:
        retornar 400 "Os dias restantes devem ser maiores que zero."   # já existe
    se request.FixedCosts > request.Income:                            # NOVO
        retornar 400 "FixedCosts não pode ser maior que Income."
    ... resto do fluxo continua igual
```

Mensagens seguem o padrão de clareza por campo já adotado no Módulo 3 (§3.2 da spec do Módulo 3).

## Dependências
Nenhuma dependência nova.

## Riscos
| Risco | Mitigação |
|---|---|
| Confundir esta validação com correção do domínio (Módulo 1, gap §5.2) | Deixar explícito no `spec.md` que o domínio continua sem validação — só a API valida |
| Gap de reset de `DailySpent` pode surpreender o usuário em uso real no meio do mês | Registrado explicitamente em `spec.md` §5, não corrigido nesta iteração |
