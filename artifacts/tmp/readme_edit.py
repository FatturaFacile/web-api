p = "README.md"
s = open(p, encoding="utf-8").read()
s = s.replace("(`GET`, `POST`). `NoContactLedger` still reports zeros although invoices and payments now exist. `Sales.DeliveryNotes`",
              "(`GET`, `POST`). `Sales.DeliveryNotes`", 1)
s = s.replace("Not ported\n  yet: the credit check, margin guardrail, declaration of intent and blanket agreement hooks of the\n  confirmation (an order is confirmed with `credit_status` `not_checked`; `credit_hold_id` is null and `holds` empty),",
              "Not ported\n  yet: the margin guardrail, declaration of intent and blanket agreement hooks of the\n  confirmation (the credit check runs, see the credit management bullet),", 1)
s = s.replace("read their figures from `IContactLedger` (`NoContactLedger` reports zeros until invoices and payments are migrated)",
              "read their figures from `IContactLedger` (`EfContactLedger`: issued invoices, credit notes and payments of the tenant)", 1)
marker = "- The OpenAPI document is not split per API version"
block = (
"- Credit management and receivables (slice B1c) are ported: `invoicing/customer-credit/*` (3), `invoicing/customer-ledger/*` (2),\n"
"  `invoicing/receivables/*` (items, allocations, credit limits, overrides, risk, credit check, ledger, statement, aging, DSO,\n"
"  dashboard, provision) and `invoicing/reports/{receivables-aging,sales-register}`. Order confirmation runs the credit check\n"
"  (`sales.credit_check_mode` block, warn or off; a refused order goes on hold with a `credit_limit` `sales_order_holds` row).\n"
"  Receivable items and the customer ledger are synchronized lazily from the invoices when they are read (Laravel writes them\n"
"  when an invoice is posted). Documented stubs: statement `pdf` and `xlsx` answer 503 `statement_export_unavailable`\n"
"  (`ICustomerStatementExporter`), `statement/send` only stores a queued `customer_statement_dispatches` row (no mail\n"
"  transport), the provision posting creates no journal entry (`IProvisionJournalPoster`, ledger is phase B3), and the VAT\n"
"  lines of `sales-register` are derived from the invoice items instead of the posted journal (`journal_entry_id` is null).\n"
"  Aging bounds are the defaults 30, 60, 90 and 120 days (there is no `receivables` preference group). Credit write\n"
"  endpoints require a credit manager (owner, admin, accountant or sales_manager membership). Validation messages of a few\n"
"  credit rules are English only. The legacy `Features/Receivables` commands (used by the CRM insights controller) were left\n"
"  untouched and share type names with the new `Sales.Receivables.Credit` namespace.\n")
assert marker in s
s = s.replace(marker, block + marker, 1)
open(p, "w", encoding="utf-8", newline="").write(s)
