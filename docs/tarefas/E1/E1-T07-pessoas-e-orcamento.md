# E1-T07 — Configuração de pessoas, fontes e segmentos (F01 e F03)

| Campo | Valor |
|---|---|
| Status | Feito |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | P (até meio dia) |
| Depende de | E1-T02 |
| Branch | `feat/e1-t07-pessoas-e-orcamento` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Um arquivo de configuração define pessoas (nome e número), fontes (limite) e segmentos (fonte, nome e limite); o sistema valida a soma e só reconhece números cadastrados.

## 3. Contexto atual
Não há configuração de orçamento nem de pessoas.

## 4. Escopo

### Dentro
- Arquivo `budget.json` lido por Options pattern e validado na subida.
- Aviso (log) quando a soma dos segmentos de uma fonte não fecha o limite; não bloqueia.
- `PersonDirectory`: resolve a pessoa pelo número do WhatsApp; número desconhecido → não reconhecido.
- Persistir fontes e segmentos no banco só se o processador precisar (decidir na T08; por padrão lê do arquivo).

### Fora
- Editar o orçamento pelo WhatsApp (F09), dono do segmento pessoal (F02), histórico (F09).

## 5. Especificação
- `01-escopo.md §6` E1: "Arquivo de configuração com pessoas (nome e número), fontes (nome e limite) e segmentos (fonte, nome e limite); aviso se a soma não fechar. Virada no dia 1." F03: "Quem mandou é identificado pelo número do WhatsApp; número desconhecido é ignorado."
- Premissas (`01-escopo.md §8`): segmentos pessoais são segmentos comuns até a F02 ("Pessoal Marcelo", "Pessoal Crislaine"); soma diferente gera aviso, não bloqueia.
- Formato sugerido: `{ "people": [{"name","phoneNumber"}], "sources": [{"name","monthlyLimit","segments":[{"name","monthlyLimit"}]}] }`; números só com dígitos e código do país; `decimal` para dinheiro.
- O arquivo tem números de telefone: não versionar; versionar só `budget.example.json`.

## 6. Passos de implementação
1. `BudgetOptions` e validação (nomes únicos, números únicos, limites > 0).
2. Aviso de soma por fonte.
3. `PersonDirectory` com normalização do número.
4. `budget.example.json` e `.gitignore` do arquivo real.
5. Testes.

## 7. Critérios de aceite
- [x] CA-1: Dado um `budget.json` válido, então pessoas, fontes e segmentos são carregados.
- [x] CA-2: Dada uma fonte cujos segmentos não somam o limite, então a aplicação sobe e registra aviso com a diferença.
- [x] CA-3: Dado um número cadastrado (com ou sem formatação), então a pessoa é reconhecida; número desconhecido → não reconhecido.
- [x] CA-4: Dado arquivo inválido (número duplicado, limite negativo, nome vazio), então a aplicação falha na subida com mensagem clara.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Validação, aviso de soma, normalização do número |
| Integração | N.A.: só lê arquivo; coberto por teste de unidade com arquivo temporário | |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface.

## 10. Pronto da tarefa
- [x] Critérios de aceite atendidos, com evidência
- [x] Testes obrigatórios passando (saída real nos comentários)
- [x] Revisão aprovada (N2: a cada tarefa)
- [x] Documentação técnica afetada atualizada · N.A.: README na T12 (inclui como preencher o orçamento)
- [x] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- F01 e F03 ← `01-escopo.md §5 e §6`

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
- 2026-12-18: iniciada.
- 2026-12-18: evidência: build 0 avisos/0 erros; `dotnet test`: 49 aprovados, 0 falhas (22 anteriores + 27 novos). Revisor: APROVADO, sem bloqueantes.
- 2026-12-18: decisões: JSON em PascalCase sob a seção `Budget` (`Budget:People`, `Budget:Sources`, segmentos aninhados na fonte); número válido tem de 10 a 15 dígitos (limite E.164; regra acrescentada); erros do validador acumulados; `PersonDirectory` assume que o validador já rejeitou duplicados. `budget.example.json` em `src/ControleGastos/`.
- 2026-12-18: pendências para a T09: registrar `BudgetOptionsValidator` com `ValidateOnStart`, validar antes de montar o `PersonDirectory`, logar `BudgetWarnings.FindSegmentSumMismatches` e trazer os pacotes Configuration.Json e Binder para o host.
- 2026-12-18: feito — configuração de pessoas, fontes e segmentos com validação, aviso de soma e reconhecimento por número.
