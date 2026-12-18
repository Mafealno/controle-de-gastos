# Ata — E1 · Tarefas — controle-gastos

- Data: 2026-12-18 · Forma: reunião interna (porte médio) + curador.
- Decisões: 11 tarefas de desenvolvimento (T01 feita) em fatias de ponta a ponta, 2 de documentação. O plano T01 a T10 do Marcelo foi reorganizado: a T02 (migrar para .NET 10, git e configuração do banco) e a T03 (relé) entram novas; "contrato" e "gravação idempotente" viram a T04; "fonte da API escolhida" vira T03 (relé) e T05 (cliente); "mídia e transcrição" T06; "processador" T08 (com a T07 de pessoas e orçamento); "recuperação ao iniciar" e "resumo do atraso" viram a T09; "rodar no Windows" vira "rodar no Docker" (T10); "testes de cenário" T11.
- Dependências externas: contas Cloudflare e Meta (T03). Spikes embutidos nas T03, T06, T08 e T10.
- Premissas: branch `feat/e1-tNN-slug`; commits em Conventional Commits pt-BR; revisão a cada tarefa (N2).
- Lacunas para o Arquiteto: nenhuma.
