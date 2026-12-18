# controle-gastos — Solução

> Etapa 3 do devkit. `## Fundação` é decidida no ciclo da E1; cada entrega acrescenta a sua seção só com as decisões novas. Nunca reescrever seções anteriores: mudança na fundação só por ADR nova que substitui a anterior.
> Referências: `01-escopo.md` · `02-pesquisa.md` · ADRs em `decisoes/` · Porte: Médio · Nível de rigor: N2

## Fundação

> Situação: aprovada em 2026-12-18

### Fatos usados para decidir
- Roda no PC pessoal Windows, ligado todo dia ou dia sim, dia não (Marcelo, 2026-12-18), em Docker (Docker Desktop 29.9.3 já instalado). Dois usuários, ~300 mensagens/mês.
- Restrição do Marcelo (2026-12-18): .NET 10, EF Core e SQLite.
- Sem confirmação nem resposta ao usuário na E1; gasto duvidoso fica "a revisar".
- A Meta reenvia webhook por até 7 dias, sem API de busca (pesquisa 2026-12-18).

### Decisões de fundação
| Decisão | Escolha | Por quê | Origem | ADR |
|---|---|---|---|---|
| Plataforma | .NET 10, EF Core, SQLite (WAL), monolito | Suporte pelo Marcelo; dados pequenos e relacionais | preferência declarada · banco: técnica 5,00 / total 4,83 | ADR-001 |
| Recebimento do WhatsApp | Cloud API da Meta + relé Cloudflare Worker + D1; PC busca | Único que cumpre "PC desligado, sem duplicar nem pular", US$ 0 | ranking: técnica 4,00 / total 3,75 (mesma vencedora) · recomendação do time | ADR-002 |
| Publicação | Tudo em Docker (contêiner Linux do serviço .NET 10 no Docker Desktop, `restart: unless-stopped`, banco SQLite em volume); relé na nuvem | Pedido do Marcelo; Docker Desktop já instalado | pedido do Marcelo (2026-12-18) | ADR-003 |
| Transcrição de áudio | OpenAI mini-transcribe | Melhor nota em pt-BR | ranking: técnica 4,78 / total 4,75 | — |
| Entendimento da mensagem | OpenAI nano com saída estruturada (JSON) | Melhor nota; uma conta e uma chave só | ranking: técnica 4,89 / total 4,83 | — |

### Arquitetura
```mermaid
flowchart LR
  M[WhatsApp / Meta] -->|webhook + HMAC| R[Relé Cloudflare Worker + D1]
  P[Contêiner Docker do serviço .NET 10 no PC Windows] -->|busca a cada 10 s, token| R
  P -->|baixa o áudio pelo media ID| M
  P --> I[(SQLite: caixa de entrada)]
  I --> X[Processador] -->|transcrição / entendimento| O[OpenAI]
  X --> G[(SQLite: gastos)]
```
O processador só lê da caixa de entrada. HMAC validado só no relé; o PC confia no relé pelo token.

### Custo
Recorrente < US$ 1/mês (pesquisa 2026-12-07: OpenAI ~US$ 0,60; Cloud API e relé no plano gratuito). Chip pré-pago uma vez, mais recargas (lacuna). Sem domínio.

### Práticas aplicadas e por quê
| Prática | Por que |
|---|---|
| Idempotência por `wamid` nos dois lados (relé e caixa) | A Meta não garante ordem nem ausência de duplicata |
| Segredos fora do repositório (variável de ambiente do contêiner ou arquivo fora do repositório) | N2 |
| Backup do volume do banco | N2: dados financeiros |
| Aceitar só números cadastrados | N2 |

## E1

> Situação: em debate (aprovação do Marcelo no fim da etapa 3)

### Decisões da entrega
| Decisão | Escolha | Por quê | Origem | ADR |
|---|---|---|---|---|
| Contrato da fonte | `IMessageSource` (pull com checkpoint, `OpenMediaAsync`), sem ack no contrato | Troca de fonte sem tocar no processador | painel · time | ADR-004 |
| Laço de busca | A cada 10 s (configurável), recupera ao subir, backoff até 60 s, timeout curto | Critério "poucos segundos" com PC ligado | painel · time | ADR-004 |
| Áudio vencido (> 7 dias) | Improvável (PC ligado pelo menos dia sim, dia não); se ocorrer, `Failed` com "mídia expirada", entra "a revisar" e aparece no resumo do atraso | Nunca descartar | Marcelo aceitou o risco | ADR-002 |
| Testes | xUnit + FluentAssertions; teste de cenário "matar entre busca e gravação" | Diretiva (a validar) e critério da E1 | diretiva | — |
| Versionamento | Iniciar repositório git e Conventional Commits em pt-BR na tarefa de migração | Diretiva (a validar); a pasta ainda não é repositório | premissa | — |

### Plano de documentação da entrega
| Formato | Para quem | Como é produzido | Onde fica |
|---|---|---|---|
| README (subir o Docker Compose, configurar o relé e o orçamento, backup) | Marcelo | facilitador · redator | `README.md` |
| Guia rápido de uma página com exemplos de mensagens | Crislaine | redator | `docs/guia-rapido.md` |

### Viabilidade (spikes na etapa 4)
1. Relé: Worker + D1 com verificação, HMAC e rota de busca; derrubar o recebimento por horas e medir o reenvio da Meta. Sucesso: nenhuma mensagem perdida nem duplicada.
2. Docker: contêiner com `restart: unless-stopped` voltando sozinho depois de desligar e ligar o PC (com e sem Fast Startup e hibernação), com o Docker Desktop iniciando no login; escrita do SQLite/WAL no volume.
3. Áudio: baixar pelo media ID perto dos 7 dias.
4. Qualidade: ~10 áudios reais na transcrição e ~20 frases no entendimento.

### Skills externas da entrega
| Skill | Para quê | Recomendação do time |
|---|---|---|
| `dotnet-webapi` | Endpoints ASP.NET | Recusar: o PC não recebe webhook |
| `openai-docs` | Documentação atual da API da OpenAI | Opcional; só se faltar documentação na etapa 5 |
| `csharp-xunit` | Testes | Recusar (sem ganho para o uso) |
| `whatsapp-cloud-api` (terceiro) | Referência | Recusar: o dossiê da biblioteca basta |

### Em aberto
- Skills externas: `openai-docs` opcional; `dotnet-webapi`, `csharp-xunit` e `whatsapp-cloud-api` recusadas (2026-12-18).
- Docker Desktop só sobe após o login do Windows: aceito pelo Marcelo.
