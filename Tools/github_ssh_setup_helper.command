#!/bin/zsh
set -euo pipefail

PUB_KEY="$HOME/.ssh/id_ed25519.pub"

if [ ! -f "$PUB_KEY" ]; then
  echo "SSH public key not found at $PUB_KEY"
  exit 1
fi

pbcopy < "$PUB_KEY"
echo "Copied SSH public key to clipboard."
echo
echo "Paste it into GitHub > Settings > SSH and GPG keys > New SSH key."
echo
echo "Public key:"
cat "$PUB_KEY"
echo
open "https://github.com/settings/keys"
