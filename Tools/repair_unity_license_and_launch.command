#!/bin/zsh

set -euo pipefail

EDITOR_APP="$HOME/Unity/Hub/Editor/2023.2.20f1/Unity.app"
PROJECT_PATH="/Users/genuinelcy/projectAlpha/RogueAction2D"
LICENSE_DIR="$HOME/Library/Unity/licenses"
LICENSE_FILE="$LICENSE_DIR/UnityEntitlementLicense.xml"
LICENSING_CLIENT="$EDITOR_APP/Contents/Frameworks/UnityLicensingClient.app/Contents/MacOS/Unity.Licensing.Client"
LOG_FILE="/tmp/rogueaction2d-license-repair.log"

log() {
  echo "[$(/bin/date '+%Y-%m-%d %H:%M:%S')] $*" | tee -a "$LOG_FILE"
}

wait_for_license_file() {
  local attempts=0
  while [[ $attempts -lt 20 ]]; do
    if [[ -f "$LICENSE_FILE" ]]; then
      return 0
    fi
    /bin/sleep 1
    attempts=$((attempts + 1))
  done
  return 1
}

mkdir -p "$LICENSE_DIR"
: > "$LOG_FILE"

log "RogueAction2D license repair launcher started"

if [[ ! -d "$EDITOR_APP" ]]; then
  log "Unity editor not found at: $EDITOR_APP"
  exit 1
fi

if [[ ! -x "$LICENSING_CLIENT" ]]; then
  log "Unity licensing client not found at: $LICENSING_CLIENT"
  exit 1
fi

if [[ ! -d "$PROJECT_PATH" ]]; then
  log "Project not found at: $PROJECT_PATH"
  exit 1
fi

log "Stopping Unity Hub and editor processes"
/usr/bin/pkill -f "Unity Hub" || true
/usr/bin/pkill -f "$HOME/Unity/Hub/Editor/2023.2.20f1/Unity.app/Contents/MacOS/Unity|UnityPackageManager" || true
/bin/sleep 2

if [[ -f "$LICENSE_FILE" ]]; then
  backup_dir="$HOME/Library/Unity/licenses_backup_$(/bin/date +%Y%m%d_%H%M%S)"
  mkdir -p "$backup_dir"
  mv "$LICENSE_FILE" "$backup_dir/"
  log "Backed up old entitlement file to: $backup_dir"
else
  log "No existing entitlement file to back up"
fi

log "Opening Unity Hub"
/usr/bin/open -a "Unity Hub"
/bin/sleep 6

log "Reactivating Unity Personal entitlement"
"$LICENSING_CLIENT" --activate-all --include-personal >> "$LOG_FILE" 2>&1 || true

if wait_for_license_file; then
  log "License file present: $LICENSE_FILE"
else
  log "License file was not recreated in time, continuing to open editor for final entitlement check"
fi

log "Opening project in Unity 2023.2.20f1"
/usr/bin/open -a "$EDITOR_APP" --args -projectPath "$PROJECT_PATH"

log "Done"

