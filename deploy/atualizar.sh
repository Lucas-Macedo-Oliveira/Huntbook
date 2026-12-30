#!/usr/bin/env bash
# Depois de enviar uma versão nova para /opt/huntbook (passo "Atualizar" do guia): sudo bash /opt/huntbook/deploy/atualizar.sh
set -euo pipefail
chmod +x /opt/huntbook/BountyTaskRubinot
chown -R huntbook:huntbook /opt/huntbook/data
systemctl restart huntbook
sleep 3; curl -fsS -o /dev/null http://127.0.0.1:5080/ && echo "OK: versão nova no ar" || { echo "o app não respondeu; veja: journalctl -u huntbook -n 50"; exit 1; }
