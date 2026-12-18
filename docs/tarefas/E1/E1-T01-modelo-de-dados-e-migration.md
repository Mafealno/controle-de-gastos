# E1-T01 — Modelo de dados e migration da caixa de entrada

| Campo | Valor |
|---|---|
| Status | Feito |
| Entrega | E1 |
| Tipo | preparação |
| Tamanho | P (até meio dia) |
| Depende de | — |
| Branch | N.A.: sem git (a pasta não é repositório) |
| Skills externas aprovadas | — |

## 1. Solicitação
Pedido do Marcelo em 2026-12-18 (modo rápido): modelo de dados e migration da caixa de entrada de mensagens do WhatsApp, base da F15 (`01-escopo.md §5`, E1). Parte de um plano de mensagens atrasadas com as tarefas T01 a T10; só a T01 é desta rodada.

## 2. Objetivo
Existe um projeto .NET 8 com EF Core e SQLite, com as entidades `InboundMessage`, `Expense` e `Checkpoint`, uma migration inicial que cria o banco do zero em `%LOCALAPPDATA%\ControleGastos\gastos.db` em modo WAL, e testes que provam o índice único de `WaMessageId`.

## 3. Contexto atual
A pasta do projeto só tem `docs/`. Não há código, solução (`.sln`), entidade de gasto nem repositório git. Tudo é criado do zero. Ferramentas lidas no PC: SDKs 6.0.413, 9.0.301 e 10.0.402; runtime `Microsoft.NETCore.App` 8.0.30 presente; `dotnet-ef` global 10.0.14.

## 4. Escopo

### Dentro
- Solução e dois projetos: `src/ControleGastos` (biblioteca com o modelo e o acesso ao banco) e `tests/ControleGastos.Tests` (xUnit + FluentAssertions).
- Entidades `InboundMessage`, `Expense` (mínima), `Checkpoint`, enum `MessageStatus` e enum de tipo da mensagem (texto ou áudio).
- `GastosDbContext` com a configuração dos índices e das conversões.
- Migration inicial.
- Ponto único que decide o caminho do banco e aplica as migrations, ligando o modo WAL.
- Testes (seção 8).

### Fora
- Contrato `IMessageSource`, gravação idempotente (tratar a violação do índice), mídia, transcrição, processador de gastos, recuperação ao iniciar, resumo, fonte da API, serviço no Windows e testes de cenário (T02 a T10).
- Campos de negócio do gasto (fonte, segmento, pessoa, data, "a revisar"): ficam para a T05. A `Expense` desta tarefa só leva o que a restrição pedida exige.
- Orçamento, pessoas e segmentos (F01, F03).

## 5. Especificação
- **Plataforma:** .NET 8 (`net8.0`), EF Core 8 com provider SQLite (pedido do Marcelo, 2026-12-18). Versões exatas dos pacotes: a mais recente da linha 8.x que o `dotnet add package` resolver, lida no `.csproj`.
- **Banco:** `%LOCALAPPDATA%\ControleGastos\gastos.db`; modo WAL (pedido do Marcelo). O caminho deve poder ser trocado (os testes usam arquivo temporário).
- **InboundMessage** (tabela de entrada, chave única do WhatsApp):

| Campo | Tipo | Regra |
|---|---|---|
| `Id` | long | chave primária interna |
| `WaMessageId` | string | obrigatório; **índice único** |
| `From` | string | obrigatório (número de quem mandou) |
| `Type` | enum (texto, áudio) | obrigatório; gravado como texto no banco |
| `WaTimestamp` | DateTime (UTC) | horário da mensagem no WhatsApp |
| `ReceivedAt` | DateTime (UTC) | quando o serviço gravou |
| `RawPayload` | string | JSON bruto, obrigatório |
| `MediaPath` | string? | caminho do arquivo de áudio |
| `Transcript` | string? | transcrição |
| `Status` | `MessageStatus` | `Received`, `Processed`, `Ignored`, `Failed`; gravado como texto; padrão `Received` |
| `Attempts` | int | padrão 0 |
| `LastError` | string? | |
| `ProcessedAt` | DateTime? (UTC) | |

- **Expense** (mínima): `Id` (long), `SourceMessageId` (long, obrigatório, FK para `InboundMessage.Id`, **índice único**), `Amount` (decimal), `Description` (string). Os campos de negócio completos entram na T05.
- **Checkpoint:** `Source` (string, chave primária), `Position` (string, opaca, porque a API ainda não foi escolhida), `UpdatedAt` (DateTime UTC).
- Datas em UTC e dinheiro em decimal exato (`diretivas.md`, a validar). Nomes de código em inglês.

## 6. Passos de implementação
1. Criar a solução `ControleGastos.slnx` (formato do SDK 10), o projeto `src/ControleGastos` (`net8.0`) e `tests/ControleGastos.Tests` (xUnit, FluentAssertions, referência ao projeto). Instalar `Microsoft.EntityFrameworkCore.Sqlite` e `Microsoft.EntityFrameworkCore.Design` na linha 8.x.
2. Criar as entidades e enums conforme a seção 5.
3. Criar `GastosDbContext` com os índices únicos (`WaMessageId`; `Expense.SourceMessageId`), a FK, a conversão dos enums para texto e a chave de `Checkpoint`.
4. Gerar a migration inicial com `dotnet ef migrations add`.
5. Criar o ponto de abertura do banco: resolve o caminho padrão, cria a pasta, aplica as migrations e liga o WAL.
6. Escrever os testes (seção 8) e rodar build e testes de verdade.
7. Rodar a migration uma vez em arquivo temporário e conferir as tabelas e o `journal_mode`. Não criar o banco real em `%LOCALAPPDATA%` durante os testes.

## 7. Critérios de aceite
- [x] CA-1: Dado um caminho sem arquivo, quando as migrations são aplicadas, então o banco é criado com as tabelas `InboundMessages`, `Expenses` e `Checkpoints` e o índice único em `WaMessageId`.
- [x] CA-2: Dado uma mensagem gravada com `WaMessageId = X`, quando se grava uma segunda com o mesmo `WaMessageId`, então o `SaveChanges` falha por violação de unicidade e só uma linha existe.
- [x] CA-3: Dado um banco recém-criado, então `PRAGMA journal_mode` retorna `wal`.
- [x] CA-4: Dado um gasto com `SourceMessageId` já usado por outro gasto, então a gravação falha por unicidade; um gasto com `SourceMessageId` inexistente também falha (FK).
- [x] CA-5: Dada uma mensagem nova sem `Status` informado, então ela é lida de volta como `Received` com `Attempts = 0`.
- [x] CA-6: O caminho padrão do banco é `%LOCALAPPDATA%\ControleGastos\gastos.db`.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | N.A.: sem lógica própria além do caminho padrão (coberto por um teste simples do CA-6) | |
| Integração (banco) | Sim | CA-1 a CA-5 contra um SQLite real em arquivo temporário (não em memória, porque o WAL só existe em arquivo) |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface; a verificação é automatizada (passo 7).

## 10. Pronto da tarefa
- [x] Critérios de aceite atendidos, com evidência
- [x] Testes obrigatórios passando (saída real anexada nos comentários)
- [x] Revisão aprovada
- [x] Documentação técnica afetada atualizada · N.A.: ainda sem README de execução; entra com o serviço (T09)
- [x] Commit conforme as diretivas · N.A.: sem git

## 11. Diretivas que se aplicam
- Testes com xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; nomes completos; datas em UTC; dinheiro em decimal; `CancellationToken` em I/O assíncrono (`diretivas.md`, todas a validar: dizer na entrega em uma linha).
- Monolito, sem abstração além do necessário (`principios.md §5`, preferência "arquitetura de app pessoal").

## 12. Rastreabilidade
- Caixa de entrada com id do WhatsApp único e processamento sem duplicar ← `01-escopo.md §5` (F15) e §6 (E1, "pronta quando" 2)
- Banco SQLite ← `02-pesquisa.md` (comparativo de banco) e pedido do Marcelo de 2026-12-18
- .NET 8 ← pedido do Marcelo de 2026-12-18 (a pesquisa de 2026-12-07 mencionava .NET 10 LTS; o pedido direto prevalece)

## 13. Comentários
- 2026-12-18: card criado em modo rápido a partir da mensagem do Marcelo, que traz a especificação completa e pede a execução; tratado como aprovação do card. Divergência de processo: etapas 2 e 3 da E1 e a mudança de escopo de 2026-12-15 ainda sem aprovação formal; a tarefa não depende da escolha da API do WhatsApp.
- 2026-12-18: iniciada (retomada após queda da sessão anterior: solução .slnx, projetos, entidades, DbContext e DatabaseInitializer já existiam; faltam migration e testes).
- 2026-12-18: retomada após queda da sessão anterior; migration `InitialCreate` e `DatabaseTests.cs` (7 testes) criados; `DesignTimeDbContextFactory.cs` adicionado (fora do "Dentro" original) porque a biblioteca não tem startup project e o `dotnet ef` precisa dele; aponta para arquivo em %TEMP%, nunca para o banco real.
- 2026-12-18: evidência: `dotnet build ControleGastos.slnx` 0 avisos, 0 erros; `dotnet test` "Aprovado! Com falha: 0, Aprovado: 7, Ignorado: 0, Total: 7". `%LOCALAPPDATA%\ControleGastos` não existe (banco real não criado). Revisor: APROVADO, sem bloqueantes.
- 2026-12-18: nota para a T05/T08: SQLite não faz SUM/ORDER BY exato de decimal no EF Core (agregar em memória ou usar centavos); DateTime volta com Kind=Unspecified (tratar UTC ao ler).
- 2026-12-18: feito — modelo, migration inicial e testes da caixa de entrada.
