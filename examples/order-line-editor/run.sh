#!/bin/sh
set -eu
demo=$(CDPATH='' cd -- "$(dirname -- "$0")" && pwd)
export TeaQLRuntimeSourceRoot=$(CDPATH='' cd -- "$demo/../.." && pwd)
exec dotnet run --project "$demo/OrderLineEditor.csproj" -- "$@"
