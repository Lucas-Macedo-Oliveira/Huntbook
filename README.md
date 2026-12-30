# Huntbook


O Huntbook é um site para a comunidade de jogadores de Tibia. É um serviço feito pela comunidade e para a comunidade: gratuito, e cada hunt registrada ajuda os outros jogadores a escolher onde caçar.

Hoje ele é voltado ao servidor **Rubinot** (mundo Dimensian, com hunts instanciadas). Você cola o **Hunt Analyzer** do client, e o site guarda a hunt, calcula XP/h e lucro e mostra quais hunts valem a pena para o seu personagem. As hunts que você deixa públicas entram no histórico geral, para todo mundo comparar.

🔗 **Acesse:** https://huntbook.tailed81a7.ts.net

> O site roda no PC do autor, publicado pelo Tailscale Funnel. Ele só fica no ar quando esse PC está ligado.

## O que dá para fazer

- **Nova hunt:** cole o Hunt Analyzer (Ctrl+V em qualquer lugar da página). O site lê XP, loot, supplies e criaturas, e você marca se foi com Bounty Task, solo ou em grupo, instância, bônus do dia, prey, charms, talismã, equipamento e RTC.
- **Histórico:** suas hunts e as hunts públicas de outros jogadores, com filtros.
- **Dashboard:** soma os seus dias e mostra as hunts que mais rendem XP e lucro.
- **Hunts (guia):** 137 hunts do Rubinot, cada uma com:
  - set de equipamento, roda (wheel of destiny), charms recomendados e rotação de magias (RTC);
  - vídeos de quem já caçou lá;
  - criaturas e lucro esperado;
  - como chegar.

  As recomendações levam em conta o que o seu personagem já tem.
- **Perfil:** seus personagens (vocação, level, skills, charms, inventário e aparência do boneco).
- **Ferramentas:**
  - **Calculadora:** a chance de cair a task que você quer.
  - **Tier list:** as tasks que mais rendem, por criatura.
  - **Loot Split:** divide o loot da party.

Os cálculos seguem as regras do **Rubinot**, que mudam várias coisas em relação ao Tibia oficial (loot e XP nas instâncias, por exemplo).

## Dados

O Huntbook se apoia numa base que fomos juntando aos poucos, a partir do que a comunidade compartilha:

- **137 hunts** do Rubinot mapeadas, com 349 criaturas
- **216 vídeos** de hunt assistidos e classificados
- **233 analyzers** com XP/h, loot e abates, somando **mais de 230 mil criaturas abatidas**
- **1.750 itens** e **742 criaturas** da Bounty Task
- **11 fontes diferentes**: TibiaWiki (BR e EN), instâncias do Rubinot, intibia.com, YouTube, Hunt Analyser, Tibia Watch, Canary (OpenTibiaBR), miguelnut.com.br, tibia.gg e a tier list da comunidade

Capturar, tratar e conferir esses dados levou muito tempo. Por isso, os arquivos de dados e os scripts de coleta e de julgamento não estão neste repositório. Se eles forem úteis para você ou para outro projeto da comunidade, entre em contato solicitando o mesmo e enviando o seu projeto atual :)

Obrigado a cada uma dessas fontes. Sem o trabalho delas, o Huntbook não existiria.

## Tecnologias

| Parte | O que usa |
|---|---|
| Servidor | **C# / ASP.NET Core minimal API** (.NET 10) |
| Banco de dados | **MySQL 8**, acessado com o [MySqlConnector](https://mysqlconnector.net/) |
| Login | Cookie do ASP.NET, senha com PBKDF2 (600 mil iterações), limite de tentativas e de contas novas por rede |
| Site | **HTML, CSS e JavaScript puros**, sem framework e sem etapa de build (`wwwroot/`) |
| Animações | Canvas e CSS, com sprites do client do Tibia |
| Dados das hunts | Arquivos JSON montados por scripts em **Python** que juntam e conferem dados da comunidade (veja [Dados](#dados)) |
| Publicação | **Tailscale Funnel** (HTTPS com endereço fixo), com scripts prontos também para Cloudflare Tunnel e para um servidor Linux (nginx + systemd + certbot) |

## Rodar no seu PC

Precisa de: [.NET 10 SDK](https://dotnet.microsoft.com/download) e [MySQL 8](https://dev.mysql.com/downloads/mysql/).

1. Crie o banco e o usuário do site. O script gera uma senha aleatória e grava a conexão em `data/mysql.conn`, que nunca vai para o Git:
   ```powershell
   .\tools\criar-banco.ps1
   ```
   Outra opção é passar a conexão pela variável de ambiente `BTR_MYSQL`.
2. Rode o site. As tabelas são criadas sozinhas na primeira vez:
   ```powershell
   dotnet run --no-launch-profile
   ```
3. Abra http://localhost:5080

Sem os arquivos de dados (veja [Dados](#dados)), o site abre e registra hunts, mas o guia, a tier list e as recomendações ficam vazios. Os dados podem ser pedidos pelo mesmo contato.

### Colocar na internet

- **Pelo seu PC (Tailscale Funnel):** `tools/tailscale.ps1`. Passo a passo em [docs/TUNEL.md](docs/TUNEL.md).
- **Num servidor Linux (VPS):** `deploy/publicar.ps1` gera a pasta, e `deploy/servidor-setup.sh` instala tudo. Veja [docs/HOSPEDAGEM.md](docs/HOSPEDAGEM.md).

## Testes de regressão

Rode depois de mexer no CSS ou nas classes do site:

```powershell
python -I tools\adblock-classes.py   # nenhuma classe/id com nome de anúncio (ad, ads, banner, sponsor, promo...)
python -I tools\css-colisao.py       # nenhuma classe nova usada ao mesmo tempo como regra solta e local
```

O primeiro existe porque bloqueadores de anúncio (o do Opera GX vem ligado) escondem elementos com esses nomes, e a animação do login aparecia cortada para quem usava um.

## Estrutura

```
Program.cs        rotas da API, login, limites e segurança
Db.cs             acesso ao MySQL e criação das tabelas
HuntParser.cs     leitura do texto do Hunt Analyzer
wwwroot/          o site (index.html, css/, js/ e imagens)
tools/            testes de regressão e scripts de banco e publicação
deploy/           arquivos para hospedar num servidor Linux
docs/             decisões de design, marca e guias
```

## Aviso

Projeto de fã, sem ligação com a CipSoft (dona do Tibia) nem com a equipe do Rubinot. Tibia e as imagens do jogo pertencem à CipSoft GmbH.
