# E1-T08 — Processador de gastos: entender a mensagem e gravar o gasto (F04)

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | G (até 2 dias) |
| Depende de | E1-T06, E1-T07 |
| Branch | `feat/e1-t08-processador-de-gastos` (repositório criado na E1-T02) |
| Skills externas aprovadas | `openai-docs` (opcional, só se faltar documentação; aprovada em 2026-12-18) |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Cada mensagem da caixa vira um gasto com pessoa, fonte, segmento, valor, data e mensagem original, ou fica "a revisar"; número desconhecido é ignorado.

## 3. Contexto atual
`InboundMessage` (`WaMessageId` único, `Status` Received/Processed/Ignored/Failed, `Attempts`, `LastError`, `RawPayload`, `MediaPath`, `Transcript`), `Expense` mínima (`SourceMessageId` único) e `Checkpoint` (`Source`, `Position` opaca) em `src/ControleGastos/Data/` (E1-T01, feita em `net8.0`). `Expense` só tem `SourceMessageId`, `Amount` e `Description`. Transcrição (T06) e pessoas (T07) existem.

## 4. Escopo

### Dentro
- Completar `Expense`: `PersonName`, `Source`, `Segment` (nullable), `OccurredOn` (UTC), `NeedsReview` (bool); a mensagem original fica acessível pela mensagem de origem; migration.
- `ExpenseExtractor`: chama a OpenAI (modelo nano, saída estruturada em JSON) com o texto ou a transcrição, as fontes e segmentos e a data da mensagem.
- `MessageProcessor`: processa mensagens `Received` em ordem de `WaTimestamp`: número desconhecido → `Ignored`; entendido por completo → `Expense` e `Processed`; faltou fonte ou segmento, ou não entendeu → `Expense` com `NeedsReview`; falha técnica → `Attempts` e `LastError`.
- Idempotência: a restrição única de `SourceMessageId` impede dois gastos da mesma mensagem.
- Spike de qualidade: ~20 frases de exemplo, contar acertos.

### Fora
- Responder ao usuário (fora da E1); consultas (F08); correção (F13 e F16).

## 5. Especificação
- `01-escopo.md §6` E1: "Texto ou áudio (transcrito) de número cadastrado → valor, descrição, fonte e segmento, gravados sem confirmação, com a mensagem original ao lado. Quando faltar fonte ou segmento ou a mensagem não for entendida, o gasto fica gravado como 'a revisar', nunca descartado. Número não cadastrado: ignorado."
- Marcelo aceitou (2026-12-18): gasto duvidoso gravado como entendido ou "a revisar"; correção depois (F13 e F16).
- `03-solucao.md`: entendimento com OpenAI nano e saída estruturada (técnica 4,89 / total 4,83); ~3 chamadas por gasto, custo ~US$ 0,50/mês (`02-pesquisa.md`).
- Dinheiro em `decimal`; no SQLite não agregar `decimal` no banco (somar em memória ou usar centavos), nota da T01.
- Os dados vão para a OpenAI (aprovado pelo Marcelo, 2026-12-18). Chave fora do repositório.

## 6. Passos de implementação
1. Migration que completa `Expense`.
2. `ExpenseExtractor` com `IHttpClientFactory`; esquema JSON da resposta (valor, descrição, fonte, segmento, data) e validação contra o orçamento da T07.
3. `MessageProcessor` com as regras acima, em transação por mensagem.
4. Testes com extrator falso; spike manual com ~20 frases reais.

## 7. Critérios de aceite
- [ ] CA-1: Dado o texto "gastei 45 na farmácia no cartão" de número cadastrado e um extrator que entende, então há um gasto com pessoa, valor, fonte, segmento, data e a mensagem de origem ligada.
- [ ] CA-2: Dado um áudio já transcrito, então o gasto sai do `Transcript` igual ao do texto.
- [ ] CA-3: Dada mensagem sem fonte ou segmento, ou não entendida, então o registro fica "a revisar" e a mensagem como `Processed`; nada é descartado.
- [ ] CA-4: Dado número não cadastrado, então `Status = Ignored` e nenhum gasto.
- [ ] CA-5: Dada a mesma mensagem processada duas vezes, então só um gasto existe.
- [ ] CA-6: Dada falha da OpenAI, então `Attempts` aumenta, `LastError` registra e a mensagem continua `Received`.
- [ ] CA-7 (spike): ~20 frases reais avaliadas e acertos registrados nos comentários.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Regras do processador com extrator falso (CA-1 a CA-6) |
| Integração (banco) | Sim | Migration, restrição única e transação contra SQLite em arquivo |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
CA-7: o Marcelo fornece frases típicas; o time roda e relata.

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- F04 e entendimento ← `01-escopo.md §6` e `03-solucao.md`; "a revisar" ← aprovação do Marcelo (2026-12-18)

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
