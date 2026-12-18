# Relé Cloudflare (Worker + D1)

Recebe os webhooks da Cloud API do WhatsApp, valida a assinatura, guarda o JSON de cada mensagem no D1 (sem duplicar por `wamid`) e deixa o PC buscar o que está pendente. Decisão: `docs/decisoes/ADR-002-recebimento-cloud-api-rele-cloudflare.md`.

## Rotas

| Rota | O que faz |
|---|---|
| `GET /webhook` | Verificação da Meta: com `hub.mode=subscribe` e `hub.verify_token` igual a `VERIFY_TOKEN`, devolve só o `hub.challenge` (200); senão 403. |
| `POST /webhook` | Valida `X-Hub-Signature-256` (`sha256=` + HMAC-SHA256 do corpo bruto com `APP_SECRET`); inválida: 401, nada gravado. Grava cada mensagem de `entry[].changes[].value.messages[]` com `INSERT OR IGNORE` por `wamid` e só então responde 200. Payload sem mensagens (status) responde 200 sem gravar. |
| `GET /pending?after=<seq>&limit=<n>` | Exige `Authorization: Bearer <PC_TOKEN>` (senão 401). Devolve `{ "messages": [{ "seq", "wamid", "payload" }], "nextSeq" }` com `seq` > `after`, em ordem crescente. `limit` padrão 100, máximo 500. `nextSeq` é o último `seq` devolvido (ou `after` se não houver nada). |

Poda: Cron Trigger diário (03:00 UTC) apaga mensagens com `received_at` mais antigo que `RETENTION_DAYS` (variável em `wrangler.jsonc`, padrão 30).

## Segredos

`APP_SECRET`, `VERIFY_TOKEN` e `PC_TOKEN` existem só como bindings (nunca no repositório). Localmente, copie `.dev.vars.example` para `.dev.vars` (ignorado pelo git).

## Testes

```
cd relay
npm install
npm test          # Vitest com @cloudflare/vitest-pool-workers (D1 local em memória)
npm run typecheck
```

O npm 11 não roda scripts de instalação por padrão; os binários do workerd vêm por dependência opcional, então os testes rodam sem habilitá-los.

Para subir o relé local: `npm run migrate:local` e depois `npm run dev`.

## Como publicar (ainda não executado)

1. `npx wrangler d1 create controle-de-gastos-relay` e colocar o `database_id` devolvido em `wrangler.jsonc`.
2. `npx wrangler d1 migrations apply controle-de-gastos-relay --remote`.
3. `npx wrangler secret put APP_SECRET`, `VERIFY_TOKEN` e `PC_TOKEN` (app secret do app da Meta; verify token e token do PC escolhidos por nós, longos e aleatórios).
4. `npx wrangler deploy`.
5. Na Meta: configurar o webhook com a URL `https://<worker>.workers.dev/webhook` e o mesmo verify token; assinar o campo `messages`.
