#!/usr/bin/env bash
# Run Pickles from anywhere in the repo.
# Usage: ./scripts/run.sh [command] [args]
#   ./scripts/run.sh tour
#   ./scripts/run.sh say "hello from bash"
#   ./scripts/run.sh --name Waffles --age 5 bark
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
dotnet run --project "$repo_root/src/PicklesLab" -- "$@"
