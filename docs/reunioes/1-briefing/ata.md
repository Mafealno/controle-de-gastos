# Ata — 1. Briefing — controle-gastos

- Data: 2026-12-07
- Forma: reunião interna (facilitador passando o tema por PO, Arquiteto, Tech Lead e PM). Porte médio; agentes de persona não disponíveis nesta sessão (chat do app).
- Nível de rigor: N2 (app para o casal, conectado, dados financeiros).

## Decisões
- D1 — Catálogo com 14 funcionalidades (F01–F14), sendo 3 sugestões do time (F12, F13, F14). — consenso
- D2 — Porte médio: 3 grupos de entregas + F10 em espera sem grupo. — decidido pelo facilitador sobre as propostas
- D3 — Sequência recomendada: G1 = base + F11, F01, F03, F04, F06 · G2 = F05, F08, F07 · G3 = F02, F09, F13, F12 (+ F14 quando chegar a vez). — consenso (PO + Tech Lead: o maior risco é a integração com o WhatsApp, então ela vai na E1; texto antes de áudio)
- D4 — Teste de corte: F02 (dono do segmento) sai da E1 porque "Pessoal Marcelo" funciona como segmento comum até lá; F07 vai com o áudio porque o cenário "mandei o áudio e esqueci de confirmar" nasce dele. — consenso
- D5 — Visão preliminar do Arquiteto: um processo só (monólito) + banco no servidor de casa; sem microsserviços. Confirmar na etapa 3. — consenso
- D6 — Fundação a decidir no ciclo da E1: integração com o WhatsApp e número; linguagem/plataforma; banco e modelo de dados; como entender a mensagem; como publicar no servidor; ciclo do mês. — consenso
- D7 — Identificação de quem mandou: pelo número do WhatsApp (descartados reconhecimento de voz e "dizer quem é" por excesso para 2 pessoas). — decidido pelo facilitador sobre as propostas
- D8 — F10 (interface no PC) fica em espera e provavelmente sai se F09 resolver a edição. — consenso

## Premissas
- P1 — Cada um conversa com o bot no privado (não em grupo).
- P2 — Números não cadastrados são ignorados.
- P3 — Na E1, o orçamento inicial entra por um arquivo de configuração no servidor; editar pelo WhatsApp vem com F09.
- P4 — Valores em reais; cada gasto tem uma fonte, um segmento, quem registrou e a data.
- P5 — Pasta do projeto: C:/Users/mafea/OneDrive/Documents/Projetos Pessoais/controle-de-gastos (definida pelo Marcelo em 2026-12-18).

## Lacunas
- Nenhuma para o Arquiteto.

## [DONO]
- O que desenvolver agora.
- Ciclo do mês dos limites (fato do orçamento do casal; mexe no modelo de dados).
- Custo mensal aceitável (filtra APIs pagas na pesquisa).
- Sistema do servidor de casa (fato; define a publicação).

## Pesquisar na etapa 2 (E1 + fundação)
- Formas de integrar com o WhatsApp (oficial da Meta × alternativas), se precisa de número/chip próprio, custo, exposição do servidor (webhook público ou só saída), risco de bloqueio.
- Como entender a mensagem em pt-BR (modelo de linguagem por API, local ou regras) e o custo.
- Transcrição de áudio só no nível de "não fechar porta" (o detalhe é da E2).
