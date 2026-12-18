# ADR-001 — Plataforma: .NET 10, EF Core e SQLite, monolito

| Campo | Valor |
|---|---|
| Situação | Ativa |
| Data | 2026-12-18 |
| Etapa | 3 · Solução |

## Contexto
O Marcelo dá suporte sozinho a C#, o app é para duas pessoas (N2) e os dados são relacionais e pequenos. Em 2026-12-18 ele fixou .NET 10 com EF Core e SQLite. A T01 foi feita em `net8.0`.

## Opções consideradas
1. **.NET 10 + EF Core + SQLite, um processo só.**
2. PostgreSQL ou MySQL: nota total menor (comparativo de banco 2026-12-07: SQLite 5,00 técnica / 4,83 total).

## Decisão
Monolito .NET 10 (LTS) com EF Core e SQLite em modo WAL.

## Por quê
Preferência declarada do Marcelo (C#, monolito, versão atual do .NET) e vencedor do comparativo de banco. .NET 10 é LTS com suporte até 14/11/2028 (dotnet.microsoft.com, oficial, verificado em 2026-12-07).

## Consequências
- A E1-T01 precisa migrar de `net8.0` para `net10.0` (EF Core 10), tarefa própria na etapa 4.
- `decimal` e `DateTime` no SQLite exigem cuidado (agregar em memória ou usar centavos; tratar UTC ao ler).
