#!/usr/bin/env bash
# Builds every file in broken/ in its own scratch project and shows the real compiler error,
# next to the error the file says to expect. Nothing in your repo gets modified.
# Usage: ./scripts/show-errors.sh
set -uo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
scratch="$(mktemp -d)"
trap 'rm -rf "$scratch"' EXIT

dotnet new console -o "$scratch/lab" --force >/dev/null 2>&1 || {
  echo "Couldn't create a scratch console project. Is the .NET SDK installed? (dotnet --version)"
  exit 1
}

pass=0
total=0
for file in "$repo_root"/broken/*.cs; do
  total=$((total + 1))
  name="$(basename "$file")"
  expected="$(grep -oE 'error CS[0-9]+' "$file" | head -n1)"
  cp "$file" "$scratch/lab/Program.cs"
  actual="$(dotnet build "$scratch/lab" -nologo 2>&1 | grep -oE 'error CS[0-9]+: [^[]+' | sort -u | head -n1 | sed 's/ *$//')"

  echo "== $name"
  echo "   expected: $expected"
  echo "   compiler: ${actual:-(no error, which is a surprise)}"
  if [[ -n "$actual" && "$actual" == "$expected"* ]]; then
    echo "   match ✅"
    pass=$((pass + 1))
  else
    echo "   no match ❌"
  fi
done

echo
echo "$pass of $total broken examples failed exactly the way they promised to."
[[ $pass -eq $total ]]
