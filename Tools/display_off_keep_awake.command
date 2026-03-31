#!/bin/zsh

set -euo pipefail

LOG_FILE="/tmp/rogueaction2d-display-keep-awake.log"
PID_FILE="/tmp/rogueaction2d-display-keep-awake.pid"

if [[ -f "$PID_FILE" ]]; then
  OLD_PID="$(cat "$PID_FILE" 2>/dev/null || true)"
  if [[ -n "${OLD_PID:-}" ]] && kill -0 "$OLD_PID" 2>/dev/null; then
    kill "$OLD_PID" 2>/dev/null || true
  fi
  rm -f "$PID_FILE"
fi

nohup caffeinate -is >"$LOG_FILE" 2>&1 &
NEW_PID=$!
echo "$NEW_PID" >"$PID_FILE"

pmset displaysleepnow

osascript <<APPLESCRIPT
display notification "디스플레이를 끄고 작업 유지 모드를 시작했습니다." with title "RogueAction2D"
APPLESCRIPT

echo "Started display-off keep-awake mode. PID: $NEW_PID"
