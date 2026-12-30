# Login, público/particular e perfil — plano técnico e de segurança

Complementa a especificação de UX (login-02-ux.md). Nada aqui muda a interface.

## Banco: MySQL 8 no D:
- O MySQL do PC guarda os dados em `C:\ProgramData\MySQL\MySQL Server 8.0\Data` (SSD). Antes de tudo, o script `tools\mover-mysql-para-D.ps1` (rodado **como administrador** pelo usuário) faz:
  1. para o serviço `MySQL80`;
  2. copia `Data` para `D:\MySQL\Data` (com robocopy, mantendo permissões);
  3. troca `datadir=` no `my.ini` (com backup do `my.ini`);
  4. religa o serviço e confere que subiu; se não subir, devolve o `my.ini` antigo.
  A pasta antiga no C: só é apagada depois, pelo usuário, quando tudo estiver ok.
- O script `tools\criar-banco.ps1` cria o banco `bounty_task` e um usuário próprio do site (`btr_app`, só com permissão nesse banco). Ele pede a senha do root no terminal do usuário. Eu nunca vejo nem digito senha.
- A string de conexão fica na variável de ambiente `BTR_MYSQL` (nada de user-secrets, que ficariam em %APPDATA%, no SSD).
- Uma dependência nova só: **MySqlConnector** (driver ADO.NET). Sem Entity Framework.

## Tabelas (o JSON das hunts continua igual)
As hunts, personagens e presets são gravados como o mesmo JSON de hoje, numa coluna `data JSON`, com algumas colunas a mais para filtrar e ordenar. Assim o front e o `HuntParser` quase não mudam.
- `users`: id, handle (único, minúsculo), pass_hash, created_at. Sem código de recuperação na v1: senha esquecida é trocada pelo admin com `--reset-senha` no console.
- `characters`: id, owner_id, name, world, data.
- `hunts`: id, owner_id, character_id, is_public, saved_at, data.
- `presets`: owner_id, name, data.
- O mesmo nome de personagem em contas diferentes é permitido: a chave é (owner_id, name, world), não o nome.

## Login e sessão (tudo do próprio ASP.NET, sem pacote extra)
- Senha: PBKDF2-SHA256, 600.000 iterações, sal de 16 bytes (`Rfc2898DeriveBytes.Pbkdf2`), comparação em tempo constante. Mínimo de 10 caracteres (lista de senhas comuns fica para depois).
- Sessão: cookie de autenticação do ASP.NET, `HttpOnly`, `Secure`, `SameSite=Lax`, 30 dias com "manter conectado" (senão, até fechar o navegador).
- As chaves que assinam o cookie ficam em `D:\Bounty Task Rubinot\data\keys` (o padrão do .NET seria %LOCALAPPDATA%, no SSD).
- Cadastro com campo-isca (honeypot) e limite de contas por IP.
- Limite de tentativas (rate limiter do ASP.NET, por IP): login 10 por minuto, cadastro 5 por hora. Mensagem de erro genérica: não diz se o @handle existe.
- Proteção contra CSRF: todo POST/PUT/DELETE exige `Content-Type: application/json` e o cookie é `SameSite=Lax`.

## Quem vê o quê (regra única no servidor)
- Ler hunt: o dono vê tudo dele; os outros só veem `is_public = 1`. Hunt particular de outra pessoa responde **404**, igual a uma que não existe.
- Editar, excluir, mudar visibilidade: só o dono (senão 404).
- Personagens e presets: só o dono edita; o perfil público mostra os personagens que têm hunt pública (detalhe do inventário conforme a decisão do usuário).
- Visitante sem login: só leitura do que é público (conforme a spec de UX).
- Todo filtro é feito no SQL (`WHERE owner_id = @me OR is_public = 1`), nunca só escondendo no front.

## Migração dos dados atuais (3 hunts, Thesas)
1. Na primeira vez com MySQL, o servidor importa `hunts.json`, `characters.json` e `presets.json` com dono `local` e guarda cópias `*.antes-mysql.json`.
2. Registros `local` não aparecem para ninguém.
3. O console mostra um código de importação de uso único. O usuário cria a conta, digita o código, e os registros passam a ser dele (como particulares ou públicos, conforme a spec).
4. O selftest compara a contagem e o conteúdo das hunts antes e depois.

## Internet (hospedagem)
Fica para depois do v1, mas o código já sai pronto para isso: HTTPS fica num proxy (por exemplo Caddy ou o próprio painel da hospedagem), o app lê os cabeçalhos `X-Forwarded-*` e o cookie é `Secure`. Antes de abrir para a internet faltam: escolher onde hospedar, domínio, backup automático do banco e um texto curto de privacidade (LGPD: o site guarda só @handle e senha com hash).

## Testes
- Selftest em C#: hash e verificação de senha; regra de visibilidade (dono vê particular, outro recebe 404, visitante vê só público); migração preserva as 3 hunts.
- No navegador: cadastro, login, logout, erros, hunt pública e particular vistas por duas contas de teste, e mobile 375 px. Os dados reais são comparados antes e depois.
