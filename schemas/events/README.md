# Domain event catalog

One JSON Schema (draft 2020-12) per published version of a domain event: `<event-type>/v<version>.schema.json`.
Modules publish these events through the transactional outbox; consumers, webhooks and connectors build on them.

| Event type | Version | Aggregate | Contract |
| --- | --- | --- | --- |
| `invoicing.invoice.issued` | 1 | Invoice | `InvoiceIssued` |
| `wms.stock.below-minimum` | 1 | Product | `StockBelowMinimum` |
| `crm.lead.created` | 1 | Lead | `CrmLeadCreated` |

The contracts are in `src/FatturaFacile.Application/Outbox/Contracts`. The schemas are embedded in the API, seeded into
`event_schemas` and listed by `GET /api/v1/platform/events/catalog`.

## Rules

- **A published version never changes.** Only `title`, `description`, `$comment` and `examples` may be edited. Every
  other change, even an added optional property, needs `v<n+1>.schema.json` and a matching contract version.
- A version is published once it is on the base branch, and is never removed.
- Every schema describes an object that requires `event_id`, `aggregate_id`, `tenant_id`, `occurred_at`, `version` and
  `event_type`, and states its identity in `x-event-type` and `x-event-version`.
- Payloads are snake_case. Consumers ignore members they do not know, so a publisher may be newer than its consumers.
- A consumer declares the versions it supports. Another version is retried and then dead-lettered, ready to be replayed
  after the consumer is upgraded.

## Check

The "Event schema gate" workflow compares this folder with the base branch. To run it locally, extract the base schemas
and pass both folders:

```powershell
git archive dev schemas/events | tar -x -C $env:TEMP\event-schema-base
```

```powershell
dotnet run --project src/FatturaFacile.Api -c Release --no-launch-profile -- --check-event-schemas $env:TEMP\event-schema-base\schemas\events $PWD\schemas\events
```
