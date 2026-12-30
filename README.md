# TeaQL .NET

An AI-native library and runtime for building reviewable business applications in .NET.

TeaQL gives coding agents business-shaped APIs, model-aware guidance and
software checks. People review the business operation instead of reconstructing
pages of query-building, relationship-loading and persistence code.

Automatic execution logs make those operations easier to debug and operate,
without adding logging statements to every business method.

[Try with your coding agent](#try-it-with-your-coding-agent) ·
[Run the local example](#run-the-local-example) ·
[See automatic logs](#automatic-logs-without-handwritten-logging-code)

## Why this is an AI native library

AI-native does not mean the library was written by AI, or that every query
calls an LLM. It means the APIs, knowledge delivery and verification workflow
are designed for how coding agents work: limited context, incomplete knowledge
of a project and a tendency to guess unfamiliar operations.

The semantic model describes your business objects, fields, relationships and
states. A generated domain library turns those words into language-native
**Q** queries, **E** expressions and mutation methods. This repository provides
the reusable, domain-independent **runtime** that executes them through
metadata, Context, Checker, Policy and database providers.

The application workspace keeps business code and concise project guidance
together. Progressive **Assist** supplies the exact API guidance needed for
the next operation, instead of asking the agent to explore the entire generated
library. Compilation, runtime checks and tests provide feedback beyond a prompt.

## Less code for a reviewer to reconstruct

The benefit is visible in the application code: the query, data access path
and audited change stay together, while shared mechanics live in the library
and runtime.

| Application code to review | Shared work handled by TeaQL |
| --- | --- |
| A composed Q request | SQL construction and selected relation loading |
| An E access path | Loaded-field checks and explicit NULL handling |
| A mutation with an audit reason | Change tracking, Checker and configured Policy execution |
| Business intent and audit reason | Automatic execution logs and trace context without per-operation logging code |

Reviewers still decide whether the requested data, business rules and
authorization policy are correct. They have less application plumbing to
trace before making that decision; reuse does not make business logic correct
automatically.

**Token savings have not yet been measured in a controlled comparison.**
We make no numerical token-saving claim. Loading guidance only when needed
is a context-management strategy; the smaller application review surface is
visible in the examples, not a measured percentage reduction in review time.

## See a business operation execute

The [Robot Task Board showcase](https://teaql.io/blog/robot-task-board-showcase/)
makes the idea concrete: move a task and follow the state change, generated
SQL, field-level audit and refreshed board.

![TeaQL Robot Task Board](https://teaql.io/img/003-task-board.png)

Explore the [open-source demo](https://github.com/teaql/robot-task-board).
The showcase is a Rust application; the examples below use this repository's
own .NET APIs.

## Q API composes business queries

These application-code excerpts assume the example's generated imports, trusted
Context and an existing object identity. `Q` and `E` belong to the generated
domain library, not a generic runtime object with arbitrary field strings.
See the [application source](examples/conformance/Program.cs) for complete setup.

```csharp
var platformDetails = Q.PlatformsWithMinimalFields().SelectName();

var item = await Q.WorkItems()
    .WithIdIs(itemId)
    .SelectPlatformWith(platformDetails)
    .Comment("what: load the work item and its platform")
    .Purpose("why: review a work item before editing")
    .ExecuteForOneAsync(context)
    ?? throw new InvalidOperationException("WorkItem not found");
```

The child request is a query in its own right. Give it a business name,
extract it into a helper and compose it into other requests like a Lego brick.
The reviewer can see which relationships are loaded without following a
separate set of SQL loops. `comment` describes **what**; `purpose` describes
**why**. Both must be non-empty, even when logging is disabled.

## E API protects business reads

```csharp
var title = E.WorkItem(item).Title().Eval();
var description = E.WorkItem(item).Description().OrIfNull("N/A");
```

E reads the loaded graph without implicitly querying the database. A loaded
NULL and a field that was **NotLoaded** are different facts. A business rule
must not conclude that a value is absent merely because the query never
requested it.

The access path is explicit, so the reviewer checks whether Q loaded the
required data and whether the code handles a real NULL appropriately.
Unloaded access produces the language-specific diagnostic; a NULL fallback
is not permission to ignore an unloaded property.

## Mutation API keeps changes behind one Save boundary

The application declares the change and its reason instead of writing its own
persistence loop. A graph can stage additions, updates and deletions before Save.

Load the complete scalar fields of every persisted object you actually modify.
A display-only partial projection is not a complete mutation input. Unmodified
reference objects do not have to become fully loaded just to save their parent.

```csharp
var saved = await item.UpdateTitle("Reviewed work item")
    .AuditAs("Rename the reviewed work item").SaveAsync(context);

// Deletion is staged, then saved through the same governed boundary.
await saved.MarkForDeletion().AuditAs("Remove the reviewed work item").SaveAsync(context);
```

Save traverses the reached mutation graph, runs Checker/Fix and the configured
customer Mutation Policy, then uses the provider transaction boundary.
An explicit policy denial blocks persistence. Missing customer policy or exact
approval emits a warning; it is not automatic rejection. Marking for deletion
stages a change—the audited Save performs it. Atomicity is provider/route scoped,
not a distributed transaction across unrelated databases.

Context-derived defaults supplement real business mutations: a changed clock,
client IP or actor alone must not cause an update. Create uses its own defaults;
updates preserve create-only fields. Failed validation discards automatic values
without discarding caller intent. See the runnable [Context Fix example](examples/context-derived)
for typed Q/E, per-entity graph rollback and precise error locations.

Signed optimistic versions use checked transitions shared by Core, Runtime and
SQL: update requires `1 <= v < long.MaxValue`; soft delete accepts every positive
version and computes `-v-1`; recovery requires a negative version with a
representable `-v+1`. Exhaustion rejects without wrapping or resetting a version.
`long.MinValue` and `long.MinValue+1` tombstones cannot be recovered. Hard deletion
is a separate operation. Admission runs before customer callbacks and again
before provider execution, including complete nested mutation batches.
The application-owned [version probe](examples/fix-e-alignment/VersionProbe.cs)
uses generated Q/E/audited Save on SQLite, with calibrated SQL, transaction,
policy and audit counters. Run it twice without resetting the database via
`node examples/fix-e-alignment/verify-local.cjs`; generated fixtures stay unchanged.

## Automatic logs without handwritten logging code

**Debuggability and operability are core design goals.** The Q and Save
examples above contain no logging calls: you declare the business intent,
and the runtime produces the execution diagnostics and trace context.
Configured audit sinks receive change events without each application
method having to construct its own field-level diff.

The intent declarations already belong to the business operation:

- `Comment` describes what the query does.
- `Purpose` explains why it runs.
- `AuditAs` gives the reason for a saved change.

No-code logging means no handwritten logger calls in each business method,
not an application without code or intent declarations. Runtime startup
still configures any required sink; custom formats and destinations use the
logging extension points rather than edits to every business operation.

- **Debugging:** connect a query's intent to generated SQL, execution outcome
  and the trace path when a screen or business operation behaves unexpectedly.
- **Operations:** follow query and mutation activity and use audit reasons
  and safely exposed changes to investigate incidents.
- **Review:** inspect the business operation without separately checking
  that every TeaQL execution path has a matching application logging statement.

Query and Mutation diagnostic logs are enabled by default and can be switched
off independently. Logging off does not disable intent validation or Policy.

Illustrative, shortened view of the rename operation, not a literal logger
format or a captured test result; the SQL excerpt omits additional selected fields:

```text
query entity=WorkItem comment="load the reviewed object" purpose="edit form" outcome=success
SQL: SELECT id, version, title FROM work_item_data WHERE id = 42;
trace: WorkItem -> request -> sqlite -> select
mutation entity=WorkItem auditReason="Rename the reviewed work item" outcome=committed
change: title "Original work item" -> "Reviewed work item"
lineage: WorkItem#42("Rename the reviewed work item")
```

The declarations explain **why**; SQL and audit evidence show **what happened**.
Together they help locate the relevant operation without reconstructing the
entire call path from scattered application code.

SQL execution stays parameterized. Diagnostic SQL has parameters substituted
after field-aware masking; it is not a question-mark template you must manually
reconstruct. Ordinary bindings stay visible, sensitive bindings use the shared
mask algorithm, and credentials/unknown bindings stay hidden. A masked statement
is labeled `MASKED; NOT REPLAYABLE`; SQL that cannot be safely rendered is omitted.
Application mutation audits are delivered after commit and discarded on rollback.
This is not a durable audit outbox. Do not put secrets in comment or purpose.

## Environment variables

### Runtime logging

| Environment variable | Default | Values and behavior |
| --- | --- | --- |
| `TEAQL_DOMAIN` | The single configured model name, or `teaql` | Runtime log name and default filename stem. An explicit log name in startup options takes precedence. |
| `TEAQL_LOG_ENDPOINT` | `./logs/<log-name>.log` | Local path, local `file:` URL, `stdout`, `stderr`, or `-` for stdout. Relative paths resolve from the working directory. Rotation applies to files. |
| `TEAQL_LOG_FORMAT` | `json` | `json` writes one structured record per line. `human` renders readable text. An explicit startup format takes precedence. |
| `TEAQL_LOG_MAX_SIZE` | `50M` | File rotation threshold. Use positive bytes or a binary suffix `K`, `KB`, `M`, `MB`, `G`, or `GB`. |
| `TEAQL_LOG_MAX_FILES` | `7` | Maximum number of rotated files. Use a nonnegative integer. `0` keeps only the active file. |
| `TEAQL_ALLOW_SENSITIVE_PLAINTEXT_LOGS` | Unset | The exact value `I_UNDERSTAND_SENSITIVE_DATA_MAY_BE_WRITTEN_TO_DISK` allows eligible application values in explicitly configured diagnostic output. Credential fields stay redacted. |

### OpenTelemetry

Reference the optional `TeaQL.Telemetry.OpenTelemetry` module. See [standard telemetry setup](#optional-standard-telemetry).

| Environment variable | Default | Values and behavior |
| --- | --- | --- |
| `TEAQL_TELEMETRY_ENABLED` | `false` | `true` enables the standard module. Set the service name and Collector endpoint as well. `false` disables export. |
| `TEAQL_TELEMETRY_SERVICE_NAME` | Unset | Required when enabled. Use 1–120 ASCII letters, digits, underscores, periods, or hyphens. |
| `TEAQL_TELEMETRY_OTLP_ENDPOINT` | Unset | Required when enabled. OTLP/HTTP Collector base URL, for example `http://localhost:4318`. Use an absolute HTTP(S) URL without user information, a query, or a fragment. |

### Entity references

| Environment variable | Default | Values and behavior |
| --- | --- | --- |
| `TEAQL_UNSAFE_RAW_ENTITY_REFERENCES` | Unset | In local development, `I_UNDERSTAND_RAW_ENTITY_IDS_ARE_VISIBLE_FOR_LOCAL_DEVELOPMENT_ONLY` permits unencrypted entity references when the context has no configured codec. |

## Discover only the API needed next

A coding agent does not need every generated method in its context. Start with
the generated application's `AGENTS.md` and workspace guidance, request an
entity/action Assist, then ask for field-specific help only for the field
being used.

For a model in `models/`, the .NET query path is:

```bash
cargo teaql dotnet-assist-query/work_item --input models/
cargo teaql dotnet-assist-query/work_item.title --input models/
```

These commands call the model-aware service; the model must match the generated
library. Assist uses canonical KSML entity and field names, even when the
language-native API uses a different naming style. Cargo TeaQL is a service
client for multiple languages, not just Rust.

Use Assist to discover operations instead of reading generated library source
or guessing names. If the required operation is missing, report
`MISSING_ASSIST` rather than inventing an API. The
[Agent Kit](https://github.com/teaql/teaql-agent-kit) defines this progressive
workflow. Library and runtime maintenance are separate from application coding.

## Software checks complement agent instructions

AI proposes the model and application logic; software checks the parts that
can be verified mechanically. The library is one part of the TeaQL harness,
not a replacement for business review.

| Stage | TeaQL support | Feedback to inspect |
| --- | --- | --- |
| Model and repair | Semantic model evaluation | Errors, warnings and repair guidance |
| Generate | Domain library combined with this runtime | Language tooling checks the generated API contract |
| Customize the workspace | Progressive Assist, Q, E and mutation APIs | Build diagnostics, Checker and configured Policy results |
| Verify and operate | Tests, runtime startup, intent and audit evidence | Actual outcomes, remaining failures and execution paths |

Build checks verify API use, not whether the business decision is right.
Tests must still verify the application's behavior. A prompt, successful
generation or a clean build alone does not prove the finished application correct.

## Try it with your coding agent

You can start with an agent you already use. Paste this prompt:

```text
Follow the current instructions at https://github.com/teaql/teaql-agent-kit.
Build a small school-management application in C# using SQLite.
Evaluate and repair the model, generate the domain library and prepare a runnable
application workspace. Verify Q, E, Checker and audited Save.
Finish with a report of commands, results and
remaining frictions. Include Q/E examples and relevant intent/audit logs.
Do not claim token savings without a measured comparison.
```

The [Agent Kit](https://github.com/teaql/teaql-agent-kit) guides modeling,
evaluation/repair, generation and application customization. It may install
toolchains and download dependencies; review installation permissions and the
final execution report. It is a workflow, not a guarantee of unattended correctness.

## Run the local example

The [order-line editor](examples/order-line-editor/README.md) shows how a client changes a quantity using `_secureDocRef` and receives the saved order line.

.NET 8 SDK and C# 12+. From a checkout of this repository:

```bash
dotnet run --project examples/conformance/runtime-example-conformance-service-console.csproj
```

The [conformance example](examples/conformance/README.md)
exercises SQLite schema/bootstrap and generated application APIs against this
repository's local runtime. No external database server or generator is needed
to run the retained generated example. Use only the example's test database;
reset/repeated-run behavior is documented in its README.

## Use the published runtime

Current documented runtime: **0.3.0**. Keep domain-library and runtime
versions compatible; regenerate older libraries when their provider or graph
adapter SPI has changed.

```bash
dotnet add package TeaQL.Runtime --version 0.3.0
dotnet add package TeaQL.Provider.Sqlite --version 0.3.0
```

Generation is a separate service; see the [Agent Kit](https://github.com/teaql/teaql-agent-kit)
for producing the application-specific library and workspace. Repository examples
use local source; isolated released-package regression is a separate gate.

## Supported scope

.NET is a backend runtime with SQLite, PostgreSQL and MySQL providers, plus optional ASP.NET Core and Redis integration. Metadata, SQL compilation, provider execution and Context policies are separate modules. Typed Value contracts do not imply allocation-free or boxing-free execution.

One semantic model can produce language-native applications across
[Java](https://github.com/teaql/teaql-java),
[Rust](https://github.com/teaql/teaql-rs),
[TypeScript](https://github.com/teaql/teaql-ts),
[Go](https://github.com/teaql/teaql-golang),
[Swift](https://github.com/teaql/teaql-swift),
[.NET](https://github.com/teaql/teaql-dotnet) and
[Python](https://github.com/teaql/teaql-python).
That does not imply identical APIs, providers or complete cross-language feature parity.
The semantic model defines business objects, fields, relationships and states;
it is not the language model used by a coding agent.
The [conformance matrices](https://github.com/teaql/teaql-conformance)
distinguish implemented source, executed examples, artifact verification and release.

## Verification and customization

```bash
dotnet test src/TeaQL.Core.Tests/TeaQL.Core.Tests.csproj
bash scripts/verify-examples.sh
```

The full example gate is the acceptance entry point for local runtime changes.
External-provider tests need their configured services; skips are not live-provider
evidence. A committed-operation error after audit delivery failure must not be
retried as if the business transaction rolled back.

Install application-owned policies, ID/business-ID services, logging sinks,
transports and other supported SPIs through trusted runtime/Context setup.
Request JSON is not allowed to replace those trusted capabilities.

- [Runtime guide: modules, SPI and advanced verification](RUNTIME_GUIDE.md)
- [School bootstrap example](examples/school-management/README.md)
- [Generated scalar fixture: exact values, canonical names and typed JSON](examples/scalar-type-probe/README.md)
- [Context-owned Schema SPI example](examples/schema-customization/README.md)
- [Context-owned internal ID allocator example](examples/internal-id-customization/README.md)
- [Mutation Policy example](examples/mutation-policy)
- [Case 008 · Four sales breakdowns per store with one typed query](examples/retail-stats-from/README.md)
- [Facet example](examples/facet-trace/README.md)
- [Trace Chain example](examples/trace-chain/README.md)
- [Binary object storage and temporary S3 URLs](examples/object-storage/README.md)
- [Supplier onboarding in 15 locales](examples/supplier-onboarding-i18n/README.md)
- [Modules and native SPI](RUNTIME_GUIDE.md#3-available-modules)

## Safe troubleshooting

Default diagnostics do not authorize plaintext sensitive data. Controlled
debugging requires the exact acknowledgement below and any sensitive sink
required by the runtime:

```bash
export TEAQL_ALLOW_SENSITIVE_PLAINTEXT_LOGS=I_UNDERSTAND_SENSITIVE_DATA_MAY_BE_WRITTEN_TO_DISK
```

Debug output is explicitly labeled. Credentials and unknown bindings remain
protected; the flag does not erase old files or govern application/driver
prints outside TeaQL. Restrict access and retention, then unset it and restart.
See the [runtime guide](RUNTIME_GUIDE.md) for log switches and extension details.

## Optional standard telemetry

The local `TeaQL.Telemetry.OpenTelemetry` project provides an optional standard
module. Add it once at application assembly time; generated business queries and
mutations do not need SDK setup or handwritten spans.

```bash
export TEAQL_TELEMETRY_ENABLED=true
export TEAQL_TELEMETRY_SERVICE_NAME=my-application
export TEAQL_TELEMETRY_OTLP_ENDPOINT=http://localhost:4318
```

Context startup announces whether telemetry is disabled, starting, enabled or
unavailable. Disabled startup reports these three variables without initializing
the SDK. Enabled mode records all supported safe traces, metrics and logs through
private providers, without replacing the customer's global SDK. Ordinary SQL
logging switches remain independent. SQL uses the existing field masking policy;
application-defined sensitive fields must be declared in that policy.

The owned HTTP boundary also prevents Collector text and original transport
exceptions from reaching customer-enabled SDK diagnostics. Private exporter
clients reject redirects and bound streamed responses at four MiB and complete
attempts at three seconds. Official protocol bindings validate each actual
request's acknowledgement, distinguish partial rejection from warnings and keep
remote explanations out of logs. Failed metrics count Metric objects; receiver
rejection counts data points. Its local gate has 703 solution passes, 36 SDK
cases, fifteen actual three-signal receiver scenarios and all ten example groups,
including generated Q/E graph replays under failing HTTP. Exact record identities
keep queued, staged and exporting records within the default 2,048-record budget.
Flush waits for actual export completion; concurrent shutdown callers join one
cleanup. Four 1,500-query pressure replays verify recovered capacity, about
5.9-second backlogged shutdown, separate failed-attempt/retirement counts and zero
active HTTP after all three transports close. Typed Q/E and audited saves still
work after shutdown. Advanced graph/stream and internal artifacts remain open.

The [complete Order example](examples/trace-chain/standard-order/dotnet-app-console/Program.cs) uses
generated Q/E, `Offset/Limit + ExecuteForListAsync`, explicit count, relationship
previews and facets. Count and data statements share one list-operation root.
Its source gate uses the checked-in generated library and runs twice on one
SQLite database, checking audited seeds and unchanged generated sources. It
requires no generator checkout or remote generation service:

```bash
bash examples/trace-chain/verify-standard-order.sh
```

These are local source-module gates, not a claim that a new public package has
been released. Collector failures cannot substitute for or disable durable
business audit delivery.

The [standard graph example](examples/trace-chain/standard-graph/dotnet-app-console/Program.cs)
also verifies inherited and explicit per-entity reasons, mixed create/update/
version-backed delete, independent same-ID entity versions and four-level E
traversal. Its generated library is checked in, with runtime dependencies bound
to repository sources:

```bash
bash examples/trace-chain/verify-standard-graph.sh
```

The graph operation remains active through commit callbacks and provider cleanup.
If provider cleanup fails, telemetry records failure and the Context save gate
is released so later saves can proceed; no already committed transaction is
rolled back by telemetry.

The [standard scalar-stream example](examples/trace-chain/standard-graph/dotnet-app-console/standard-stream/Program.cs)
uses the same checked-in graph library. It verifies lazy enumeration, immutable
request capture, three-row completion, one-row early close and cancellation
inside a prefetched two-row chunk. Only entities delivered to the caller count
as results; prefetched rows do not. A normal query between stream polls keeps an
independent trace. The runtime owns the logical root through cursor disposal,
and generated code delegates hydration without SDK setup:

```bash
bash examples/trace-chain/verify-standard-stream.sh
```

Scalar streams reject unsupported relation/facet enhancement rather than
silently changing query semantics. Application-owned telemetry scopes retain
their existing failure contract through the completion-metadata default method.
