#!/usr/bin/env bash
set -euo pipefail
example="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo="$(cd "$example/../.." && pwd)"
work="$(mktemp -d "${TMPDIR:-/tmp}/teaql-retail-dotnet.XXXXXXXX")"
trap 'result=$?; trap - EXIT; rm -rf -- "$work"; exit "$result"' EXIT
cd "$work"
node "$repo/scripts/verify-generated-fixtures.cjs"
dotnet build "$example/dotnet-app-console/RetailStatsFrom.csproj" \
  --artifacts-path "$work/artifacts" -p:TeaQLRuntimeSourceRoot="${TeaQLRuntimeSourceRoot:-$repo}" \
  -p:UseSharedCompilation=false -nodeReuse:false
dotnet "$work/artifacts/bin/RetailStatsFrom/debug/RetailStatsFrom.dll"
