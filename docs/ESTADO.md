# Estado — controle-de-gastos

| Campo | Valor |
|---|---|
| Porte | Médio |
| Nível de rigor | N2 |
| Entrega atual | E1 — registrar gastos por texto e áudio, sem confirmação, mesmo com o PC desligado |
| Etapa atual | 5 Desenvolver (E1) |
| Catálogo | 0 feitas · 6 na entrega atual · 10 em espera (ver `01-escopo.md` §5) |
| Próximo passo | Marcelo criar o app da Meta (número de teste, App Secret); depois publicar o relé e fechar a T03 (CA-5 e CA-6); T05 a T11 dependem da T03 |

## Portões
- [x] Briefing aprovado (2026-12-07); mudança de escopo de 2026-12-15 aprovada (2026-12-18)

| Entrega | Escolhida e detalhada | 2 · Pesquisa | 3 · Solução | 4 · Tarefas | 5 · Desenvolvida | 6 · Documentada | Aprovada |
|---|---|---|---|---|---|---|---|
| E1 | 2026-12-07 | 2026-12-18 (revisão do PC pessoal; dúvidas [DONO] respondidas no fim da etapa 3) | 2026-12-18 | 2026-12-18 | | | |

## Skills deste projeto
| Skill | Classe | Para quê | Aprovada em | Instalada? |
|---|---|---|---|---|
| `openai-docs` | externa, opcional | Documentação atual da API da OpenAI, só se faltar na etapa 5 | 2026-12-18 (opcional) | Não |
| `dotnet-webapi`, `csharp-xunit`, `whatsapp-cloud-api` (terceiro) | externas | — | Recusadas em 2026-12-18 | Não |

## Log
### 2026-12-07 — Briefing — iniciado
- Briefing recebido pelo chat do app; método do devkit lido da fonte no PC. Reunião interna (porte médio). Ata em `reunioes/1-briefing/ata.md`.
### 2026-12-07 — Briefing — E1 escolhida
- Marcelo escolheu "grupo 1 com o áudio" (base + F11, F01, F03, F04, F05, F06). Virada no dia 1; servidor Linux; custo a definir depois do levantamento da etapa 2. Escopo em `01-escopo.md`, aguardando aprovação.
### 2026-12-07 — Briefing — aprovado
- Marcelo aprovou o briefing. Aprendizados gravados na memória do devkit (perfil, preferências, lições). Documentos do projeto ainda só na sessão: falta conectar `C:/Users/mafea/source/repos/controle-gastos`.
### 2026-12-07 — E1 · Pesquisa — concluída, aguardando aprovação
- Dossiês (WhatsApp Cloud API, APIs não oficiais, Cloudflare Tunnel) e 4 comparativos gravados na biblioteca do devkit. Seção "Fundação e E1" em `02-pesquisa.md`. Custo recorrente estimado < US$ 1/mês + chip.
### 2026-12-07 — E1 · Pesquisa — skills candidatas
- find-skills rodada no PC via `buscar-skills-e1.cmd` (não carrega no chat do app). 2 candidatas relevantes (`dotnet-webapi`, `openai-docs` condicional), 1 fraca, 1 anotada. Nada instalado.
### 2026-12-15 — Briefing — mudança de escopo
- Servidor de casa fora de uso: serviço no PC pessoal, que liga e desliga. Nova F15 (recuperar mensagens ao subir) na E1; F06 (confirmação) sai da E1; nova F16 (correção pela fatura) em espera. Pesquisa da E1 volta a ficar em aberto nos itens WhatsApp e publicação.
### 2026-12-18 — E1-T01 — card criado (modo rápido) e desenvolvimento iniciado
- Marcelo pediu a T01 (modelo de dados e migration da caixa de entrada) direto, com .NET 8, EF Core e SQLite. Pedido tratado como aprovação do card. Divergência registrada: a mudança de escopo de 2026-12-15 e as etapas 2 e 3 seguem sem aprovação formal; a T01 não depende da API do WhatsApp. Portões das etapas 2 a 4 NÃO marcados.
### 2026-12-18 — Documentos gravados no PC
- Pasta do projeto: `C:/Users/mafea/OneDrive/Documents/Projetos Pessoais/controle-de-gastos` (criada pelo Marcelo). Documentos copiados da sessão do chat.
### 2026-12-18 — E1-T01 — feita
- Migration `InitialCreate`, entidades, WAL e 7 testes de integração passando; revisor aprovou sem bloqueantes. Sem git, sem commit. Pendências para T05/T08: agregação de decimal no SQLite e Kind UTC ao ler datas. Etapas 2 a 4 da E1 e a mudança de escopo de 2026-12-15 seguem sem aprovação formal. Parei na T01 como pedido.
### 2026-12-18 — Briefing — mudança de 12-15 retomada
- Marcelo pediu para retomar o briefing (a T01 tinha pulado da etapa 1 para a 5). `01-escopo.md` reconciliado (restrições, premissas, riscos). Aguardando as respostas [DONO]; nenhuma outra etapa iniciada.
### 2026-12-18 — Briefing — mudança de 12-15 aprovada
- Marcelo aprovou a mudança, aceitou gasto duvidoso como entendido ou "a revisar" na E1 e fixou .NET 10 (com EF Core e SQLite) como restrição. Pendência: a E1-T01 (feita em `net8.0`) precisa migrar para .NET 10, sem fazer agora. Etapa 2 não iniciada. Aprendizado gravado na memória do devkit.
### 2026-12-18 — E1 · Pesquisa (revisão do PC pessoal) — concluída, aguardando aprovação
- Pesquisa pontual WhatsApp com PC desligado e publicação no Windows, em `02-pesquisa.md` (seção "E1 — Revisão de 2026-12-18") e na biblioteca. Vencedor técnico e total: Cloud API + relé em nuvem com pull (4,00 / 3,75). Solução, tarefas e desenvolvimento não iniciados.
### 2026-12-18 — E1 · Pesquisa — aprovada
- Marcelo: pode seguir para a solução; as dúvidas [DONO] da pesquisa (relé na nuvem, áudio após 7 dias) ele responde no fim da solução, onde o time debate, decide o melhor caminho e ele aprova o que atender melhor.
### 2026-12-18 — E1 · Solução — proposta pronta, aguardando aprovação
- `03-solucao.md`, ADR-001 a 004 e ata gravados. Painel convergiu: Cloud API + relé Cloudflare (Worker + D1) com pull, serviço do Windows, `IMessageSource` mínimo, busca a cada 10 s. Etapa 4 não iniciada.
### 2026-12-18 — E1 · Solução — respostas do Marcelo
- Aprovou o relé, 10 s, custo e envio à OpenAI; aceitou o risco do áudio (liga o PC todo dia ou dia sim, dia não); pediu tudo em Docker (ADR-003 reescrita). Falta responder sobre as skills externas e o ok final da etapa 3.
### 2026-12-18 — E1 · Solução — aprovada
- Marcelo aprovou a solução (relé Cloudflare, Docker, 10 s), as skills recomendadas e que o serviço só processe após o login do Windows. ADR-001 a 004 ativas. Etapa 4 iniciada.
### 2026-12-18 — E1 · Tarefas — curadoria dos cards
- Conferidos `_ENTREGA.md` e E1-T01 a E1-T13 contra ESTADO, ADR-001 a 004 e `01-escopo.md §6`. Corrigido: contagem do catálogo (8 para 10 em espera) e status "(feita)" retirado do `_ENTREGA.md`. Divergências pendentes com o facilitador; Portão 4 segue sem marcar.
### 2026-12-18 — E1 · Tarefas — cards prontos, aguardando aprovação
- 13 cards (T01 feita, T02 a T11 de desenvolvimento, T12 e T13 de documentação), `_ENTREGA.md` e ata. Curador conferiu e as divergências foram corrigidas. Esclarecimento sobre skills: aprovada só `openai-docs` (opcional); `dotnet-webapi`, `csharp-xunit` e `whatsapp-cloud-api` recusadas.
### 2026-12-18 — E1 · Tarefas — aprovadas
- Marcelo aprovou as 13 tarefas da E1. Etapa 5 iniciada pela E1-T02.
### 2026-12-18 — E1-T02 — feita
- Repositório git (`main`), .NET 10, EF Core 10.0.16, `DatabaseOptions`. 14 testes passando; revisor aprovou. Commits locais, sem push.
### 2026-12-18 — E1-T04 — feita
- `IMessageSource`, `InboxWriter` (idempotente, checkpoint na mesma transação), colunas `Text` e `MediaRef`, conversor UTC. 22 testes passando; revisor aprovou.
### 2026-12-18 — E1-T07 — feita
- Opções de orçamento, validador, aviso de soma, `PersonDirectory`, `budget.example.json`. 49 testes passando; revisor aprovou.
### 2026-12-18 — E1-T03 — parte local pronta
- Conta Cloudflare validada (wrangler OAuth). `relay/` local com 19 testes; revisor aprovou. Sem deploy nem recurso remoto. Falta o app da Meta (CA-5, CA-6, deploy).
