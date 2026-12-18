# E1-T02 — Repositório, migração para .NET 10 e caminho do banco por configuração

| Campo | Valor |
|---|---|
| Status | Feito |
| Entrega | E1 |
| Tipo | preparação |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T01 |
| Branch | `feat/e1-t02-preparar-repositorio-e-net10` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
O projeto é um repositório git, compila e testa em `net10.0` com EF Core 10, e o caminho do banco vem de configuração (padrão `%LOCALAPPDATA%\ControleGastos\gastos.db` em desenvolvimento).

## 3. Contexto atual
Sem git. Solução `ControleGastos.slnx`, projetos `src/ControleGastos` e `tests/ControleGastos.Tests` em `net8.0`, pacotes EF Core Sqlite e Design 8.0.34, 7 testes passando. `InboundMessage` (`WaMessageId` único, `Status` Received/Processed/Ignored/Failed, `Attempts`, `LastError`, `RawPayload`, `MediaPath`, `Transcript`), `Expense` mínima (`SourceMessageId` único) e `Checkpoint` (`Source`, `Position` opaca) em `src/ControleGastos/Data/` (E1-T01, feita em `net8.0`). `DatabaseInitializer` já aceita o caminho como parâmetro; `DesignTimeDbContextFactory` aponta para `%TEMP%`.

## 4. Escopo

### Dentro
- `git init`, `.gitignore` para .NET, commit inicial do que existe (Conventional Commits).
- `net10.0` nos dois projetos; pacotes EF Core Sqlite e Design na linha 10.x; testes ajustados se preciso.
- Revisar a migration `InitialCreate` para o EF Core 10: regerar só se o snapshot divergir, mantendo o esquema da T01.
- Opção de configuração para o caminho do banco (Options pattern, validação na subida), com o padrão de `%LOCALAPPDATA%`.

### Fora
- Dockerfile e compose (T10); relé; qualquer funcionalidade nova.

## 5. Especificação
- ADR-001: .NET 10 (LTS, suporte até 14/11/2028), EF Core, SQLite em WAL, monolito. Origem: `docs/decisoes/ADR-001-plataforma-dotnet10-efcore-sqlite.md`.
- ADR-003: produção usa volume do Docker; `%LOCALAPPDATA%` é só o padrão de desenvolvimento. Origem: `docs/decisoes/ADR-003-publicacao-docker-e-banco-em-volume.md`.
- `diretivas.md`: segredos fora do repositório; Conventional Commits em pt-BR.
- SDK 10.0.402 presente na máquina (`dotnet --list-sdks`).

## 6. Passos de implementação
1. `git init`; `.gitignore` (bin, obj, `*.db`, `*.db-wal`, `*.db-shm`, `.env`, `budget.json`, segredos); primeiro commit.
2. Trocar `TargetFramework` para `net10.0` e os pacotes para 10.x nos dois `.csproj`; `dotnet build`.
3. Conferir a migration: `dotnet ef migrations has-pending-model-changes`; se divergir, regerar a `InitialCreate` (não há banco em produção ainda).
4. Criar `DatabaseOptions` (`DatabasePath`) com validação; o `DatabaseInitializer` passa a usá-la.
5. Rodar os testes da T01 de novo; acrescentar o teste do caminho vindo de configuração.
6. Commit(s) por assunto.

## 7. Critérios de aceite
- [x] CA-1: Dado o repositório, então `dotnet build` e `dotnet test` passam em `net10.0` com os 7 testes da T01.
- [x] CA-2: Dada a migration em EF Core 10, então criar o banco do zero gera as mesmas tabelas e os mesmos índices únicos da T01.
- [x] CA-3: Dado `DatabasePath` configurado, então o banco é criado nesse caminho; sem configuração, usa o padrão em `%LOCALAPPDATA%`.
- [x] CA-4: Dado `DatabasePath` vazio ou inválido, então a aplicação falha na inicialização com mensagem clara.
- [x] CA-5: `git status` limpo e o `.gitignore` impede versionar `*.db` e segredos.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Validação do `DatabaseOptions` (CA-4) |
| Integração (banco) | Sim | Os testes da T01 em `net10.0` e CA-3 contra SQLite em arquivo temporário |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface.

## 10. Pronto da tarefa
- [x] Critérios de aceite atendidos, com evidência
- [x] Testes obrigatórios passando (saída real nos comentários)
- [x] Revisão aprovada (N2: a cada tarefa)
- [x] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [x] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- Migrar a T01 para .NET 10 ← pedido do Marcelo (2026-12-18) e ADR-001
- Repositório e Conventional Commits ← `03-solucao.md` (versionamento da E1)

## 13. Comentários
- 2026-12-18: card criado. Pendência registrada na aprovação do briefing (T01 em `net8.0`).
- 2026-12-18: iniciada.
- 2026-12-18: evidência: build 0 avisos/0 erros em net10.0; `dotnet test`: 14 aprovados, 0 falhas; `has-pending-model-changes`: sem mudanças; `%LOCALAPPDATA%\ControleGastos` não existe. Revisor: APROVADO. CA-4 coberto no validador; a falha na subida (host) vai para a E1-T09 (CA-6 acrescentado).
- 2026-12-18: feito — repositório git, .NET 10 + EF Core 10.0.16, `DatabaseOptions` validado.
