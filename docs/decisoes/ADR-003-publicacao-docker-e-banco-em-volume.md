# ADR-003 — Publicação: tudo em Docker, banco em volume

| Campo | Valor |
|---|---|
| Situação | Ativa. Substitui a versão de 2026-12-18 que previa serviço do Windows |
| Data | 2026-12-18 |
| Etapa | 3 · Solução |

## Contexto
O PC fica ligado parte do tempo, todo dia ou dia sim, dia não (Marcelo, 2026-12-18). O Marcelo quer tudo rodando no Docker. O Docker Desktop já está instalado (Docker 29.9.3; motor Linux via WSL2, parado quando o PC desliga). A T01 fixou o caminho padrão `%LOCALAPPDATA%\ControleGastos\gastos.db`; o caminho já é configurável.

## Opções consideradas
1. **Contêiner Linux do serviço .NET 10 (Docker Desktop/WSL2), `restart: unless-stopped`, banco SQLite num volume.**
2. Serviço do Windows em conta restrita (versão anterior desta ADR; recusada pelo Marcelo).

## Decisão
Opção 1: o serviço .NET 10 roda em contêiner Linux com Docker Compose, `restart: unless-stopped`, banco em volume nomeado ou pasta montada, segredos por variável de ambiente ou arquivo fora do repositório. O relé Cloudflare continua na nuvem: não pode rodar no PC, pois precisa estar ligado com o PC desligado.

## Por quê
Preferência do Marcelo, e o Docker Desktop já existe nesta máquina. Evita a armadilha do LocalSystem e do `%LOCALAPPDATA%`. O banco no sistema de arquivos Linux do contêiner (volume) evita problemas de SQLite/WAL sobre pasta do Windows montada.

## Consequências
- **Docker Desktop precisa subir com o login do Windows** (opção "Start Docker Desktop when you sign in") e com o motor iniciado; sem login, o contêiner não sobe. É uma limitação a avisar no README e testar no spike. Se o PC ligar sem ninguém logar, nada processa até o login.
- O banco de produção sai de `%LOCALAPPDATA%` (padrão de desenvolvimento): fica no volume. Backup copia o volume (`docker run` com tar ou pasta montada).
- Hibernação e Fast Startup: o motor do Docker precisa voltar sozinho; spike.
- A E1-T10 cria o `Dockerfile` e o `compose.yaml`; a E1-T02 migra o projeto para `net10.0`.
