# Ata — E1 · Solução — controle-gastos

- Data: 2026-12-18 · Forma: painel `arquiteto-debatedor` (Pragmatista, Purista, Crítico) + facilitador. Porte médio.
- Decisões: relé Worker+D1 com pull (D1, ADR-002); serviço do Windows em conta restrita e banco em ProgramData por configuração (D2, ADR-003); `IMessageSource` mínimo sem ack (D3, ADR-004); busca a cada 10 s com timeout e backoff (D4, ADR-004). Convergência dos três papéis.
- Divergência única: o Crítico lembrou a peça JS fora do C# e a alternativa Azure (tudo C#); descartada por mais peças e preço não verificado.
- Riscos: áudio com PC desligado > 7 dias; Fast Startup; CPU do HMAC no plano gratuito; verificação de empresa na Meta.
- Premissa: PC raramente fica desligado mais de 7 dias.
- Lacunas para o Arquiteto: nenhuma.

## Ajuste após as respostas do Marcelo (2026-12-18)
- Relé aprovado; "poucos segundos" = 10 s; custo e envio à OpenAI aprovados; áudio vencido aceito (PC ligado todo dia ou dia sim, dia não).
- Marcelo quer tudo em Docker: ADR-003 reescrita (ainda proposta) para contêiner Linux com banco em volume; o relé segue na nuvem. Restrição nova: Docker Desktop só sobe após o login.
