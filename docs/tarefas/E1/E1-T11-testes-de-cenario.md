# E1-T11 — Testes de cenário da E1 (PC desligado e ligado, duplicatas, interrupção)

| Campo | Valor |
|---|---|
| Status | A fazer |
| Entrega | E1 |
| Tipo | teste |
| Tamanho | M (até 1 dia) |
| Depende de | E1-T09 |
| Branch | `feat/e1-t11-testes-de-cenario` (repositório criado na E1-T02) |
| Skills externas aprovadas | — |

## 1. Solicitação
Etapa 4 da E1 (2026-12-18), a partir do plano T01 a T10 do Marcelo, da solução aprovada (`03-solucao.md`, ADR-001 a 004) e de `01-escopo.md §6`.

## 2. Objetivo
Os critérios "Pronta quando" 1 a 5 da E1 viram testes automatizados de ponta a ponta contra SQLite real e relé falso.

## 3. Contexto atual
As peças existem separadas, com testes por tarefa, mas nenhum cenário completo.

## 4. Escopo

### Dentro
- Cenários com fonte de relé falsa que acumula mensagens enquanto o serviço está "desligado".
- Cenários: texto e áudio acumulados → ao subir viram gastos; desligar e ligar não duplica nem pula; mensagem nova com o serviço ligado vira gasto no próximo ciclo; mensagem incompleta fica "a revisar"; número desconhecido não gera gasto; matar o processo entre a busca e a gravação.

### Fora
- Spikes manuais de nuvem (T03) e Docker (T10).

## 5. Especificação
- `01-escopo.md §6` E1, "Pronta quando": 1) com o PC desligado, textos e áudios viram gastos ao ligar; 2) desligar e ligar de novo não duplica nem pula; 3) com o PC ligado, mensagem nova vira gasto em poucos segundos; 4) incompleta ou não entendida fica "a revisar"; 5) número não cadastrado não gera gasto; 6) sobe sozinho (T10).
- ADR-004: teste obrigatório de interrupção entre a busca e a gravação.
- Diretiva: o nome de cada teste cita o cenário.

## 6. Passos de implementação
1. Montar o harness (host de teste, banco temporário, fonte falsa, extrator e transcritor falsos).
2. Um teste por critério 1 a 5, mais o de interrupção.
3. Rodar a suíte inteira e anexar a saída.

## 7. Critérios de aceite
- [ ] CA-1 a CA-5: um teste automatizado por critério "Pronta quando" 1 a 5 da E1, passando.
- [ ] CA-6: teste de interrupção entre a busca e a gravação, passando.

## 8. Testes

| Tipo | Obrigatório | O que provar |
|---|---|---|
| Unidade | N.A.: cobertos nas tarefas anteriores | |
| Integração (cenário) | Sim | CA-1 a CA-6 |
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
- "Pronta quando" 1 a 5 ← `01-escopo.md §6` (E1)

## 13. Comentários
- 2026-12-18: card criado na etapa 4 da E1.
