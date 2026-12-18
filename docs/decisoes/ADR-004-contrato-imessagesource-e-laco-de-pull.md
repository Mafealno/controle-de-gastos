# ADR-004 — Contrato IMessageSource e laço de busca a cada 10 s

| Campo | Valor |
|---|---|
| Situação | Ativa |
| Data | 2026-12-18 |
| Etapa | 3 · Solução |

## Contexto
O processador de gastos não pode depender de quem entrega as mensagens (relé hoje; fonte direta ou outra amanhã). A T01 já tem `InboundMessage` (`WaMessageId` único) e `Checkpoint` por `Source` com posição opaca.

## Opções consideradas
1. **Contrato mínimo de pull com checkpoint local; sem ack no contrato.**
2. Contrato com push/eventos ou notificação (long-poll, WebSocket): engenharia demais para ~300 mensagens/mês.

## Decisão
`IMessageSource { Name; PullAsync(checkpoint, max, ct) → (mensagens, próximo checkpoint); OpenMediaAsync(mediaRef, ct) }`, com `SourceMessage(WaMessageId, From, Type, Timestamp, Text?, MediaRef?)`. O chamador grava na caixa e só então avança o `Checkpoint`, na mesma transação. O processador lê só da caixa. Busca a cada 10 s (configurável) com `PeriodicTimer`, drenando em lotes; na subida, recupera de imediato; erro de rede: log e nova tentativa com backoff até 60 s; timeout curto no `HttpClient`.

## Por quê
Cada iteração recupera tudo, inclusive depois de hibernação, sem detectar que o PC acordou. 10 s dá ~8.600 requisições/dia, dentro das 100 mil do plano gratuito.

## Consequências
- Teste de cenário obrigatório: matar o processo entre a busca e a gravação, sem pular nem duplicar.
- `seq` do D1 com `INTEGER PRIMARY KEY AUTOINCREMENT`.
- Uma fonte direta futura vira outra implementação do mesmo contrato.
