# controle-gastos — Pesquisa

> Etapa 2 do devkit, uma seção por entrega. Nunca reescrever seções anteriores.
> Escopo de referência: `01-escopo.md` · Porte: Médio · Nível de rigor: N2
> Biblioteca: `C:/Users/mafea/source/repos/devkit/biblioteca/` (abreviada abaixo como `<biblioteca>`)

## Fundação e E1

> Situação: em andamento (aguardando aprovação)

### 1. Pauta

| Item | Tipo | Pergunta |
|---|---|---|
| WhatsApp | sistema externo · escolha · viabilidade | Como integrar, se precisa de chip, quanto custa, se expõe o servidor, risco de bloqueio |
| Transcrição de áudio | escolha | Qual serviço transcreve bem voz curta em pt-BR e quanto custa |
| Entendimento da mensagem | escolha | Como extrair valor/fonte/segmento de frase livre e quanto custa |
| Linguagem | escolha (preferência declarada) | C# segue atual e roda no Linux? |
| Banco | escolha | SQL ou NoSQL; qual banco leve |
| Publicação no Linux | viabilidade | Como o app roda 24h e volta sozinho |
| Exposição do webhook | viabilidade | Como receber chamadas da internet sem abrir o roteador |

### 2. Sistemas externos

| Sistema | O que se sabe (resumo) | Confiabilidade | Dossiê |
|---|---|---|---|
| WhatsApp Cloud API | Número próprio fora do app WhatsApp (recebe SMS ou ligação); número de teste grátis para desenvolver; webhook público; 1.000 respostas grátis/mês por número desde 01/10/2026, depois ~US$ 0,0068 cada no Brasil; fora da janela de 24h só template | Oficial + comunidade (fontes divergem sobre a cobrança de serviço; assumida a mais recente) | `<biblioteca>/whatsapp-cloud-api/dossie.md` |
| WAHA / Evolution API | Não oficiais (WhatsApp Web); risco de banimento; WAHA gratuito e leve; Evolution exige PostgreSQL + Redis | Projeto + comunidade | `<biblioteca>/whatsapp-apis-nao-oficiais/dossie.md` |
| Cloudflare Tunnel | Publica o webhook sem abrir portas; grátis com domínio no DNS da Cloudflare | Oficial + comunidade | `<biblioteca>/cloudflare-tunnel/dossie.md` |

### 3. Comparativos

Pesos: padrão do template (3·2·2·1·1). Critérios do Marcelo em N2: proficiência peso 2, alinhamento com preferências peso 1 (`preferencias.md` → "Pesos do comparativo").

#### Integração com WhatsApp
- Comparativo técnico: `<biblioteca>/comparativos/integracao-whatsapp-bot-pessoal.md`

| Critério do Marcelo | Peso | Cloud API | WAHA | Evolution |
|---|---|---|---|---|
| Proficiência e suporte sozinho | 2 | 5 — REST + webhook num ASP.NET | 4 — REST + operar um container | 3 — REST + três serviços |
| Alinhamento com preferências | 1 | 4 — monolito + túnel | 4 — monolito + um container | 2 — infraestrutura extra (preferência "monolito", observada) |

- **Resultado:** técnica Cloud API 4,11 · WAHA 3,67 · Evolution 3,11 — total Cloud API 4,25 · WAHA 3,75 · Evolution 3,00. Mesma vencedora nas duas notas.

#### Transcrição de áudio
- Comparativo técnico: `<biblioteca>/comparativos/transcricao-audio-ptbr.md`

| Critério do Marcelo | Peso | Groq turbo | OpenAI mini-transcribe | Local |
|---|---|---|---|---|
| Proficiência e suporte sozinho | 2 | 4 | 5 | 3 |
| Alinhamento com preferências | 1 | 4 | 4 | 3 |

- **Resultado:** técnica OpenAI 4,78 · Groq 4,44 · Local 3,11 — total OpenAI 4,75 · Groq 4,33 · Local 3,08.

#### Entendimento da mensagem
- Comparativo técnico: `<biblioteca>/comparativos/entendimento-mensagem-llm.md`

| Critério do Marcelo | Peso | OpenAI nano | Gemini Flash-Lite | Local |
|---|---|---|---|---|
| Proficiência e suporte sozinho | 2 | 5 | 4 | 3 |
| Alinhamento com preferências | 1 | 4 | 4 | 3 |

- **Resultado:** técnica OpenAI 4,89 · Gemini 4,78 · Local 2,89 — total OpenAI 4,83 · Gemini 4,58 · Local 2,92. Observação para a etapa 3: o Gemini aceita o áudio direto e poderia juntar transcrição + entendimento numa chamada; usar OpenAI para os dois deixa uma conta e uma chave só.

#### Banco de dados
- Comparativo técnico: `<biblioteca>/comparativos/banco-app-pessoal-poucos-usuarios.md`

| Critério do Marcelo | Peso | SQLite | PostgreSQL | MySQL | NoSQL |
|---|---|---|---|---|---|
| Proficiência e suporte sozinho | 2 | 4 | 4 | 4 | 3 |
| Alinhamento com preferências | 1 | 5 — "banco leve… SQLite" no briefing | 3 | 4 — citado no briefing | 2 |

- **Resultado:** técnica SQLite 5,00 · PostgreSQL 4,56 · MySQL 4,22 · NoSQL 3,33 — total SQLite 4,83 · PostgreSQL 4,33 · MySQL 4,17 · NoSQL 3,17. Os dados são relacionais e pequenos: nenhuma parte pede NoSQL.

#### Preferências mantidas sem comparativo
- Linguagem: C# (.NET) — preferência declarada. Verificada em 2026-12-07: .NET 10 é LTS com suporte ativo até 14/11/2028; .NET 11 (STS) saiu em 10/11/2026 (dotnet.microsoft.com/Support/Policy, oficial). Roda como serviço systemd no Linux com o pacote oficial `Microsoft.Extensions.Hosting.Systemd` (nuget.org, oficial).

### 4. Estimativa de custo mensal (insumo do `[DONO]` da etapa 3)

Premissa de volume: ~300 gastos/mês no casal, metade por áudio de ~15 s, ~3 chamadas de IA por gasto (~1,5 mil tokens de entrada e ~200 de saída cada), ~2 mensagens do bot por gasto.

| Item | Cálculo | Custo/mês |
|---|---|---|
| WhatsApp Cloud API | ~600 respostas < 1.000 grátis | US$ 0 |
| Entendimento (OpenAI gpt-5.4-nano) | 1,35M × 0,20 + 0,18M × 1,25 | ~US$ 0,50 |
| Transcrição (OpenAI mini-transcribe) | 37,5 min × 0,003 | ~US$ 0,11 (Groq: centavos ou grátis) |
| Cloudflare Tunnel | plano gratuito | US$ 0 (+ domínio, se precisar comprar) |
| **Recorrente** | | **< US$ 1/mês** |
| Chip pré-pago (uma vez) | varejo ~R$ 15–17 | uma vez + recargas para manter a linha ativa `[LACUNA]` |

Se o volume dobrar, o custo de IA dobra e o WhatsApp continua dentro das 1.000 grátis até ~500 gastos/mês.

### 5. Skills externas candidatas

Busca feita com a `find-skills` no PC do Marcelo (15 termos da E1, 2026-12-07; saída em `devkit/find-skills-e1.txt`). Páginas lidas no skills.sh; o rótulo "Official" do diretório não é verificação do fabricante.

| Skill | Fonte | Para quê | Por que combina | Situação |
|---|---|---|---|---|
| `dotnet-webapi` | dotnet/skills (organização oficial dotnet no GitHub); 3 auditorias aprovadas | Endpoints ASP.NET Core (controllers ou minimal APIs), DTOs, erros, arquivos `.http` | O webhook e o app são ASP.NET Core em C# | candidata forte (aprovação na etapa 3) |
| `openai-docs` | openai/skills (repositório da OpenAI); usa o MCP de docs da OpenAI e pode rodar um script; Snyk com aviso | Consultar a documentação atual da API (modelos, parâmetros) | Só se a etapa 3 escolher OpenAI para transcrição/entendimento | candidata condicional |
| `whatsapp-cloud-api` | bellopushon/whatsapp-cloud-api (terceiro, 15 estrelas, desde fev/2026); Snyk com aviso; linguagem dos exemplos não informada | Referência de envio, webhooks, templates, status | Cobre a API escolhida, mas o dossiê da biblioteca já atende a E1 | candidata fraca — só depois de ler o repositório |
| `csharp-xunit` | github/awesome-copilot | Testes com xUnit | Combina com a diretiva "xUnit + FluentAssertions" (a validar) | anotada; SKILL.md não lido — ler se a diretiva for confirmada |

Descartadas: `cloudflare-tunnel` (okou-ai) — o conteúdo visível trata de autenticação do Cloudflare Access, não de montar o túnel; resultados de sqlite, transcription, whisper, systemd e readme — feitos para outras stacks (Android, Bun, Swift, vídeo) ou genéricos demais. "whatsapp" sozinho não retornou nada.

### 6. Viabilidade

| Incerteza | O que se descobriu (fonte) | Spike necessário? |
|---|---|---|
| Ligar o WhatsApp ao servidor de casa | Cloud API + túnel resolve sem abrir portas; número de teste da Meta permite começar antes do chip (dossiês) | Sim — receber texto e áudio no webhook pelo túnel, baixar o áudio e responder, com o número de teste |
| Qualidade da transcrição em pt-BR | Ambas as APIs são multilíngues; precisão real com sotaque e barulho não medida | Sim — transcrever 5–10 áudios reais com as duas APIs |
| Extração confiável de valor/fonte/segmento | Saída estruturada suportada (OpenAI) | Sim — ~20 frases de exemplo, contar acertos |
| Cobrança de serviço do WhatsApp | Fontes divergem; assumida a regra de 01/10/2026 | Conferir no painel da Meta durante o spike |
| Rodar 24h e voltar sozinho | Serviço systemd com pacote oficial; Docker também serve | Não |

### 7. Lacunas
- `[LACUNA: hardware do servidor (CPU/RAM) e se tem Docker]` — só importa se quiser transcrição/IA local (custo zero, dados em casa).
- `[LACUNA: domínio no DNS da Cloudflare]` — se o Marcelo já tem um domínio, o túnel sai de graça; senão, custo de um domínio.
- `[LACUNA: regras da operadora para manter o chip pré-pago ativo]`.
- `[LACUNA: verificação de empresa na Meta para uso pessoal]` — testar no spike.
- Privacidade: descrições dos gastos (e o áudio) vão para o provedor de IA; no plano gratuito do Gemini os dados são usados pelo Google. Pesa na etapa 3.

## E1 — Revisão de 2026-12-18 (serviço no PC pessoal)

> Situação: aprovada em 2026-12-18 (dúvidas [DONO] respondidas no fim da etapa 3). Substitui, só para estes itens, o que a seção "Fundação e E1" dizia sobre servidor Linux 24h, systemd e exposição do webhook. O resto daquela seção (transcrição, entendimento, banco, custo de IA) segue valendo.
> Restrição do Marcelo (2026-12-18): .NET 10 + EF Core + SQLite. Comparativo técnico: `<biblioteca>/comparativos/whatsapp-recebimento-pc-desligado.md`. Dossiês atualizados: `whatsapp-cloud-api`, `whatsapp-apis-nao-oficiais`, `cloudflare-tunnel`; novos: `rele-webhook-nuvem`, `windows-servico-dotnet`.

### 1. Pauta
| Item | Pergunta |
|---|---|
| Mensagens com o PC desligado | A Meta reenvia? Por quanto tempo? Dá para buscar as perdidas? |
| Alternativas ao recebimento direto | Relé sempre ligado e barato que guarda e o PC puxa |
| Não oficiais | O WhatsApp entrega o backlog ao reconectar? |
| Publicação no Windows | Serviço, caminho do banco, suspensão e Fast Startup |

### 2. O que se sabe
| Ponto | Achado | Confiança |
|---|---|---|
| Cloud API, endpoint fora do ar | Resposta diferente de 200 gera reenvio com frequência decrescente por até 7 dias; tentativas e intervalos não documentados; ordem e duplicidade não garantidas; idempotência pelo `id` (wamid) | Oficial (7 dias); média no resto |
| Depois de 7 dias | Meta descarta e não há API para buscar mensagens antigas (fonte de comunidade; não achada na doc oficial) | Comunidade |
| Áudio | O media ID vindo no webhook vale 7 dias; a URL de download vale 5 min e exige token | Oficial |
| Não oficiais (WAHA etc.) | Sem fonte sobre quanto tempo o WhatsApp guarda mensagens para aparelho vinculado offline; vinculado desconecta após 30 dias; risco de banimento permanece | Baixa |
| Relé Cloudflare Worker + D1 | Free: 100k req/dia, D1 com 5M leituras e 100k escritas/dia, sem expiração. **Queues no plano grátis retém só 24 h: não serve sozinho**. Custo US$ 0 para o volume do casal; ~50–100 linhas de JS/TS | Oficial (limites); desenho é recomendação do documentalista |
| Alternativa em nuvem | Azure Functions + Storage Queue (C#, TTL configurável, mais peças); AWS SQS não verificado | Média/baixa |
| Windows | Serviço com `AddWindowsService` + `sc.exe`; reinício por falha exige `Environment.Exit(1)`. **Armadilha:** serviço como LocalSystem não enxerga o `%LOCALAPPDATA%` do Marcelo (usa o perfil do sistema); o caminho do banco precisa ser explícito (ex.: `C:\ProgramData\ControleGastos\`) ou o serviço roda com a conta do usuário | Oficial |
| Fast Startup do Windows | Desligamento híbrido; sem fonte sobre o que acontece com serviços | Lacuna |
| Detectar que o PC ligou | Não detectar: laço de pull a cada 30–60 s com checkpoint; a primeira iteração depois de qualquer retomada recupera tudo | Recomendação |

### 3. Comparativo: receber mensagens com o PC desligado
Pesos: padrão do template (3·2·2·1·1). Critérios do Marcelo em N2: proficiência peso 2; alinhamento com preferências peso 1 (`preferencias.md`).

| Critério do Marcelo | Peso | A) Cloud API + túnel direto | B) Cloud API + relé Worker+D1 | C) WAHA no PC |
|---|---|---|---|---|
| Proficiência e suporte sozinho | 2 | 4 — ASP.NET + túnel | 3 — Worker em JS é fora do C#, mas pequeno | 3 — Docker no Windows, QR |
| Alinhamento com preferências | 1 | 4 — monolito | 3 — uma peça a mais, na nuvem | 3 — container extra, risco |

- **Resultado:** técnica A 3,33 · **B 4,00** · C 2,33; total A 3,50 · **B 3,75** · C 2,50. Mesma vencedora nas duas notas.
- **Atende "PC desligado: texto e áudio viram gastos ao ligar, sem duplicar nem pular"?** A: parcial (só até 7 dias, sem garantia de quando a Meta reenvia). B: sim para texto; áudio sim se o PC voltar em até 7 dias, a menos que o relé baixe o áudio no recebimento (R2/blob). C: incerto, sem fonte de backlog.
- Decisão fica para a etapa 3.

### 4. Armadilhas (valem para qualquer caminho com a Cloud API)
- O número precisa ser exclusivo da API; o número de teste da Meta serve só para desenvolver.
- Janela de 24 h: responder sobre mensagem processada depois disso só com template. Na E1 não há resposta ao usuário, então não pesa.
- Custo: Cloud API grátis para o volume (1.000/mês), relé grátis; recorrente segue < US$ 1/mês, sem domínio se usar relé (o relé tem URL própria `workers.dev`, a confirmar no spike).

### 5. Skills externas candidatas
Sem mudança em relação à seção anterior (`dotnet-webapi` deixa de ser necessária se o PC não receber webhook; a candidata passa a depender da escolha da etapa 3).

### 6. Viabilidade e spikes (etapa 4)
1. **Relé:** Worker + D1 com GET de verificação, POST com HMAC (`X-Hub-Signature-256`) e ack; com o número de teste, derrubar o recebimento por horas e medir quando a Meta reenvia (caso A).
2. **Serviço Windows:** serviço de teste como LocalSystem imprimindo o `LocalApplicationData`; ligar e desligar com Fast Startup ligado e desligado, vendo PID e hora de início.
3. **Áudio:** baixar um áudio pelo media ID perto dos 7 dias ou fazer o relé baixar no recebimento.
4. Opcional (só se o caminho C continuar na mesa): WAHA com o aparelho offline por 1–2 dias.

### 7. Lacunas
Intervalos reais do retry da Meta; se existe API de busca de mensagens (assumido que não); `start= auto` e Agendador de Tarefas não verificados; preços de Azure e SQS e retenção do SQS; política de chip pré-pago inativo; verificação de empresa na Meta para uso pessoal; se o relé deve guardar o áudio (custo de armazenamento).
