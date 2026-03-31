#!/bin/zsh
set -euo pipefail

if [ "$#" -ne 1 ]; then
  echo "Usage: $0 <restore_point_id>"
  exit 1
fi

restore_id="$1"
project_root="/Users/genuinelcy/projectAlpha/RogueAction2D"
restore_root="$project_root/RestorePoints"
snapshot_dir="$restore_root/$restore_id"
snapshot_file="$snapshot_dir/RogueAction2D_snapshot.tar.gz"

if [ ! -f "$snapshot_file" ]; then
  echo "Restore point not found: $snapshot_file"
  exit 1
fi

backup_dir="$restore_root/pre_restore_backup_$(date +%Y%m%d_%H%M%S)"
mkdir -p "$backup_dir"

echo "Backing up current project state to: $backup_dir"
cp -R "$project_root/Assets" "$backup_dir/"
cp -R "$project_root/Packages" "$backup_dir/"
cp -R "$project_root/ProjectSettings" "$backup_dir/"

echo "Restoring from: $snapshot_file"
tar -xzf "$snapshot_file" -C "$project_root"

echo "Restore complete."
echo "Backup of previous state: $backup_dir"

