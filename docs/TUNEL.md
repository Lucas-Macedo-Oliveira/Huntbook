# Huntbook na internet pelo seu PC

## Opção 1 (recomendada): Tailscale Funnel

Endereço fixo com HTTPS (`https://<seu-pc>.<sua-rede>.ts.net`), grátis e sem tela de aviso para quem visita. O site só fica no ar com o PC ligado.

**Uma vez só (isso é com você):**
1. Baixe e instale o Tailscale para Windows pelo site oficial **tailscale.com/download**. Ele instala em `C:\Program Files`.
2. Abra o Tailscale (ícone perto do relógio) e entre com Google, GitHub ou Microsoft.

**Ligar:**

```powershell
& "D:\Bounty Task Rubinot\tools\tailscale.ps1"
```

**Na primeira vez**, o Tailscale mostra um **link para permitir o Funnel** na sua conta (e o HTTPS). Abra o link, aceite e rode o script de novo.

**Depois disso, o script:**
1. liga o site, se ele não estiver rodando;
2. liga o Funnel;
3. **testa** se o site abre pelo link e se o validador **não** abre (se abrir, ele desliga tudo na hora);
4. mostra o link em verde e copia para você colar.

O link é **sempre o mesmo**. O Funnel fica ligado mesmo com a janela fechada.

**Desligar** (tira o site da internet; no seu PC ele continua em `localhost:5080`):

```powershell
& "D:\Bounty Task Rubinot\tools\tailscale.ps1" -Desligar
```

**O que saber:**
- O nome do link vem do nome do PC e da sua rede no Tailscale. Dá para mudar o nome do PC no painel (login.tailscale.com/admin/machines).
- Se o Tailscale não informar o endereço real de quem visita, todos os visitantes dividem o mesmo limite de 5 contas novas por dia. Mesmo assim, o validador continua escondido, porque o site reconhece o endereço `.ts.net`.

## Opção 2: ngrok (bloqueado pelo antivírus)

Em 30/12/2026 o Windows Defender bloqueou o download oficial do ngrok como `Trojan:Win32/Kepavll!rfn`, com gravidade alta. Provavelmente é um falso positivo, mas liberar esse bloqueio libera essa família de trojan no PC inteiro, então não recomendo.

### Se um dia o ngrok for liberado

**Uma vez só: criar a conta (isso é com você):**
1. Crie uma conta grátis em **ngrok.com**.
2. No painel (dashboard.ngrok.com), vá em **Your Authtoken** e copie o token. Ele é uma senha: não mande para ninguém.
3. No painel, vá em **Domains** (ou "Universal Gateway › Domains") e crie o seu **domínio grátis**, algo como `nome-qualquer.ngrok-free.app`.

**Ligar (sempre que quiser o site no ar):**

```powershell
& "D:\Bounty Task Rubinot\tools\ngrok.ps1"
```

**Na primeira vez:**
- O script pergunta se pode baixar o ngrok oficial e confere a assinatura digital antes de usar.
- Depois pede o **Authtoken**, que fica escondido enquanto você cola.
- Por último pede o **endereço fixo**.

O token e o endereço ficam guardados em `tools\ngrok\`, no HD. Essa pasta não vai para o servidor no `publicar.ps1`.

**Nas outras vezes** o script só liga o túnel e mostra o link em verde, que é **sempre o mesmo**. Ctrl+C desliga.

**O que saber:**
- No plano grátis, quem abrir o link vê primeiro uma **tela de aviso do ngrok** e precisa clicar em "Visit Site". Depois disso o site abre normal.
- O plano grátis tem limite de tráfego por mês; para um grupo de amigos costuma sobrar. Os limites atuais estão no painel do ngrok.
- A proteção é a mesma do Cloudflare: quem chega pelo ngrok é visitante de fora, e o validador não existe para ele.

## Opção 3: Cloudflare Quick Tunnel (endereço muda a cada vez)

Em 30/12/2026 os links gerados não chegaram a funcionar (erro 530). Pode ter sido instabilidade do Cloudflare. Para tentar de novo:


É grátis e não precisa de servidor alugado nem de abrir portas no roteador. O site só fica no ar **enquanto o PC estiver ligado** com o túnel rodando.

## Ligar

No PowerShell:

```powershell
& "D:\Bounty Task Rubinot\tools\tunel.ps1"
```

**Na primeira vez**, o script pergunta se pode baixar o `cloudflared`, o programa oficial do Cloudflare (cerca de 60 MB).
- Ele vem de `github.com/cloudflare/cloudflared` e fica em `tools\cloudflared\`, no HD.
- O script confere a assinatura digital do Cloudflare antes de usar o arquivo. Se ela não bater, ele apaga o arquivo e não roda nada.

**Se o Huntbook não estiver rodando**, o script liga o site numa janela separada.

**O endereço:** procure na tela a linha `https://<palavras>.trycloudflare.com`. Esse é o endereço do site; mande para quem quiser.

**Para desligar**, aperte Ctrl+C na janela do túnel e feche a janela do site.

## O que saber

- **O endereço muda toda vez que você liga.** Esse é o "Quick Tunnel", que não pede conta nem domínio. O Cloudflare o oferece para testes, sem garantia de que fique no ar.
- **Endereço fixo:**
  - Precisa de um **domínio próprio** (por exemplo `huntbook.com.br`, por volta de R$ 40 por ano) colocado no Cloudflare, com conta grátis.
  - Depois disso é um "túnel nomeado". Me avise quando tiver o domínio, que eu preparo.
  - Subdomínios grátis como o DuckDNS **não** servem para isso.
- **Quem entra pelo túnel é tratado como visitante de fora:**
  - vale o limite de 5 contas por dia por rede;
  - o cookie de login é seguro (HTTPS);
  - as páginas do validador não existem (dão 404);
  - você, pelo `localhost:5080`, continua com tudo.
- **O seu PC vira o servidor.** As contas, hunts e personagens de quem usar o site ficam no MySQL do seu PC. Se o PC desligar ou a internet cair, o site sai do ar.
