# ADR-002 — Recebimento do WhatsApp: Cloud API da Meta com relé Cloudflare Worker + D1 e busca pelo PC

| Campo | Valor |
|---|---|
| Situação | Ativa |
| Data | 2026-12-18 |
| Etapa | 3 · Solução |

## Contexto
O PC fica ligado só parte do tempo. A Meta reenvia o webhook por até 7 dias, sem garantia de intervalo, e não há API para buscar mensagens perdidas (pesquisa 2026-12-18). Critério da E1: com o PC desligado, textos e áudios viram gastos ao ligar, sem duplicar nem pular.

## Opções consideradas
1. **A) Cloud API + túnel direto ao PC** — técnica 3,33 / total 3,50; só atende em parte (até 7 dias, sem garantia).
2. **B) Cloud API + relé Cloudflare (Worker + D1), PC busca (pull)** — técnica 4,00 / total 3,75; US$ 0 no plano gratuito; ~100 linhas de JS.
3. **C) WAHA/não oficial no PC** — técnica 2,33 / total 2,50; sem fonte de backlog; risco de banimento.
4. D) Relé em Azure Function + Storage Queue (tudo em C#) — mais peças, preço não verificado, conta nova.

## Decisão
B. O Worker valida a assinatura da Meta (HMAC-SHA256 com `X-Hub-Signature-256`), grava só o JSON no D1 com `INSERT OR IGNORE` por `wamid` e responde 200. O PC busca `GET /pending?after=seq` com token próprio. O áudio é baixado pelo PC, pelo media ID (vale 7 dias).

## Por quê
É o único caminho que cumpre o critério sem depender do reenvio da Meta, custa US$ 0 e deixa o PC só com conexões de saída (sem túnel nem domínio). Ranking mantido (mesma vencedora nas duas notas).

## Consequências
- Uma conta Cloudflare e uma peça em JS fora do monolito; a poda por idade fica no relé, com retenção de semanas.
- Áudio perde-se se o PC ficar mais de 7 dias desligado (Marcelo liga o PC todo dia ou dia sim, dia não, então é improvável): a mensagem vira `Failed` com motivo "mídia expirada" e entra como "a revisar", nunca é descartada. Se virar problema real, o relé passa a baixar o áudio no recebimento.
- Segredos do Worker: app secret, verify token e token do PC.
- Spikes: tempo de CPU do HMAC no plano gratuito, retry real da Meta, expiração do áudio.
