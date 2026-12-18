# E1-T05 — Fonte do relé: cliente HTTP que busca as mensagens pendentes

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | desenvolvimento |
| Tamanho | P (até meio dia) |
| Depende de | E1-T03, E1-T04 |
| Branch | `feat/e1-t05-fonte-do-rele` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Existe `RelayMessageSource`, implementação de `IMessageSource` que busca no relé com token e traduz o payload da Meta para `SourceMessage`.

## 3. Contexto atual
O contrato (T04) e as rotas do relé (T03) existem. Não há cliente HTTP.

## 4. Escopo

### Dentro
- `RelayMessageSource` com `HttpClient` via `IHttpClientFactory`, timeout curto, `RelayOptions` (URL, token) validadas na subida.
- Tradução do payload (texto e áudio) para `SourceMessage`; `seq` como checkpoint.
- Erro de rede ou HTTP vira exceção tratável pelo chamador (o backoff é da T09).

### Fora
- Baixar o áudio (T06); laço (T09).

## 5. Especificação
- ADR-004: checkpoint = `seq` do relé; timeout curto no `HttpClient` para não ficar preso em conexão morta depois de hibernar.
- Payload da Meta: dossiê `whatsapp-cloud-api` e o que a T03 grava (campos `from`, `id`, `timestamp`, `type`, `text.body`, `audio.id`).
- Token do relé só por variável de ambiente ou arquivo fora do repositório.

## 6. Passos de implementação
1. `RelayOptions` e registro do `HttpClient` nomeado.
2. Implementar `PullAsync` e o mapeamento; tipos que não sejam texto ou áudio são sinalizados sem derrubar o lote.
3. `OpenMediaAsync`: ponte para a T06.
4. Testes com `HttpMessageHandler` falso; teste manual contra o relé real se a T03 estiver publicada.

## 7. Critérios de aceite
- [ ] CA-1: Dado um relé que devolve texto e áudio, então a fonte devolve `SourceMessage` com `WaMessageId`, `From`, `Type`, `Timestamp` e texto ou `MediaRef`.
- [ ] CA-2: Dado `after=N`, então só chegam mensagens novas e o checkpoint devolvido é o maior `seq`.
- [ ] CA-3: Dado token inválido ou relé indisponível, então a fonte lança erro claro e o checkpoint não muda.
- [ ] CA-4: Dado um tipo não suportado (imagem, figurinha), então ele é sinalizado sem derrubar o lote.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | Sim | Mapeamento e erros com handler falso (CA-1 a CA-4) |
| Integração | Sim | Contra o relé local (`wrangler dev`) ou publicado |
| Interface | N.A.: sem interface | |

## 9. Verificação manual
N.A.: sem interface.

## 10. Pronto da tarefa
- [ ] Critérios de aceite atendidos, com evidência
- [ ] Testes obrigatórios passando (saída real nos comentários)
- [ ] Revisão aprovada (N2: a cada tarefa)
- [ ] Documentação técnica afetada atualizada · N.A.: README entra na T12
- [ ] Commit em Conventional Commits, pt-BR (`diretivas.md`, a validar)

## 11. Diretivas que se aplicam
xUnit + FluentAssertions; `sealed` por padrão; `record` para DTOs; async com `CancellationToken` propagado; Options pattern com validação na inicialização; `HttpClient` via `IHttpClientFactory`; datas UTC; dinheiro em `decimal`; nomes de código em inglês, mensagens ao usuário em pt-BR; segredos nunca versionados (`diretivas.md`, todas a validar). Monolito, sem abstração além do necessário (`principios.md §5`).

## 12. Rastreabilidade
- Fonte do relé ← ADR-002 e ADR-004

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
