# E1-T04 — Contrato IMessageSource e gravação idempotente na caixa de entrada

| Campo | Valor |
|---|---|
| Status | Feito |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T02 |
| Branch | `feat/e1-t04-contrato-e-caixa-de-entrada` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Existe o contrato `IMessageSource` e um serviço que grava as mensagens de uma fonte na caixa de entrada sem duplicar e avança o checkpoint na mesma transação.

## 3. Contexto atual
`InboundMessage` (`WaMessageId` único, `Status` Received/Processed/Ignored/Failed, `Attempts`, `LastError`, `RawPayload`, `MediaPath`, `Transcript`), `Expense` mínima (`SourceMessageId` único) e `Checkpoint` (`Source`, `Position` opaca) em `src/ControleGastos/Data/` (E1-T01, feita em `net8.0`). Não há contrato de fonte nem serviço de gravação.

## 4. Escopo

### Dentro
- `IMessageSource`, `SourceMessage`, `MessageBatch`.
- `InboxWriter`: grava o lote, trata a violação do índice único de `WaMessageId` como "já existe" (idempotente) e atualiza o `Checkpoint` da fonte na mesma transação.
- Fonte falsa em memória para os testes.

### Fora
- Fonte real do relé (T05); mídia (T06); processamento (T08); laço (T09).

## 5. Especificação
- ADR-004 (colado): `IMessageSource { Name; PullAsync(checkpoint, max, ct) → (mensagens, próximo checkpoint); OpenMediaAsync(mediaRef, ct) }`, com `SourceMessage(WaMessageId, From, Type, Timestamp, Text?, MediaRef?)`. "O chamador grava na caixa e só então avança o `Checkpoint`, na mesma transação. O processador lê só da caixa."
- Teste de cenário obrigatório (ADR-004): matar o processo entre a busca e a gravação, sem pular nem duplicar.
- O texto da mensagem e o `MediaRef` precisam caber no `RawPayload` ou em coluna nova (se faltar coluna, migration pequena).
- Datas em UTC com `Kind=Utc` ao ler.

## 6. Passos de implementação
1. Criar o contrato e os `record`s em `src/ControleGastos/Messaging/`.
2. Criar `InboxWriter` com `GastosDbContext`: em uma transação, insere as novas, ignora as que já existem e grava o `Checkpoint`.
3. Decidir onde guardar o texto da mensagem (campo novo ou dentro do `RawPayload`) e, se criar campo, gerar migration.
4. Fonte falsa para testes.
5. Testes (seção 8).

## 7. Critérios de aceite
- [x] CA-1: Dado um lote com mensagens novas, então todas ficam na caixa com `Status = Received` e o `Checkpoint` guarda a posição devolvida.
- [x] CA-2: Dado o mesmo lote gravado duas vezes, então não há duplicata nem erro.
- [x] CA-3: Dado um lote com uma mensagem já existente e outra nova, então só a nova é inserida e o checkpoint avança.
- [x] CA-4: Dada uma falha no meio da gravação, então nada é gravado e o checkpoint não avança.
- [x] CA-5: Dado um processo interrompido entre a busca e a gravação, então a próxima execução busca de novo a partir do checkpoint antigo sem perder mensagens.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Mapeamento `SourceMessage` → `InboundMessage` |
| Integração (banco) | Sim | CA-1 a CA-5 contra SQLite em arquivo temporário |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface.

## 10. Pronto da tarefa
- [x] Critérios de aceite atendidos, com evidência
- [x] Testes obrigatórios passando (saída real nos comentários)
- [x] Revisão aprovada (N2: a cada tarefa)
- [x] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [x] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- Contrato e gravação idempotente ← ADR-004; `01-escopo.md §6` E1 ("Pronta quando" 2: não duplica nem pula)

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
- 2026-12-18: iniciada.
- 2026-12-18: evidência: build 0 avisos/0 erros; `dotnet test`: 22 aprovados, 0 falhas (14 anteriores + 8 novos). Revisor: APROVADO, sem bloqueantes.
- 2026-12-18: decisões: `Text` e `MediaRef` em colunas novas nullable (migration `AddMessageTextAndMediaRef`); idempotência por consulta prévia dos `WaMessageId` (sem capturar a violação do índice, que fica como rede de segurança; válido com um único escritor, o laço da T09; se houver mais de um escritor, capturar a violação); conversor global de `DateTime` grava UTC e lê com `Kind=Utc` (valor `Unspecified` é tratado como local: as fontes devem entregar UTC); `ProductVersion` do snapshot passou a 10.0.16.
- 2026-12-18: feito — contrato `IMessageSource` e gravação idempotente com checkpoint na mesma transação.
