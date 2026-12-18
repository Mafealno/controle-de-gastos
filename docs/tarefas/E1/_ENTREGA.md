# E1 — Registrar gastos por texto e áudio, automaticamente, mesmo com o PC desligado

> Etapa 4 do devkit. Tarefas aguardando a aprovação do Marcelo.

## Objetivo
Marcelo e Crislaine mandam gastos por texto ou áudio no WhatsApp, mesmo com o PC desligado; quando o PC liga, tudo vira gasto gravado (pessoa, fonte, segmento, valor, data e mensagem original), sem duplicar nem pular.

## Pronta quando
(`01-escopo.md §6`, E1)
1. Com o PC desligado, Marcelo e Crislaine mandam textos e áudios; ao ligar o PC, todos viram gastos gravados com pessoa, fonte, segmento, valor, data e mensagem original.
2. Desligar e ligar de novo não duplica nenhum gasto nem pula mensagem.
3. Com o PC ligado, uma mensagem nova vira gasto em poucos segundos (aceito: 10 s).
4. Mensagem incompleta ou não entendida fica como "a revisar".
5. Número não cadastrado não gera gasto.
6. O serviço sobe sozinho quando o PC liga (com o Docker Desktop iniciando no login do Windows).

## Tarefas de desenvolvimento (etapa 5, em ordem)

| Ordem | Tarefa | Tipo | Depende de |
|---|---|---|---|
| 1 | [E1-T01 — Modelo de dados e migration](E1-T01-modelo-de-dados-e-migration.md) | preparação | — |
| 2 | [E1-T02 — Repositório, .NET 10 e caminho do banco](E1-T02-preparar-repositorio-e-net10.md) | preparação | T01 |
| 3 | [E1-T03 — Relé Cloudflare (Worker + D1)](E1-T03-rele-cloudflare.md) | desenvolvimento + spike | T02 |
| 4 | [E1-T04 — Contrato e caixa de entrada idempotente](E1-T04-contrato-e-caixa-de-entrada.md) | desenvolvimento | T02 |
| 5 | [E1-T07 — Pessoas, fontes e segmentos](E1-T07-pessoas-e-orcamento.md) | desenvolvimento | T02 |
| 6 | [E1-T05 — Fonte do relé](E1-T05-fonte-do-rele.md) | desenvolvimento | T03, T04 |
| 7 | [E1-T06 — Mídia e transcrição](E1-T06-midia-e-transcricao.md) | desenvolvimento | T04, T05 |
| 8 | [E1-T08 — Processador de gastos](E1-T08-processador-de-gastos.md) | desenvolvimento | T06, T07 |
| 9 | [E1-T09 — Laço de busca e recuperação](E1-T09-laco-de-busca-e-recuperacao.md) | desenvolvimento | T05, T08 |
| 10 | [E1-T10 — Docker](E1-T10-docker.md) | desenvolvimento + spike | T09 |
| 11 | [E1-T11 — Testes de cenário](E1-T11-testes-de-cenario.md) | teste | T09 |

T03 depende só do repositório (T02) e das contas externas; pode andar em paralelo com T04 e T07.

## Tarefas de documentação (etapa 6)

| Ordem | Tarefa | Formato | Depende de |
|---|---|---|---|
| 1 | [E1-T12 — Documentação: README](E1-T12-readme.md) | README | T10, T11 |
| 2 | [E1-T13 — Documentação: guia rápido](E1-T13-guia-rapido.md) | guia de uma página | T11 |

O status de cada tarefa fica só no card.

## Skills externas desta entrega

| Skill | Tarefas | Em que passo | Aprovada em (etapa 3) |
|---|---|---|---|
| `openai-docs` | T06, T08 | Só se faltar documentação da API da OpenAI | 2026-12-18 (opcional) |

## Riscos
- Contas externas (Cloudflare, app Meta com número de teste) bloqueiam a T03 e os spikes; quem resolve: Marcelo.
- Verificação de empresa na Meta para uso pessoal e chip pré-pago: ainda lacunas.
- Docker Desktop só sobe após o login do Windows (aceito).
- Áudio com o PC desligado por mais de 7 dias vira "mídia expirada" (aceito).
- Qualidade da transcrição e do entendimento em pt-BR: spikes nas T06 e T08.
