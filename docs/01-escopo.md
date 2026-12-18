# controle-gastos — Escopo

> Etapa 1 do devkit. Situação: aprovado (briefing de 2026-12-07; mudança de 2026-12-15 aprovada pelo Marcelo em 2026-12-18)
> Porte: Médio — 16 funcionalidades em 3 grupos; três integrações a pesquisar (WhatsApp, transcrição de áudio, entendimento da mensagem)

## 1. Briefing original
Resumo fiel do pedido do Marcelo (2026-12-07, ditado por voz):

- Ele e a esposa, Crislaine, definiram quanto gastar no cartão (~R$ 3.500/mês) e dividiram esse valor por coisa (feira, remédio, gasto pessoal de cada um etc.). Hoje fica difícil saber o que já gastaram.
- Quer um software no **WhatsApp**: manda **áudio ou texto** dizendo o que gastou, quanto e com quê; o sistema entende (ex.: farmácia → segmento "remédio", com limite de R$ 200 dos R$ 3.500), **confirma** com quem mandou e só então salva num banco. Se ninguém confirmar, **insiste** até confirmar, porque dá para mandar o áudio e esquecer.
- Os dois mandam mensagens; o sistema precisa saber **quem mandou** (pelo número, pela voz ou por declaração), porque há gastos **por pessoa** (gasto pessoal do Marcelo e da Crislaine, abatido de cada um).
- Quer **perguntar** pelo WhatsApp quanto já gastou em X e receber o gasto e o limite.
- O orçamento tem **fontes** com limite mensal (ex.: cartão 3.000, VR/VA Flash 2.000, débito 1.000, Pix 10…) e cada fonte é dividida em **segmentos** com limite, até fechar o total da fonte. Se faltar informação numa mensagem (onde/no que gastou), o sistema pergunta.
- Cadastro prévio das premissas (limites, fontes, segmentos), com **edição pelo WhatsApp** (sem precisar ir ao PC), com confirmação reforçada e **histórico** ("tal dia vocês mudaram o gasto pessoal do Marcelo para R$ 500 neste mês"). Uma interface no PC é hipótese, não exigência.
- Roda num **servidor pessoal em casa, 24h** (back-end e banco). Pensar na publicação.
- Pesquisar: se precisa de número/chip próprio para o WhatsApp ou se há outro jeito; tamanho do sistema; linguagem (sugestão: **C#**, que ele consegue manter); banco leve (MySQL, SQLite ou outro, SQL ou NoSQL conforme a necessidade). Ele imagina um monolito.

### Mudança de 2026-12-15 (Marcelo, por voz)
- O servidor de casa não está funcionando: o serviço vai rodar no **PC pessoal**, que não fica ligado o tempo todo.
- Toda vez que o serviço subir, precisa buscar **todas as mensagens que chegaram desde a última processada**, sabendo qual foi a última lida e se foi processada. Com o PC ligado, recebe e processa na hora, do mesmo jeito.
- Como não responde na hora, **não é exatamente um bot**: na E1 entende o áudio/texto sozinho, **sem confirmação**, e grava quanto foi gasto em quê.
- Precisa de um jeito de **corrigir depois** o que ficar errado — por exemplo mandar a **fatura do cartão** e o sistema conferir dia a dia e corrigir. Isso pode ficar para depois.

## 2. O que entendemos
Um número de WhatsApp para onde o casal manda gastos por texto ou áudio, comparados com um orçamento mensal por fonte de pagamento e segmento. O serviço roda no PC pessoal: quando o PC liga, processa tudo o que chegou desde a última mensagem processada; com o PC ligado, processa na hora. Na E1 o registro é automático, sem confirmação; a correção vem depois (fatura do cartão). A única interface prevista é o WhatsApp.

## 3. Perfil da aplicação

| Campo | Valor | Origem |
|---|---|---|
| Propósito | Registrar e consultar gastos do casal pelo WhatsApp, contra limites mensais por fonte e segmento | Marcelo disse |
| Quem usa | Marcelo e Crislaine | Marcelo disse |
| Onde roda | PC pessoal (Windows), ligado só parte do tempo; uso pelos celulares via WhatsApp. Antes: servidor Linux 24h (fora de uso) | Marcelo disse (2026-12-15) |
| Dados | Financeiros pessoais do casal (gastos, orçamento) | Marcelo disse |
| Exposição | Internet (mensagens passam pelo WhatsApp); se o servidor precisa receber conexões de fora depende da integração | `[PESQUISAR NA ETAPA 2]` |
| Integrações | WhatsApp; transcrição de áudio; entendimento de linguagem natural em pt-BR | Marcelo disse / time |
| Vida útil | Ferramenta duradoura, uso diário | Premissa |
| Orçamento | A definir depois do levantamento de custos da etapa 2 | Marcelo pediu o levantamento |

**Nível de rigor:** N2 — app para a família, conectado à internet e com dados financeiros que importam. Pede: aceitar só os números cadastrados, segredos (chaves de API, tokens) fora do repositório e backup do banco.

## 4. Já existe pronto?
Sim. Há assistentes pagos no WhatsApp que registram gastos por texto ou áudio, classificam por categoria, aceitam limites e respondem quanto já foi gasto (ex.: Porquim IA, Anota Fácil, GFinx). Não verificamos se trabalham com orçamento por fonte de pagamento e segmentos pessoais por pessoa como o do casal, e os dados ficariam com terceiros, com assinatura mensal. Construir mantém o modelo de orçamento do casal, os dados no servidor de casa e o custo sob controle.

## 5. Catálogo de funcionalidades

| ID | Funcionalidade (uma linha) | Situação | Observação |
|---|---|---|---|
| F01 | Cadastro do orçamento: fontes com limite mensal e segmentos dentro de cada fonte, somando o total dela | Na entrega atual (E1) | Na E1, por arquivo de configuração |
| F02 | Segmento pessoal com dono: o gasto pessoal sai só da pessoa | Em espera | Até lá, "Pessoal Marcelo" e "Pessoal Crislaine" são segmentos comuns |
| F03 | Quem mandou é identificado pelo número do WhatsApp; número desconhecido é ignorado | Na entrega atual (E1) | |
| F04 | Registrar gasto por texto: entende o quê, quanto, fonte e segmento, e pergunta o que faltar | Na entrega atual (E1) | |
| F05 | Registrar gasto por áudio: transcreve e segue o mesmo caminho do texto | Na entrega atual (E1) | Puxada para a E1 pelo Marcelo |
| F06 | Confirmação antes de salvar (sim / corrigir / cancelar), mostrando quanto resta no segmento | Em espera | Tirada da E1 em 2026-12-15: o PC não responde na hora |
| F07 | Lembrete insistente enquanto um gasto estiver pendente de confirmação | Em espera | Só faz sentido se a F06 voltar |
| F08 | Consultas por texto ou áudio: gasto, limite e quanto resta (segmento, fonte, pessoa, mês) | Em espera | |
| F09 | Editar o orçamento pelo WhatsApp, com confirmação reforçada e histórico (quem, quando, a partir de quando) | Em espera | |
| F10 | Interface no PC para o cadastro | Em espera | Provavelmente sai se a F09 resolver |
| F11 | Instalação no PC pessoal em Docker, que sobe sozinho com o PC (após o login do Windows) | Na entrega atual (E1) | Antes: servidor de casa 24h; Docker pedido pelo Marcelo em 2026-12-18 |
| F12 | Aviso quando um segmento se aproxima do limite | Em espera | Sugestão do time |
| F13 | Corrigir ou apagar um gasto já salvo | Em espera | Sugestão do time |
| F14 | Compras parceladas no cartão | Em espera | Sugestão do time |
| F15 | Recuperar ao subir: processar todas as mensagens chegadas desde a última processada, com controle de última lida/processada; com o PC ligado, processar na hora | Na entrega atual (E1) | Nova em 2026-12-15 |
| F16 | Conferir e corrigir os gastos pela fatura do cartão enviada pelo WhatsApp | Em espera | Nova em 2026-12-15; Marcelo: "pode ser para depois" |

### Sequência recomendada pelo time
Revista a cada entrega. É recomendação: quem escolhe o que desenvolver é o Marcelo.

| Grupo | Funcionalidades | Por que nesta posição |
|---|---|---|
| 1 (E1, escolhida) | Base + F11, F01, F03, F04, F05, F15 | Prova o maior risco (receber mensagens com o PC desligado) e entrega o registro automático por texto e áudio |
| 2 | F08, F13, F16 | Consultas e correção (por mensagem e pela fatura), já que a E1 grava sem confirmar |
| 3 | F02, F09, F12, F14 (F06/F07 se um dia houver servidor 24h) | Ajustes do orçamento, dono do gasto pessoal, avisos e parcelas |

## 6. Entregas

### Base do sistema (entra na E1)
Projeto e banco criados; recepção das mensagens do WhatsApp que não se perde com o PC desligado; serviço no PC pessoal em Docker, que sobe com o PC (após o login do Windows).

### E1 — Registrar gastos por texto e áudio, automaticamente, mesmo com o PC desligado na hora do envio
- **Escolhida pelo Marcelo em:** 2026-12-07 ("grupo 1 com o áudio"); revista em 2026-12-15 (PC pessoal, sem confirmação)
- **Funcionalidades:** base + F11, F01, F03, F04, F05, F15
- **O que entra, no mínimo do mínimo do mínimo:**
  - Arquivo de configuração com pessoas (nome e número), fontes (nome e limite) e segmentos (fonte, nome e limite); aviso se a soma não fechar. Virada no dia 1.
  - Ao subir, o serviço busca todas as mensagens chegadas desde a última processada e processa em ordem; guarda qual foi a última lida e se foi processada, sem processar a mesma duas vezes.
  - Com o PC ligado, mensagem nova é processada na hora.
  - Texto ou áudio (transcrito) de número cadastrado → valor, descrição, fonte e segmento, gravados sem confirmação, com a mensagem original ao lado.
  - Quando faltar fonte ou segmento ou a mensagem não for entendida, o gasto fica gravado como "a revisar", nunca descartado.
  - Número não cadastrado: ignorado.
- **Pronta quando:**
  1. Com o PC desligado, Marcelo e Crislaine mandam textos e áudios; ao ligar o PC, todos viram gastos gravados com pessoa, fonte, segmento, valor, data e mensagem original.
  2. Desligar e ligar de novo não duplica nenhum gasto nem pula mensagem.
  3. Com o PC ligado, uma mensagem nova vira gasto em poucos segundos.
  4. Mensagem incompleta ou não entendida fica como "a revisar".
  5. Número não cadastrado não gera gasto.
  6. O serviço sobe sozinho quando o PC liga (Docker Desktop iniciando no login).

### Fundação (decidir no ciclo da E1)
- Integração com o WhatsApp e número — agora incluindo **como as mensagens ficam guardadas enquanto o PC está desligado** (a API oficial não deixa buscar mensagens antigas).
- Linguagem e plataforma — preferência declarada: C#.
- Banco e modelo de dados — não fechar porta para dono do segmento (F02), histórico de mudanças do orçamento (F09) e parcelas (F14).
- Entendimento da mensagem (modelo de linguagem por API, local ou regras) — custo e qualidade em pt-BR.
- Transcrição de áudio — custo e qualidade em pt-BR.
- Publicação no PC pessoal (Windows) — decidida: Docker (ADR-003).

## 7. Documentação esperada

| Item | Valor |
|---|---|
| Quem vai ler | Marcelo (instalar e manter) e Crislaine (usar) |
| Formatos | README · guia rápido de uso no WhatsApp |
| Pontos que viram vídeo | N.A. na E1 (premissa); candidato mais adiante: registrar gasto por áudio, para a Crislaine |
| Na E1 | README (instalar, publicar, configurar o orçamento) + guia rápido de uma página com exemplos de mensagens |
| Mais adiante | Guia das consultas e da edição do orçamento pelo WhatsApp |

## 8. Restrições e premissas
- **Restrições:** roda no PC pessoal (Windows), ligado só parte do tempo (2026-12-15; o servidor Linux de casa saiu); WhatsApp como interface; dois usuários; preferência por C# (suporte pelo Marcelo); **.NET 10 com EF Core e SQLite** (Marcelo, 2026-12-18).
- **Premissas confirmadas:** E1 = grupo 1 + áudio; virada no dia 1 para todas as fontes (Marcelo, 2026-12-07); serviço no PC pessoal em vez do servidor Linux (2026-12-15).
- **Premissas do time (a corrigir se estiverem erradas):** cada um fala com o bot no privado, não em grupo; orçamento inicial por arquivo de configuração; segmentos pessoais como segmentos comuns até a F02; soma dos segmentos diferente do limite gera aviso, não bloqueia; sem confirmação na E1, gasto duvidoso fica "a revisar".

## 9. Riscos
- Integração com o WhatsApp (regras, custo, bloqueio do número) — a pesquisa compara as opções antes de decidir.
- Entendimento errado de valor ou segmento — sem confirmação na E1; mitigado por "a revisar", mensagem original guardada e, depois, correção (F13, F16).
- PC desligado ou sem internet — a pesquisa levanta o que acontece com as mensagens enviadas nesse intervalo (risco central da E1).
- Perda de dados financeiros — backup do banco (N2), definido na etapa 3.

## 10. Em aberto
- `[PESQUISAR NA ETAPA 2: formas de integrar com o WhatsApp, se precisa de número/chip próprio, custo, exposição do servidor, risco de bloqueio]`
- `[PESQUISAR NA ETAPA 2: entendimento de mensagens em pt-BR — opções e custo]`
- `[PESQUISAR NA ETAPA 2: transcrição de áudio em pt-BR — opções e custo]`
- `[DONO na etapa 3: custo mensal aceitável, a partir do levantamento da etapa 2]`

## 11. Histórico de mudanças
| Data | Mudança | Impacto |
|---|---|---|
| 2026-12-07 | Briefing inicial; Marcelo puxou o áudio (F05) para a E1 | E1 inclui transcrição de áudio na fundação |
| 2026-12-15 | Serviço passa para o PC pessoal (liga e desliga); nova F15 (recuperar mensagens ao subir) na E1; F06 confirmação sai da E1; nova F16 (correção pela fatura) em espera | Base, F11 e fundação mudam; pesquisa do WhatsApp e da publicação precisa ser refeita |
| 2026-12-18 | Escopo reconciliado com a mudança de 12-15 (restrições, premissas e riscos ainda falavam do servidor Linux). A E1-T01 (modelo de dados da caixa de entrada, .NET 8 + SQLite) foi feita antes das etapas 2 a 4 a pedido do Marcelo | .NET 8, EF Core e SQLite entram como restrição a confirmar; a etapa 3 não deve contradizê-los sem avisar |
| 2026-12-18 | Marcelo aprovou a mudança de 12-15 como está; aceitou que, sem confirmação na E1, o gasto duvidoso seja gravado como entendido ou "a revisar", com correção depois (F13, F16); fixou **.NET 10** (não 8) com EF Core e SQLite como restrição | Pendência: a E1-T01 está em `net8.0` e precisa migrar para .NET 10 (não feito agora) |
| 2026-12-18 | Publicação em Docker (pedido do Marcelo); recebimento por relé Cloudflare; .NET 10; total do catálogo corrigido para 16 funcionalidades | F11 vira Docker; ver `03-solucao.md` e ADR-001 a 004 |
