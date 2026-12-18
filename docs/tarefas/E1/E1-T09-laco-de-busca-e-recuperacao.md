# E1-T09 — Laço de busca a cada 10 s, recuperação ao subir e resumo do atraso (F15)

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T05, E1-T08 |
| Branch | `feat/e1-t09-laco-de-busca-e-recuperacao` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Um serviço em segundo plano busca no relé a cada 10 s, recupera tudo ao subir, processa em ordem e registra um resumo do atraso quando chegam mensagens antigas.

## 3. Contexto atual
Fonte do relé (T05), caixa de entrada (T04), mídia (T06) e processador (T08) existem separados; não há laço nem host executável.

## 4. Escopo

### Dentro
- `PullWorker` (`BackgroundService`) com `PeriodicTimer` de 10 s configurável; drena em lotes até vir vazio; na subida roda de imediato.
- Erro de rede ou HTTP: log e nova tentativa no próximo ciclo, com backoff até 60 s; falha fatal: `Environment.Exit(1)`.
- Depois de cada drenagem, processa a caixa (mídia, transcrição, processador).
- Resumo do atraso: ao receber mensagens com `WaTimestamp` mais antigo que um limite configurável (ex.: 5 min), registrar quantas, de quem, o período e quantas ficaram "a revisar" ou `Failed`.

### Fora
- Docker (T10); testes de cenário completos (T11).

## 5. Especificação
- ADR-004 (colado): "Busca a cada 10 s (configurável) com `PeriodicTimer`, drenando em lotes; na subida, recupera de imediato; erro de rede: log e nova tentativa com backoff até 60 s; timeout curto no `HttpClient`." Cada iteração recupera tudo, inclusive depois de hibernação, sem detectar que o PC acordou.
- `01-escopo.md §6` E1 "Pronta quando": 1 (PC desligado → ao ligar, todos viram gastos), 2 (não duplica nem pula), 3 (PC ligado: gasto em poucos segundos; Marcelo aceitou 10 s).
- 10 s ≈ 8.600 requisições/dia, dentro dos 100 mil/dia do plano gratuito.

## 6. Passos de implementação
1. `PullOptions` (intervalo, tamanho do lote, limite do atraso) com validação.
2. `PullWorker`: ciclo busca → grava (`InboxWriter`) → processa; backoff; cancelamento limpo.
3. Resumo do atraso (log estruturado e registro simples).
4. `Program.cs` com `Host.CreateApplicationBuilder`; ponto de entrada executável (projeto `src/ControleGastos.Host` ou pasta no projeto; decisão do implementador, sem camada extra).
5. Testes com fonte falsa e relógio controlado.

## 7. Critérios de aceite
- [ ] CA-1: Dado o serviço iniciando com mensagens pendentes, então elas são buscadas de imediato e processadas em ordem de `WaTimestamp`.
- [ ] CA-2: Dado o serviço rodando e uma mensagem nova no relé, então vira gasto em até ~10 s mais o tempo de processamento.
- [ ] CA-3: Dada falha de rede, então o serviço continua vivo, registra e tenta de novo com backoff até 60 s; ao voltar, recupera tudo.
- [ ] CA-4: Dadas mensagens antigas na subida, então o resumo do atraso registra quantas, de quem, o período e quantas ficaram "a revisar" ou `Failed`.
- [ ] CA-5: Dado parar e iniciar de novo, então nenhuma mensagem é duplicada nem pulada.
- [ ] CA-6: Dado `Database:DatabasePath` vazio ou inválido, então o host falha na subida (`ValidateOnStart` com `DatabaseOptionsValidator` registrado; pendência herdada da E1-T02).

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Backoff, intervalo, resumo do atraso |
| Integração | Sim | Worker com fonte falsa e SQLite em arquivo: CA-1 a CA-5 |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface (a verificação ponta a ponta é a T11 e a T10).

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- F15 ← `01-escopo.md §5`; laço e resumo ← ADR-004

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
