#!/bin/bash
set -euo pipefail

repo=https://github.com/MattTelles7/TELLESCM_HomeLab.git
checkout=/opt/home-lab-notes
fail() { echo "$*" >&2; exit 1; }

[[ $EUID == 0 ]] || fail "Run the README command from a root shell."
. /etc/os-release
[[ $ID == debian && $(dpkg --print-architecture) == amd64 ]] ||
    fail "This installer needs an amd64 Debian VM for the SQL Server container."
exec 9>/run/lock/home-lab-notes.lock
flock -n 9 || fail "Another Home Lab Notes install is running."

export DEBIAN_FRONTEND=noninteractive
if ! command -v git >/dev/null || ! command -v curl >/dev/null || ! command -v openssl >/dev/null; then
    apt-get update
    apt-get install -y ca-certificates curl git openssl
fi

if ! docker compose version >/dev/null 2>&1 || ! command -v dockerd >/dev/null; then
    apt-get update
    apt-get install -y ca-certificates curl
    install -m 0755 -d /etc/apt/keyrings
    curl -fsSL https://download.docker.com/linux/debian/gpg -o /etc/apt/keyrings/docker.asc
    chmod a+r /etc/apt/keyrings/docker.asc
    echo "deb [arch=amd64 signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/debian $VERSION_CODENAME stable" > /etc/apt/sources.list.d/home-lab-docker.list
    apt-get update
    apt-get install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
fi
systemctl enable --now docker

if [[ ! -d $checkout/.git ]]; then
    git clone --branch main --single-branch "$repo" "$checkout"
fi
cd "$checkout"
[[ $(git remote get-url origin) == "$repo" && $(git branch --show-current) == main ]] ||
    fail "Expected the Home Lab Notes main checkout at $checkout."
[[ -z $(git status --porcelain --untracked-files=no) ]] || fail "Save the local code changes before updating."
git fetch origin main
git merge --ff-only origin/main
[[ $(git rev-parse HEAD) == "$(git rev-parse origin/main)" ]] || fail "The local branch contains unpublished commits."

if [[ ! -f .env ]]; then
    if docker volume inspect homelab-notes_catalog-data >/dev/null 2>&1; then
        fail "Existing catalog volume found. Restore its original .env in $checkout before continuing."
    fi
    secrets=$(mktemp .env.XXXXXX)
    trap 'rm -f -- "$secrets"' EXIT
    {
        echo "DB_ADMIN_PASSWORD=Ha1_$(openssl rand -hex 24)"
        echo "DB_READER_PASSWORD=Hr2_$(openssl rand -hex 24)"
    } > "$secrets"
    mv "$secrets" .env
    trap - EXIT
fi

docker compose build website
docker compose up -d --wait db
docker compose run --rm --no-deps migrate
docker compose up -d --no-deps website

for attempt in {1..45}; do
    if curl -fsS --max-time 3 http://127.0.0.1/Catalog -o /dev/null 2>/dev/null; then
        read -r address _ < <(hostname -I)
        echo "Home Lab Notes $(git rev-parse --short HEAD) is ready at http://${address:-localhost}/"
        exit 0
    fi
    sleep 2
done
fail "The catalog did not respond. Check 'docker compose logs website db' in $checkout."
