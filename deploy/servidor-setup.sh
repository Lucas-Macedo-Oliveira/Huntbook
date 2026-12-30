#!/usr/bin/env bash
# Prepara um servidor Ubuntu 24.04 novo para o Huntbook. Rode UMA vez, como root:
#   sudo bash servidor-setup.sh seudominio.com.br
# Instala MySQL, nginx e certbot; cria o banco com senha aleatória; liga o site com HTTPS.
set -euo pipefail
DOM="${1:?uso: sudo bash servidor-setup.sh seudominio.com.br}"
[ "$(id -u)" = 0 ] || { echo "rode com sudo"; exit 1; }
[ -x /opt/huntbook/BountyTaskRubinot ] || { echo "falta enviar o site para /opt/huntbook (passo 4 do guia)"; exit 1; }

apt-get update
apt-get install -y mysql-server nginx certbot python3-certbot-nginx ufw

# banco + usuário só do app, com senha aleatória que só fica em /etc/huntbook.env (legível só pelo root)
if [ ! -f /etc/huntbook.env ]; then
  PW="$(openssl rand -base64 30 | tr -dc 'A-Za-z0-9' | head -c 32)"
  mysql -e "CREATE DATABASE IF NOT EXISTS huntbook CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
            CREATE USER IF NOT EXISTS 'huntbook'@'localhost' IDENTIFIED BY '${PW}';
            GRANT ALL PRIVILEGES ON huntbook.* TO 'huntbook'@'localhost'; FLUSH PRIVILEGES;"
  printf 'BTR_MYSQL="server=localhost;user id=huntbook;password=%s;database=huntbook"\n' "$PW" > /etc/huntbook.env  # aspas: o valor tem ';'
  chmod 600 /etc/huntbook.env
fi

id huntbook >/dev/null 2>&1 || useradd --system --no-create-home --shell /usr/sbin/nologin huntbook
mkdir -p /opt/huntbook/data
chmod +x /opt/huntbook/BountyTaskRubinot
chown -R huntbook:huntbook /opt/huntbook/data

cp /opt/huntbook/deploy/huntbook.service /etc/systemd/system/huntbook.service
systemctl daemon-reload
systemctl enable --now huntbook

sed "s/DOMINIO/${DOM}/g" /opt/huntbook/deploy/nginx-huntbook.conf > /etc/nginx/sites-available/huntbook
ln -sf /etc/nginx/sites-available/huntbook /etc/nginx/sites-enabled/huntbook
rm -f /etc/nginx/sites-enabled/default
nginx -t && systemctl reload nginx

# backup diário do banco, guarda 14 dias em /var/backups/huntbook
mkdir -p /var/backups/huntbook && chmod 700 /var/backups/huntbook
cat > /etc/cron.daily/huntbook-backup <<'CRON'
#!/bin/sh
mysqldump --single-transaction huntbook | gzip > /var/backups/huntbook/huntbook-$(date +%F).sql.gz
find /var/backups/huntbook -name '*.sql.gz' -mtime +14 -delete
CRON
chmod +x /etc/cron.daily/huntbook-backup

ufw allow OpenSSH && ufw allow 'Nginx Full' && ufw --force enable

# HTTPS grátis (Let's Encrypt). Precisa do domínio já apontando para este servidor (passo 3 do guia).
WWW=(-d "www.$DOM"); case "$DOM" in *.duckdns.org) WWW=();; esac  # subdomínio grátis não tem www
certbot --nginx -d "$DOM" "${WWW[@]}" --redirect --agree-tos --register-unsafely-without-email -n || \
  echo "AVISO: o HTTPS falhou. Confira se o domínio já aponta para este IP e rode: certbot --nginx -d $DOM -d www.$DOM --redirect"

sleep 3; curl -fsS -o /dev/null http://127.0.0.1:5080/ && echo "OK: Huntbook no ar em https://$DOM" || { echo "o app não respondeu; veja: journalctl -u huntbook -n 50"; exit 1; }
