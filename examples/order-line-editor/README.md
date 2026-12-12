# Edit an order line

This console app loads a generated `OrderItem` with a quantity of two. The client edits its quantity and returns the same `_secureDocRef`. The application checks the restored identity and current version, updates its in-memory row and returns a reference for version four.

With the .NET 8 SDK installed, start the app from this repository.

```sh
./examples/order-line-editor/run.sh
./examples/order-line-editor/run.sh 9
```

The default quantity is five. A single argument selects a quantity between 1 and 2147483647. The three JSON lines show what the client receives, submits and gets back after saving. Each launch seeds a fresh order line and creates a process-local key unless `TEAQL_SECURE_DOC_REF_KEY` is set.

For PowerShell, point the generated standard-order library at this checkout and run the project directly.

```powershell
$env:TeaQLRuntimeSourceRoot = (Get-Location).Path
dotnet run --project examples/order-line-editor/OrderLineEditor.csproj -- 9
```
