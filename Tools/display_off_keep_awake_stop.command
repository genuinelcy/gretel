#!/bin/zsh

set -euo pipefail

PID_FILE="/tmp/rogueaction2d-display-keep-awake.pid"

if [[ -f "$PID_FILE" ]]; then
  PID="$(cat "$PID_FILE" 2>/dev/null || true)"
  if [[ -n "${PID:-}" ]] && kill -0 "$PID" 2>/dev/null; then
    kill "$PID" 2>/dev/null || true
  fi
  rm -f "$PID_FILE"
fi

osascript <<APPLESCRIPT
display notification "디스플레이 작업 유지 모드를 종료했습니다." with title "RogueAction2D"
APPLESCRIPT

echo "Stopped display-off keep-awake mode."
