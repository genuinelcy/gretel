#!/bin/zsh

set -u

EDITOR_APP="$HOME/Unity/Hub/Editor/2023.2.20f1/Unity.app"
PROJECT_PATH="/Users/genuinelcy/projectAlpha/RogueAction2D"
LICENSE_FILE="$HOME/Library/Unity/licenses/UnityEntitlementLicense.xml"
LOG_FILE="/tmp/rogueaction2d-launch.log"

{
  echo "[$(/bin/date '+%Y-%m-%d %H:%M:%S')] RogueAction2D launcher invoked"

  if [[ ! -d "$EDITOR_APP" ]]; then
    echo "Unity editor not found at: $EDITOR_APP"
    exit 1
  fi

  if [[ ! -d "$PROJECT_PATH" ]]; then
    echo "Project not found at: $PROJECT_PATH"
    exit 1
  fi

  /usr/bin/open -a "Unity Hub" || true
  echo "Waiting for Unity Hub entitlement state"
  for _ in {1..8}; do
    if [[ -f "$LICENSE_FILE" ]]; then
      break
    fi
    /bin/sleep 1
  done

  if [[ -f "$LICENSE_FILE" ]]; then
    echo "License file present: $LICENSE_FILE"
  else
    echo "License file still missing after Hub wake-up: $LICENSE_FILE"
  fi

  echo "Opening editor: $EDITOR_APP"
  /usr/bin/open -a "$EDITOR_APP" --args -projectPath "$PROJECT_PATH"
} >> "$LOG_FILE" 2>&1
