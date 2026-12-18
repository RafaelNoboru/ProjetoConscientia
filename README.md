# Conscientia

**Conscientia** é um aplicativo de apoio à **Terapia Cognitivo-Comportamental (TCC)**, desenvolvido sob medida para o consultório de uma psicóloga e os pacientes dela.

O paciente registra no celular, no dia a dia, seus pensamentos e seus hábitos alimentares. A psicóloga acompanha esses registros entre as sessões e chega à consulta já sabendo o que aconteceu na semana e quais pontos o paciente quer discutir.

É um **PWA** (Progressive Web App): o paciente instala o Conscientia na tela inicial do celular e o usa como um aplicativo, sem passar por loja de apps.

---

## Para o paciente

### Registro de Pensamentos (RPD)

O Registro de Pensamentos Disfuncionais é uma das ferramentas centrais da TCC. No Conscientia, o paciente o preenche passo a passo, em cinco etapas:

1. **O que aconteceu**: a situação, onde estava e o que estava fazendo.
2. **Como se sentiu**: a emoção principal, escolhida entre 20 opções (ansiedade, tristeza, raiva, culpa, frustração, gratidão...), e a intensidade, de 0 a 100%.
3. **Pensamentos e reações**: o pensamento automático que surgiu e o que fez em seguida.
4. **Evidências**: o que apoia e o que contradiz esse pensamento.
5. **Reavaliação**: um pensamento alternativo, mais realista, e a nova intensidade da emoção depois de refletir.

O paciente pode marcar qualquer registro para **discutir na próxima consulta**. Ele também consulta todo o histórico, com busca por palavra, data e emoção, e pode revisar os registros antigos.

### Diário Alimentar

Um diário por dia, com uma linha para cada refeição, inspirado na folha de diário alimentar usada no acompanhamento:

- **horário** e **o que comeu**;
- **fome ao começar** e **saciedade ao terminar**, numa escala visual de 1 a 10 com cores (de "morto de fome" a "muito cheio, se sentindo mal");
- **como estava se sentindo** no momento da refeição, podendo marcar mais de uma emoção;
- **qual o tipo de fome**, podendo marcar mais de um entre 8 tipos (dos olhos, do olfato, do ouvido, da boca, da mente, do toque, do estômago e do coração), cada um explicado com um exemplo do cotidiano;
- **como se sentiu após a refeição**.

O app também traz uma legenda com toda a escala de fome e saciedade e a descrição de cada tipo de fome, para o paciente consultar enquanto preenche.

---

## Para a psicóloga

- **Painel de pacientes**, com acesso rápido aos registros de cada um.
- **RPDs do paciente** organizados do mais recente para o mais antigo, com destaque para os que ele pediu para **discutir em sessão**.
- **Diários alimentares do paciente** no mesmo formato visual que o paciente preenche, com filtros por alimento, data e tipo de fome.
- **Gestão de pacientes**: edição de dados e exclusão.

---

## Experiência no celular

O Conscientia foi desenhado primeiro para a tela do celular:

- instalável como aplicativo, ocupando a tela inteira e respeitando o notch e a barra de gestos;
- formulários com campos grandes e fáceis de tocar, sem o zoom automático do iPhone ao digitar;
- tabelas que viram cartões empilhados em telas pequenas;
- **atualização automática**: quando uma nova versão é publicada, o app avisa e atualiza com um toque.

---

## Segurança e privacidade

Os registros envolvem dados de saúde mental, que são **dados pessoais sensíveis** pela LGPD. Por isso:

- cada pessoa acessa o app com login próprio, e as permissões são separadas por perfil (paciente e psicóloga);
- cada paciente vê e edita **somente os próprios registros**;
- as senhas são armazenadas apenas de forma criptografada (hash BCrypt);
- quem esquece a senha recebe por e-mail um link de uso único, válido por 1 hora, para criar uma nova; o banco guarda só o hash desse link, e os pedidos têm limite de tentativas;
- nenhuma credencial ou dado real faz parte deste repositório.

---

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Aplicativo | Blazor WebAssembly (.NET 10) como PWA |
| API | ASP.NET Core Web API (.NET 10) |
| Banco de dados | SQL Server, com acesso via Dapper |
| Autenticação | JWT com autorização por perfil |
| Testes | NUnit e Moq |
| Hospedagem | MonsterASP.NET |

## Organização do código

```
ProjetoRPD.App/      Aplicativo (telas do paciente e da psicóloga)
ProjetoRPD.Api/      API REST: controllers, regras de negócio e repositórios
ProjetoRPD.Shared/   Modelos e enums compartilhados entre o app e a API
ProjetoRPD.Tests/    Testes das regras de negócio
BancoRpd/            Scripts do banco de dados
```
