# Rollback Points

This folder stores manual restore points for the `RogueAction2D` project.

## Available restore points

### `20260401_012929_safe_mode_fixed`
- Created: `2026-04-01 01:29:29` KST
- Snapshot file:
  - `RestorePoints/20260401_012929_safe_mode_fixed/RogueAction2D_snapshot.tar.gz`
- Summary:
  - Safe Mode compile issue in `PrototypeSceneRuntime.cs` fixed
  - Current project state preserved as a rollback baseline
- Restore script:
  - `RestorePoints/restore_restore_point.sh`

## How to restore

Run:

```bash
/Users/genuinelcy/projectAlpha/RogueAction2D/RestorePoints/restore_restore_point.sh 20260401_012929_safe_mode_fixed
```

The restore script will:

1. Back up the current `Assets`, `Packages`, and `ProjectSettings`
2. Extract the chosen snapshot into the project
3. Print the backup folder path so you can undo the restore if needed

