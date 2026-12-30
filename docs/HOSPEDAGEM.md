# Colocar o Huntbook na internet

Os passos 1 e 2 são seus: contas, pagamento e senhas. Os demais são comandos prontos; copie e cole.
Tudo que o servidor precisa já está na pasta `deploy\`.

## 1. Alugar um servidor (VPS)

- **Sistema:** Ubuntu 24.04, processador **x64** (Intel ou AMD). Um ARM também roda, mas o `publicar.ps1` precisaria de `-r linux-arm64`.
- **Tamanho:** 2 GB de RAM, 1–2 vCPU e 25 GB de disco bastam (o site e o MySQL usam pouco).
- **Região:** **São Paulo**, se houver, para dar menos lag aos jogadores do Brasil.
- **Empresas:** Vultr, Hostinger VPS, DigitalOcean, Hetzner e Oracle Cloud são as conhecidas.
  - Confira no site de cada uma se há região no Brasil e quanto custa hoje; o preço muda.
- **Ao criar o servidor:** escolha entrar por **chave SSH**, se o painel oferecer, ou anote a senha de root que ele mostrar. Anote o **IP** do servidor.

## 2. Registrar o domínio

- `.com.br`: registro.br (precisa de CPF). `.com`: qualquer registrador (Cloudflare, Namecheap, GoDaddy…).
- Procure primeiro `huntbook.com.br` e `huntbook.com`. Se estiverem ocupados, tente `huntbook.gg`, `huntbook.app` ou `huntbookrubinot.com.br`.

## 3. Apontar o domínio para o servidor

No painel de DNS do domínio, crie 2 registros do tipo **A**:

| Nome | Tipo | Valor |
|---|---|---|
| `@` (o domínio puro) | A | IP do servidor |
| `www` | A | IP do servidor |

Pode levar de minutos a algumas horas para valer. Para testar: `ping seudominio.com.br` precisa responder com o IP do servidor.

## 4. Gerar e enviar o site (no seu PC, PowerShell)

```powershell
& "D:\Bounty Task Rubinot\deploy\publicar.ps1"
```

```powershell
ssh root@IP_DO_SERVIDOR "mkdir -p /opt/huntbook"
```

```powershell
scp -r "D:\Bounty Task Rubinot\publish\*" root@IP_DO_SERVIDOR:/opt/huntbook/
```

O `publicar.ps1` cria a pasta `publish\` (cerca de 136 MB, com o .NET já incluído) e a confere:
- não vão a senha do banco (`data\`), as versões antigas, nem as páginas do validador;
- o validador continua só no seu PC.

## 5. Ligar o site (no servidor)

```powershell
ssh root@IP_DO_SERVIDOR "bash /opt/huntbook/deploy/servidor-setup.sh seudominio.com.br"
```

O script faz tudo de uma vez:
1. instala o MySQL, o nginx e o certbot;
2. cria o banco com uma senha aleatória, que fica só em `/etc/huntbook.env`, legível só pelo root;
3. deixa o site rodando sozinho: ele volta se cair ou se o servidor reiniciar;
4. liga o HTTPS grátis (Let's Encrypt) e o firewall;
5. agenda um backup diário do banco, guardando 14 dias em `/var/backups/huntbook`.

No fim ele mostra `OK: Huntbook no ar em https://…`.

## 6. Levar suas contas e hunts (opcional)

O site começa vazio no servidor. Para levar o que está no seu PC:

```powershell
& "D:\Bounty Task Rubinot\deploy\exportar-banco.ps1"
```

```powershell
scp "D:\Bounty Task Rubinot\deploy\backup-AAAA-MM-DD.sql" root@IP_DO_SERVIDOR:/root/
```

```powershell
ssh root@IP_DO_SERVIDOR "mysql huntbook < /root/backup-AAAA-MM-DD.sql && systemctl restart huntbook && rm /root/backup-AAAA-MM-DD.sql"
```

Troque `AAAA-MM-DD` pela data do arquivo gerado. Depois apague o `.sql` do seu PC também, porque ele tem os dados das contas. Todo mundo vai precisar entrar de novo.

## Opção grátis: Oracle Cloud "Always Free" + subdomínio DuckDNS

É a opção grátis que roda o Huntbook do jeito que ele foi preparado: Linux, MySQL, HTTPS e o site ligado o tempo todo.

**Oracle Cloud Always Free**
- **Cadastro:** exige cartão de crédito para verificar a identidade, mas os recursos "Always Free" não são cobrados.
  - Ao criar a conta, escolha a região **Brazil East (São Paulo)**. A região inicial não pode ser trocada depois. Confira na tela se ela aparece para contas grátis.
  - Mantenha a conta no modo grátis. Se você fizer o "upgrade" para pago, o que passar do limite grátis será cobrado.
- **Servidor (Ampere A1, ARM):**
  - Desde junho de 2026, o limite reportado é de **2 OCPU e 12 GB de RAM** no total, o que sobra para o Huntbook.
  - Imagem **Ubuntu 24.04**. Baixe a chave SSH que a Oracle oferece e guarde-a.
- **Portas:** em *Networking › Virtual Cloud Network › Security List*, adicione regras de entrada (*Ingress*) para as portas **80** e **443**, origem `0.0.0.0/0`. Sem isso, o site não abre de fora.
- **Atenção:** a Oracle pode recuperar servidores grátis que ficam muito tempo quase parados. Um site com visitas não costuma ser afetado. Verifique a regra atual no site da Oracle.

**Domínio grátis: DuckDNS**
- Entre em duckdns.org com uma conta Google ou GitHub e crie um subdomínio, por exemplo `huntbook.duckdns.org`. Ponha nele o IP do servidor.
- Com isso, o passo 2 e o passo 3 acima não são necessários.
- Se quiser um domínio próprio depois, registre e rode o `servidor-setup.sh` de novo com o novo nome.

**O que muda nos comandos**

Na Oracle o usuário é `ubuntu`, e não `root`. O servidor é ARM.

```powershell
& "D:\Bounty Task Rubinot\deploy\publicar.ps1" -Rid linux-arm64
```

```powershell
ssh -i CAMINHO\DA\CHAVE.key ubuntu@IP_DO_SERVIDOR "sudo mkdir -p /opt/huntbook && sudo chown ubuntu /opt/huntbook"
```

```powershell
scp -i CAMINHO\DA\CHAVE.key -r "D:\Bounty Task Rubinot\publish\*" ubuntu@IP_DO_SERVIDOR:/opt/huntbook/
```

A imagem Ubuntu da Oracle já vem com regras de firewall que bloqueiam as portas 80 e 443. Este comando libera as duas antes do setup:

```powershell
ssh -i CAMINHO\DA\CHAVE.key ubuntu@IP_DO_SERVIDOR "sudo iptables -I INPUT 6 -p tcp --dport 80 -j ACCEPT && sudo iptables -I INPUT 6 -p tcp --dport 443 -j ACCEPT && sudo netfilter-persistent save"
```

```powershell
ssh -i CAMINHO\DA\CHAVE.key ubuntu@IP_DO_SERVIDOR "sudo bash /opt/huntbook/deploy/servidor-setup.sh huntbook.duckdns.org"
```

O DuckDNS não tem `www`. Se o HTTPS falhar por causa do `www`, rode:

```powershell
ssh -i CAMINHO\DA\CHAVE.key ubuntu@IP_DO_SERVIDOR "sudo certbot --nginx -d huntbook.duckdns.org --redirect --agree-tos --register-unsafely-without-email -n"
```

Para atualizar, troque `root@` por `-i CAMINHO\DA\CHAVE.key ubuntu@` e use `sudo bash` no `atualizar.sh`. Gere sempre a pasta com `-Rid linux-arm64`.

**Outras opções grátis (piores para este site)**
- **MonsterASP.NET (plano free):** roda .NET 10 com MySQL e não pede cartão, mas é Windows/IIS, tem limites que eu não confirmei e não usa estes scripts.
- **Google Cloud e2-micro:** só nos EUA, com 1 GB de RAM; fica apertado para o MySQL e tem mais lag para o Brasil.

## Atualizar depois de uma mudança

```powershell
& "D:\Bounty Task Rubinot\deploy\publicar.ps1"
```

```powershell
scp -r "D:\Bounty Task Rubinot\publish\*" root@IP_DO_SERVIDOR:/opt/huntbook/
```

```powershell
ssh root@IP_DO_SERVIDOR "bash /opt/huntbook/deploy/atualizar.sh"
```

## Comandos úteis (no servidor)

| Para | Comando |
|---|---|
| ver se está no ar | `systemctl status huntbook` |
| ver erros | `journalctl -u huntbook -n 50` |
| resetar a senha de alguém | `sudo bash -c 'set -a; . /etc/huntbook.env; cd /opt/huntbook && ./BountyTaskRubinot --reset-senha HANDLE'` |
| ocultar uma hunt do Geral | o mesmo, com `--ocultar-hunt ID` |

## Segurança: o que já está garantido

- **Proxy:** o app só escuta em `localhost:5080`, e só o nginx fala com a internet.
  - O nginx repassa o IP real do jogador, e o limite de 5 contas por dia e por rede volta a valer.
  - A liberação "esta máquina" (`Casa()` no Program.cs) não vale para quem entra pela internet.
- **Cookie de login:** vira `Secure` sozinho no HTTPS.
- **Validador:** o envio para `/api/validar` só aceita pedidos do próprio servidor, e as páginas do validador nem são enviadas.
