#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
protocol="$repo/src/TeaQL.Telemetry.OpenTelemetry/Protocol"
compiler="${TEAQL_PROTOC:-protoc}"
[[ "$($compiler --version)" == 'libprotoc 3.12.4' ]] || { echo 'Use pinned protoc 3.12.4' >&2; exit 1; }
definitions=(common/v1/common.proto resource/v1/resource.proto trace/v1/trace.proto logs/v1/logs.proto metrics/v1/metrics.proto collector/trace/v1/trace_service.proto collector/logs/v1/logs_service.proto collector/metrics/v1/metrics_service.proto)
inputs=()
for definition in "${definitions[@]}"; do inputs+=("opentelemetry/proto/$definition"); done
(cd "$protocol/Definitions" && "$compiler" --experimental_allow_proto3_optional -I . --csharp_out="$protocol/Generated" --csharp_opt=internal_access "${inputs[@]}")
# Older official protoc output predates nullable annotations. Apply this only
# to compiler output, never disable nullable checking in application code.
for binding in Common Resource Trace Logs Metrics TraceService LogsService MetricsService; do
  sed -i '1i#nullable disable\n#pragma warning disable CS8981 // Official protoc aliases' "$protocol/Generated/$binding.cs"
done
# Keep protoc's presence check and wire default intact. A set optional metric
# returns immediately, so the default needs no conditional branch.
metrics="$protocol/Generated/Metrics.cs"
sed -i -E 's/(get \{ if \(\(_hasBits0 \& [124]\) != 0\) \{ return (sum|min|max)_; \}) else \{ return 0D; \} \}/\1 return 0D; }/' "$metrics"
if [[ $(grep -Ec 'get .*return (sum|min|max)_; \} return 0D; \}' "$metrics") != 6 ]]; then
  echo "Unexpected optional metric accessors in pinned protoc output" >&2
  exit 1
fi
