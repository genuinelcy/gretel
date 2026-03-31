# Git Setup And Workflow

## Repository

- GitHub repo: `https://github.com/genuinelcy/gretel`
- Local project root:
  - `/Users/genuinelcy/projectAlpha/RogueAction2D`

## Current status

- Local git repository initialized
- Unity-safe `.gitignore` added
- Unity YAML-friendly `.gitattributes` added
- First local commit created

## Important note about push/auth

This Mac currently has a global git rewrite:

- `https://github.com/...` -> `git@github.com:...`

That means pushes will try to use SSH.

Current SSH state:

- local SSH key exists
- GitHub currently does **not** accept that key

## Two valid ways to finish GitHub push

### Option A: Keep SSH

1. Add the public key from `~/.ssh/id_ed25519.pub` to GitHub
2. Push normally

### Option B: Use HTTPS instead

1. Remove the global rewrite
2. Authenticate with GitHub CLI or a PAT
3. Push normally

## Recommended collaboration flow

### Scene work

- Keep base scenes untouched when possible
- Duplicate working scenes into `Assets/Scenes/Custom/`
- Edit custom scenes only

### Code work

- Commit in small chunks
- Make a restore point before risky scene/runtime changes

### Do not do this

- Do not regenerate scenes with `Create ... Scene` after manual scene editing unless you intend to overwrite them
- Do not edit scenes while in Play mode and expect those edits to persist

## Useful local commands

```bash
cd /Users/genuinelcy/projectAlpha/RogueAction2D
git status
git add .
git commit -m "Describe the change"
git push -u origin main
```

