# E1-T06 — Baixar o áudio e transcrever em pt-BR

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T04, E1-T05 |
| Branch | `feat/e1-t06-midia-e-transcricao` (repositório criado na E1-T02) |
| Skills externas aprovadas | `openai-docs` (opcional, só se faltar documentação; aprovada em 2026-12-18) |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Mensagens de áudio da caixa de entrada ganham o arquivo baixado e a transcrição em `Transcript`; áudio vencido vira `Failed` com "mídia expirada".

## 3. Contexto atual
`InboundMessage` (`WaMessageId` único, `Status` Received/Processed/Ignored/Failed, `Attempts`, `LastError`, `RawPayload`, `MediaPath`, `Transcript`), `Expense` mínima (`SourceMessageId` único) e `Checkpoint` (`Source`, `Position` opaca) em `src/ControleGastos/Data/` (E1-T01, feita em `net8.0`). Não há download de mídia nem cliente de transcrição.

## 4. Escopo

### Dentro
- Baixar o áudio pelo media ID (a URL de download vale 5 min e exige token da Meta), gravar numa pasta de mídia configurável e guardar `MediaPath`.
- Transcrever com a OpenAI (modelo mini-transcribe) e guardar em `Transcript`.
- Falhas: `Attempts`, `LastError`; mídia expirada → `Status = Failed`, `LastError = "mídia expirada"`.
- Spike de qualidade: transcrever ~10 áudios reais do Marcelo e registrar acertos.

### Fora
- Entender o texto (T08).

## 5. Especificação
- ADR-002: o PC baixa o áudio pelo media ID, que vale 7 dias; áudio vencido vira `Failed` "mídia expirada", nunca é descartado e aparece no resumo do atraso.
- `03-solucao.md`: transcrição OpenAI mini-transcribe (técnica 4,78 / total 4,75); custo ~US$ 0,11/mês (`02-pesquisa.md`).
- Dossiê `whatsapp-cloud-api` (oficial): o ID de mídia vindo do webhook expira em 7 dias; a URL de download vale 5 min e precisa de token.
- Chaves (Meta, OpenAI) só por variável de ambiente ou arquivo fora do repositório.

## 6. Passos de implementação
1. `MediaOptions`, `OpenAiOptions` e `MetaOptions` com validação.
2. `MediaDownloader` (duas chamadas: metadados do media ID, depois a URL com token) via `IHttpClientFactory`.
3. `AudioTranscriber` com a API de transcrição da OpenAI, idioma pt.
4. Serviço que, para cada mensagem de áudio `Received` sem `Transcript`, baixa e transcreve, atualizando `Attempts` e `LastError`.
5. Testes com handlers falsos; spike com ~10 áudios reais (manual).

## 7. Critérios de aceite
- [ ] CA-1: Dado um áudio recebido, quando a mídia é baixada e transcrita, então `MediaPath` e `Transcript` ficam preenchidos.
- [ ] CA-2: Dado um media ID expirado, então `Status = Failed`, `LastError = "mídia expirada"` e a mensagem permanece na caixa.
- [ ] CA-3: Dada falha temporária de rede ou da OpenAI, então `Attempts` aumenta, `LastError` registra e a mensagem continua processável depois.
- [ ] CA-4: Dada uma mensagem de texto, então nada é baixado nem transcrito.
- [ ] CA-5 (spike): ~10 áudios reais transcritos, com acertos e falhas registrados nos comentários.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Regras de status e tentativas (CA-2, CA-3, CA-4) |
| Integração | Sim | Download e transcrição com handlers falsos; banco temporário |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
CA-5: o Marcelo fornece alguns áudios reais de gasto; o time roda e relata.

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- Transcrição ← `03-solucao.md` (fundação) e `02-pesquisa.md`; áudio vencido ← ADR-002

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
