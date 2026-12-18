# E1-T03 — Relé Cloudflare (Worker + D1) que guarda os webhooks do WhatsApp

| Campo | Valor |
|---|---|
| Status | Em andamento |
| Entrega | E1 |
| Tipo | desenvolvimento + spike |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T02 (repositório) |
| Branch | `feat/e1-t03-rele-cloudflare` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Um Worker publicado na Cloudflare recebe o webhook da Cloud API da Meta (verificação e mensagens), valida a assinatura, guarda o JSON no D1 sem duplicar, e o PC consegue listar o que está pendente.

## 3. Contexto atual
O projeto não tem código do relé. A solução (`03-solucao.md`, ADR-002) define o desenho. Não há conta Cloudflare nem app Meta confirmados.

## 4. Escopo

### Dentro
- Pasta `relay/` no repositório (Worker, `wrangler.toml`, esquema D1).
- `GET /webhook`: verificação da Meta (`hub.mode`, `hub.verify_token`, devolve `hub.challenge`).
- `POST /webhook`: valida `X-Hub-Signature-256` (HMAC-SHA256 do corpo bruto com o app secret); extrai as mensagens; `INSERT OR IGNORE` por `wamid`; responde 200 depois de gravar.
- `GET /pending?after=<seq>&limit=<n>`: exige `Authorization: Bearer <token do PC>`; devolve mensagens com `seq` crescente.
- Poda por idade (retenção de semanas) por tarefa agendada.
- Spike: com o relé respondendo erro por horas e o número de teste da Meta, medir quando a Meta reenvia e se há duplicata.

### Fora
- Cliente no PC (T05); baixar áudio no relé (ADR-002: o PC baixa); qualquer resposta ao usuário.

## 5. Especificação
- ADR-002 (colado): "O Worker valida a assinatura da Meta (HMAC-SHA256 com `X-Hub-Signature-256`), grava só o JSON no D1 com `INSERT OR IGNORE` por `wamid` e responde 200. O PC busca `GET /pending?after=seq` com token próprio. O áudio é baixado pelo PC, pelo media ID (vale 7 dias)."
- Limites do plano gratuito (dossiê `rele-webhook-nuvem`, 2026-12-18): Workers 100k requisições/dia, 10 ms de CPU, 50 subrequests; D1 5M leituras/dia, 100k escritas/dia, 5 GB, sem expiração; **Queues no gratuito retém só 24 h: não usar**.
- Segredos do Worker (`wrangler secret`): app secret, verify token, token do PC. Nunca no repositório.
- Resposta 200 só depois da gravação. `seq` como `INTEGER PRIMARY KEY AUTOINCREMENT`.
- Formato do payload: `C:/Users/mafea/source/repos/devkit/biblioteca/whatsapp-cloud-api/dossie.md` e `.../rele-webhook-nuvem/dossie.md`.

## 6. Passos de implementação
1. Criar conta/projeto Cloudflare e app Meta com o número de teste (ver dependências externas nos comentários).
2. `wrangler init` em `relay/`; esquema D1 (`messages(seq, wamid UNIQUE, received_at, payload)`).
3. Implementar `GET /webhook` e `POST /webhook` com HMAC (Web Crypto) e `INSERT OR IGNORE`.
4. Implementar `GET /pending` com token e `limit`.
5. Implementar a poda agendada.
6. Testes do Worker (HMAC válido e inválido, duplicata, token errado) com D1 local.
7. Spike: simular indisponibilidade, anotar quando a Meta reenvia e se mandou duplicata; medir o CPU do HMAC.
8. Registrar os achados nos comentários e atualizar o dossiê do relé na biblioteca.

## 7. Critérios de aceite
- [ ] CA-1: Dado o verify token certo, quando a Meta chama `GET /webhook`, então o relé devolve o `hub.challenge`; com token errado devolve 403.
- [ ] CA-2: Dado um `POST /webhook` com assinatura inválida, então 401/403 e nada é gravado.
- [ ] CA-3: Dado um `POST` válido, então a mensagem é gravada e a resposta é 200; o mesmo `wamid` enviado duas vezes gera uma só linha.
- [ ] CA-4: Dado `GET /pending?after=N` com o token certo, então devolve só mensagens com `seq` > N, em ordem; sem token ou com token errado, 401.
- [ ] CA-5: Dado o relé fora do ar por horas, quando volta, então as mensagens reenviadas pela Meta ficam gravadas sem duplicar (resultado do spike registrado, com o tempo de reenvio).
- [ ] CA-6: O HMAC roda dentro do limite de CPU do plano gratuito (medido).

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | HMAC, parse do payload, token |
| Integração | Sim | Worker com D1 local (`wrangler dev`): CA-1 a CA-4 |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
CA-5 (spike) exige o número de teste da Meta; o Marcelo ajuda a criar as contas, o resto é automatizado.

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada (`relay/README.md`: como publicar, segredos e rotas)
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- Relé guarda só o JSON, HMAC no relé ← ADR-002
- Spike do relé ← `03-solucao.md` (Viabilidade)
- Idempotência por `wamid` ← `03-solucao.md` (Práticas)

## 13. Comentários
- 2026-12-18: card criado.
- Dependências externas: conta Cloudflare (gratuita); app na Meta com número de teste; app secret e verify token. Quem resolve: Marcelo (criar as contas); o time guia o passo a passo.
- 2026-12-18: iniciada pela parte que não depende da Meta (relay/ local: esquema D1, rotas, HMAC, token, testes). Conta Cloudflare validada via wrangler (OAuth, d1 write). Pendente da Meta: app, número de teste, app secret, spike CA-5. Sem deploy nem recurso remoto até a Meta estar pronta.
- 2026-12-18: parte local pronta e revisada (APROVADO): `relay/` com rotas, HMAC sobre o corpo bruto, tempo constante, D1 local, poda; `npm test` 19 aprovados (18 + teste de falha fechada com segredo ausente, sugestão do revisor aplicada) e `tsc --noEmit` sem erros; `npm audit --omit=dev` sem vulnerabilidades. CA-1 a CA-4 atendidos. Status segue "Em andamento".
- 2026-12-18: pendentes: CA-5 (spike de reenvio com o app da Meta e o número de teste) e CA-6 (CPU do HMAC no Cloudflare), mais deploy (`d1 create`, `migrations apply --remote`, `secret put`, `deploy`) e atualizar o dossiê `rele-webhook-nuvem`. Quem resolve: Marcelo (app da Meta e cadastro do webhook). Débitos: migrar `@cloudflare/vitest-pool-workers` para `@cloudflare/vitest-plugin`; `compatibility_date` 2026-08-01 (limite do workerd instalado).
