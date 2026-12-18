# E1-T10 — Docker: Dockerfile, compose, volume, segredos e reinício automático (F11)

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | desenvolvimento + spike |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T09 |
| Branch | `feat/e1-t10-docker` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
O serviço roda num contêiner Linux no Docker Desktop, com banco em volume, reinício automático e segredos fora do repositório.

## 3. Contexto atual
Docker 29.9.3 (Docker Desktop) instalado no PC, motor Linux via WSL2, parado quando o PC desliga (verificado em 2026-12-18). Não há Dockerfile nem compose.

## 4. Escopo

### Dentro
- `Dockerfile` multi-estágio (SDK 10 → runtime 10, Linux), usuário não root.
- `compose.yaml`: serviço com `restart: unless-stopped`, volume nomeado para o banco e para a pasta de mídia, variáveis de ambiente para segredos e opções (`.env` fora do repositório, com `.env.example`).
- `budget.json` montado somente leitura.
- Backup do volume (comando documentado).
- Spike: ligar e desligar o PC (com e sem Fast Startup, e hibernação) e conferir se o contêiner volta sozinho, com o Docker Desktop iniciando no login; escrita do SQLite/WAL no volume.

### Fora
- Publicar imagem em registro; o relé não roda em Docker (fica na Cloudflare).

## 5. Especificação
- ADR-003 (colado): "O serviço .NET 10 roda em contêiner Linux com Docker Compose, `restart: unless-stopped`, banco em volume nomeado ou pasta montada, segredos por variável de ambiente ou arquivo fora do repositório. O relé Cloudflare continua na nuvem." Consequência: o Docker Desktop só sobe após o login do Windows (opção "Start Docker Desktop when you sign in"); sem login, nada processa; aceito pelo Marcelo em 2026-12-18.
- O banco no sistema de arquivos Linux do contêiner (volume) evita problemas de SQLite/WAL sobre pasta do Windows montada.
- Critério da E1: "O serviço sobe sozinho quando o PC liga" (`01-escopo.md §6`, 6), com a ressalva do login.
- N2: backup do banco; segredos nunca versionados.

## 6. Passos de implementação
1. Dockerfile e `.dockerignore`.
2. `compose.yaml`, `.env.example`, volumes.
3. `docker compose build` e `up`; conferir a criação do banco no volume e o modo WAL.
4. Documentar o backup do volume.
5. Spike do reinício: registrar nos comentários o que acontece após desligar, ligar e hibernar.

## 7. Critérios de aceite
- [ ] CA-1: Dado `docker compose up -d` com o `.env` preenchido, então o serviço sobe, cria o banco no volume (WAL) e começa a buscar no relé.
- [ ] CA-2: Dado `docker compose down` e `up` de novo, então o banco persiste e nenhuma mensagem é duplicada.
- [ ] CA-3: Dado reiniciar o PC e logar, então o contêiner volta sozinho (resultado do spike, com e sem Fast Startup, e após hibernar).
- [ ] CA-4: Nenhum segredo está na imagem nem no repositório.
- [ ] CA-5: Existe um comando de backup do volume que gera um arquivo restaurável.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | N.A.: sem lógica própria | |
| Integração | Sim | Build da imagem e `compose up` com a fonte apontando para um relé de teste ou falso |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
CA-3: o Marcelo reinicia o PC e confirma que o contêiner voltou depois do login.

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- F11 ← `01-escopo.md §5`; Docker ← ADR-003 e pedido do Marcelo (2026-12-18)

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
