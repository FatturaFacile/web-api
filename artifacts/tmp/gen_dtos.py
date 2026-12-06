import os

root = r"C:/Users/david/source/repos/FatturaFacile.Api/FatturaFacile.Application/Sales/Receivables"
os.makedirs(root, exist_ok=True)

HEADER = """// <copyright file="{name}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

{usings}namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// {summary}
/// </summary>
{param_docs}public sealed record {name}(
{params});
"""


def render(name, summary, fields):
    fields = [(tuple(f) + (None,))[:4] for f in fields]
    needs_fixed = any(t.startswith("F2:") or t.startswith("F6:") for t, _, _, _ in fields)
    needs_json = any(t.startswith("JsonElement") for t, _, _, _ in fields)
    needs_names = any(j for _, _, _, j in fields)
    usings = ""
    if needs_json:
        usings += "using System.Text.Json;\n"
    if needs_names:
        usings += "using System.Text.Json.Serialization;\n"
    if needs_fixed:
        usings += "using FatturaFacile.Application.Responses;\n"
    if usings:
        usings += "\n"
    param_docs = "".join("/// <param name=\"{}\">{}</param>\n".format(n, d) for _, n, d, _ in fields)
    params = []
    for t, n, _, j in fields:
        attrs = ""
        if t.startswith("F2:"):
            attrs = "FixedScaleDecimal(2)"
            t = t[3:]
        elif t.startswith("F6:"):
            attrs = "FixedScaleDecimal(6)"
            t = t[3:]
        if j:
            attrs = (attrs + ", " if attrs else "") + 'JsonPropertyName("' + j + '")'
        prefix = "[property: " + attrs + "] " if attrs else ""
        params.append("    " + prefix + t + " " + n)
    return HEADER.format(name=name, usings=usings, summary=summary, param_docs=param_docs, params=",\n".join(params))


specs = {}


def dto(name, summary, *fields):
    specs[name] = (summary, list(fields))


dto("CreditLimitDto", "A credit limit of a customer (Laravel \"CustomerCreditLimitResource\"; the amounts are strings with two decimals).",
    ("Guid", "Id", "The limit identifier."),
    ("Guid", "CustomerId", "The customer."),
    ("string", "Currency", "The currency of the amounts."),
    ("F2:decimal", "GrantedLimit", "The granted limit."),
    ("F2:decimal", "InsuredLimit", "The insured limit."),
    ("F2:decimal", "InsuredCover", "The part of the insured limit the policy covers."),
    ("string?", "InsurerName", "The insurer."),
    ("string?", "PolicyNumber", "The policy number."),
    ("F2:decimal", "CoveragePercentage", "The covered percentage of the insured limit."),
    ("int?", "MaxOverdueDays", "The days of delay that breach the limit."),
    ("F2:decimal", "OverdueToleranceAmount", "The tolerated overdue amount."),
    ("string", "ReactionPolicy", "The reaction to a breach."),
    ("DateOnly", "ValidFrom", "The first day of validity."),
    ("DateOnly?", "ValidTo", "The last day of validity."),
    ("bool", "IsActive", "Whether the limit is active."),
    ("string?", "Notes", "The notes."))

dto("CreditOverrideDto", "A credit override of a customer (Laravel \"CustomerCreditOverrideResource\").",
    ("Guid", "Id", "The override identifier."),
    ("Guid", "CustomerId", "The customer."),
    ("string", "Scope", "The covered documents."),
    ("string", "Reason", "Why the override was granted."),
    ("Guid", "AuthorizedBy", "The user who granted it."),
    ("DateTime?", "ExpiresAt", "When it expires."),
    ("DateTime?", "RevokedAt", "When it was revoked."),
    ("string?", "RevokeReason", "Why it was revoked."),
    ("DateTime?", "CreatedAt", "When it was granted."))

dto("CreditDecisionDto", "The verdict of the credit policy for a new document (Laravel \"CreditDecision::toArray\").",
    ("string", "Outcome", "\"ok\", \"warning\" or \"block\"."),
    ("IReadOnlyList<string>", "Breaches", "The breached rules (\"over_limit\", \"overdue_days\", \"credit_hold\")."),
    ("string?", "Reason", "The text that explains the breaches."),
    ("F2:decimal", "Exposure", "The projected exposure."),
    ("F2:decimal", "Limit", "The granted limit."),
    ("bool", "Overridden", "Whether an override lifted the block."),
    ("string?", "ReactionPolicy", "The reaction policy that applied."))

dto("CreditExposureDto", "The credit exposure of a customer.",
    ("F2:decimal", "OpenInvoices", "The open receivables."),
    ("F2:decimal", "UnbilledDeliveryNotes", "The issued delivery notes not yet invoiced."),
    ("F2:decimal", "ConfirmedOrders", "The confirmed orders not yet delivered."),
    ("F2:decimal", "UnreconciledPayments", "The payments not yet allocated."),
    ("F2:decimal", "TotalExposure", "The total exposure."),
    ("F2:decimal", "OverdueAmount", "The overdue amount."),
    ("int", "OverdueItems", "The number of overdue open items."),
    ("int", "MaxDaysPastDue", "The days of the oldest overdue open item."))

dto("CustomerCreditStatusDto", "The credit status of a customer: limit, exposure, utilization, decision and active overrides.",
    ("Guid", "CustomerId", "The customer."),
    ("DateOnly", "AsOf", "The day of the status."),
    ("CreditLimitDto?", "Limit", "The limit in force."),
    ("CreditExposureDto", "Exposure", "The exposure."),
    ("string?", "UtilizationPercent", "The utilization of the limit, when there is one."),
    ("string?", "AvailableCredit", "The credit left, when there is a limit."),
    ("F2:decimal", "InsuredCover", "The insured cover."),
    ("F2:decimal", "UninsuredExposure", "The exposure not covered by the insurance."),
    ("bool", "IsCreditHold", "Whether the customer is on credit hold."),
    ("bool", "IsBlocked", "Whether new orders are blocked."),
    ("CreditDecisionDto", "Decision", "The decision for a new order."),
    ("IReadOnlyList<CreditOverrideDto>", "Overrides", "The active overrides."))

dto("RiskFactorDto", "One factor of the credit risk score.",
    ("string", "Key", "The factor."),
    ("string?", "Value", "The measured value."),
    ("decimal", "Points", "The points the factor adds."))

dto("CreditRiskDto", "The credit risk assessment of a customer.",
    ("Guid", "CustomerId", "The customer."),
    ("int", "Score", "The score from 0 to 100."),
    ("string", "Rating", "\"low\", \"medium\", \"high\" or \"critical\"."),
    ("IReadOnlyList<RiskFactorDto>", "Factors", "The factors."),
    ("bool", "Blocked", "Whether the customer is blocked."))

dto("ReceivableAllocationDto", "An allocation of an open item (Laravel \"ReceivableAllocationResource\").",
    ("Guid", "Id", "The allocation identifier."),
    ("Guid", "ReceivableItemId", "The settled item."),
    ("string", "SourceType", "The kind of settlement."),
    ("string", "Origin", "\"manual\" or \"sync\"."),
    ("Guid?", "SourceId", "The source document."),
    ("string?", "SourceReference", "The reference."),
    ("F2:decimal", "Amount", "The amount; negative for a debit adjustment."),
    ("DateOnly", "ValueDate", "The value date."),
    ("string?", "Notes", "The notes."),
    ("Guid?", "AllocatedBy", "The user who allocated."),
    ("DateTime?", "ReversedAt", "When it was reversed."))

dto("ReceivableItemDto", "An open item of the receivables (Laravel \"ReceivableItemResource\").",
    ("Guid", "Id", "The item identifier."),
    ("Guid", "CustomerId", "The customer."),
    ("Guid?", "InvoiceId", "The invoice."),
    ("int", "Sequence", "The installment number."),
    ("string", "DocumentType", "\"invoice\" or \"debit_note\"."),
    ("string?", "DocumentNumber", "The document number."),
    ("string", "Currency", "The currency."),
    ("F2:decimal", "OriginalAmount", "The original amount."),
    ("F2:decimal", "OpenAmount", "The open amount."),
    ("F2:decimal", "SettledAmount", "The settled amount."),
    ("DateOnly", "IssueDate", "The issue date."),
    ("DateOnly", "DueDate", "The due date."),
    ("DateOnly?", "ValueDate", "The latest value date."),
    ("string", "Status", "The status, \"overdue\" for a late open item."),
    ("string", "StoredStatus", "The stored status."),
    ("int", "DaysPastDue", "The days past the due date."),
    ("string?", "DisputeReason", "The reason of the dispute."),
    ("IReadOnlyList<ReceivableAllocationDto>?", "Allocations", "The allocations, when loaded."))

dto("AllocationResultDto", "The result of an allocation request: the new allocations and the recomputed items.",
    ("IReadOnlyList<ReceivableAllocationDto>", "Allocations", "The new allocations."),
    ("IReadOnlyList<ReceivableItemDto>", "Items", "The recomputed items."))

dto("LedgerMovementDto", "A movement of the receivables ledger of a customer.",
    ("DateOnly", "Date", "The date of the movement."),
    ("DateOnly", "ValueDate", "The value date."),
    ("string", "Kind", "\"document\" or the kind of allocation."),
    ("string", "DocumentType", "The document type or allocation type."),
    ("string?", "Reference", "The reference."),
    ("Guid", "ReceivableItemId", "The open item."),
    ("Guid?", "AllocationId", "The allocation, for a settlement."),
    ("string", "Currency", "The currency."),
    ("F2:decimal", "Debit", "The debit amount."),
    ("F2:decimal", "Credit", "The credit amount."),
    ("DateOnly?", "DueDate", "The due date, for a document."),
    ("string", "Status", "The status of the item."),
    ("F2:decimal", "Balance", "The running balance."))

dto("ReceivableLedgerDto", "The receivables ledger of a customer.",
    ("IReadOnlyList<LedgerMovementDto>", "Movements", "The movements in the requested period."),
    ("F2:decimal", "ClosingBalance", "The balance after the last movement."))

dto("AgingBucketDto", "An aging bucket.",
    ("string", "Key", "The key (\"current\", \"1_30\", ...)."),
    ("int", "From", "The first day past due."),
    ("int?", "To", "The last day past due; empty for the last bucket."))

dto("AgingCustomerDto", "The aging of the open items of one customer.",
    ("Guid", "CustomerId", "The customer."),
    ("IReadOnlyDictionary<string, string>", "Buckets", "The open amount by bucket."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("F2:decimal", "TotalOverdue", "The overdue amount."),
    ("int", "Items", "The number of open items."),
    ("string?", "CustomerName", "The name of the customer."))

dto("ReceivablesAgingDto", "The aging of the receivables (Laravel \"ReceivableAgingService::aging\").",
    ("DateOnly", "AsOf", "The day of the report."),
    ("string", "Currency", "The currency of the amounts."),
    ("IReadOnlyList<string>", "AvailableCurrencies", "The currencies of the open items."),
    ("IReadOnlyList<AgingBucketDto>", "Buckets", "The buckets."),
    ("IReadOnlyDictionary<string, string>", "Totals", "The open amount by bucket."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("F2:decimal", "TotalOverdue", "The overdue amount."),
    ("F2:decimal", "Over90", "The amount more than 90 days overdue."),
    ("IReadOnlyList<AgingCustomerDto>", "Customers", "The customers, the most overdue first."))

dto("DsoDto", "The days sales outstanding.",
    ("DateOnly", "AsOf", "The day of the calculation."),
    ("int", "PeriodDays", "The length of the sales period."),
    ("string", "Currency", "The currency."),
    ("F2:decimal", "Receivables", "The open receivables."),
    ("F2:decimal", "CreditSales", "The net invoiced sales of the period."),
    ("string?", "Dso", "The days sales outstanding; empty when there are receivables but no sales."))

dto("ProvisionLineDto", "The provision of one aging bucket.",
    ("string", "Key", "The bucket."),
    ("int", "From", "The first day past due."),
    ("int?", "To", "The last day past due."),
    ("F2:decimal", "OpenAmount", "The open amount of the bucket."),
    ("F2:decimal", "RatePercent", "The rate applied."),
    ("F2:decimal", "Provision", "The provision."),
    ("bool", "IsDefaultRate", "Whether the default rate applied."))

dto("ProvisionDto", "The bad debt provision of the receivables.",
    ("DateOnly", "AsOf", "The day of the calculation."),
    ("string", "Currency", "The currency."),
    ("IReadOnlyList<ProvisionLineDto>", "Lines", "The provision by bucket."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("F2:decimal", "TotalProvision", "The total provision."),
    ("F2:decimal", "NetRealizableValue", "The open amount less the provision."))

dto("ProvisionPostingDto", "A booked adjustment of the bad debt provision.",
    ("Guid", "Id", "The posting identifier."),
    ("DateOnly", "AsOf", "The date of the calculation."),
    ("string", "Currency", "The currency."),
    ("F2:decimal", "TotalProvision", "The provision that was due."),
    ("F2:decimal", "PreviousProvision", "The provision booked before."),
    ("F2:decimal", "AdjustmentAmount", "The booked adjustment."),
    ("Guid?", "JournalEntryId", "The journal entry of the general ledger."),
    ("JsonElement?", "Breakdown", "The provision by bucket."),
    ("DateTime?", "CreatedAt", "When it was booked."))

dto("ProvisionPostResultDto", "The result of a provision posting request.",
    ("bool", "Posted", "Whether an adjustment was booked."),
    ("F2:decimal", "TotalProvision", "The provision that is due."),
    ("F2:decimal", "PreviousProvision", "The provision booked before."),
    ("F2:decimal", "AdjustmentAmount", "The adjustment."),
    ("ProvisionPostingDto?", "Posting", "The booked posting, when there is one."))

dto("StatementTenantDto", "The company that issues a statement.",
    ("Guid?", "Id", "The tenant."),
    ("string", "Name", "The legal name."))

dto("StatementCustomerDto", "The customer of a statement.",
    ("Guid", "Id", "The customer."),
    ("string", "Name", "The name."),
    ("string?", "Email", "The e-mail address."))

dto("StatementPeriodDto", "The period of a statement.",
    ("DateOnly", "From", "The first day."),
    ("DateOnly", "To", "The last day."))

dto("StatementOpenItemDto", "An open item listed on a statement.",
    ("Guid", "ReceivableItemId", "The open item."),
    ("string", "DocumentType", "The document type."),
    ("string?", "DocumentNumber", "The document number."),
    ("DateOnly", "IssueDate", "The issue date."),
    ("DateOnly", "DueDate", "The due date."),
    ("F2:decimal", "OriginalAmount", "The original amount."),
    ("F2:decimal", "OpenAmount", "The open amount."),
    ("int", "DaysPastDue", "The days past the due date."),
    ("bool", "IsOverdue", "Whether the item is overdue."),
    ("string", "Status", "The status."))

dto("StatementCreditDto", "The credit summary of a statement.",
    ("string?", "GrantedLimit", "The granted limit."),
    ("F2:decimal", "TotalExposure", "The total exposure."),
    ("string?", "AvailableCredit", "The credit left."))

dto("CustomerStatementDto", "The account statement of a customer (Laravel \"CustomerStatementService::build\").",
    ("StatementTenantDto", "Tenant", "The company."),
    ("StatementCustomerDto", "Customer", "The customer."),
    ("string", "Currency", "The currency."),
    ("StatementPeriodDto", "Period", "The period."),
    ("DateOnly", "AsOf", "The day the open items are measured."),
    ("F2:decimal", "OpeningBalance", "The balance before the period."),
    ("IReadOnlyList<LedgerMovementDto>", "Movements", "The movements of the period."),
    ("F2:decimal", "ClosingBalance", "The balance at the end of the period."),
    ("IReadOnlyList<StatementOpenItemDto>", "OpenItems", "The open items."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("F2:decimal", "TotalOverdue", "The overdue amount."),
    ("ReceivablesAgingDto", "Aging", "The aging of the customer."),
    ("StatementCreditDto", "Credit", "The credit summary."))

dto("StatementDispatchDto", "The answer to a request to e-mail a statement.",
    ("Guid", "Id", "The dispatch identifier."),
    ("string", "Status", "\"queued\"."),
    ("string", "Recipient", "The e-mail address."))

dto("ReceivablesKpisDto", "The key figures of the receivables dashboard.",
    ("F2:decimal", "TotalExposure", "The sum of the positive exposures of the customers with open items."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("F2:decimal", "OverdueAmount", "The overdue amount."),
    ("F2:decimal", "Over90", "The amount more than 90 days overdue."),
    ("string?", "Dso", "The days sales outstanding."),
    ("F2:decimal", "BadDebtProvision", "The provision that is due."),
    ("F2:decimal", "NetRealizableValue", "The open amount less the provision."),
    ("int", "BlockedCustomers", "The customers that cannot place orders."),
    ("int", "ActiveOverrides", "The credit overrides in force."))

dto("BlockedCustomerDto", "A customer blocked by the credit policy.",
    ("Guid", "CustomerId", "The customer."),
    ("string?", "Reason", "Why the customer is blocked."),
    ("F2:decimal", "Exposure", "The projected exposure."),
    ("F2:decimal", "Limit", "The granted limit."))

dto("ReceivablesDashboardDto", "The receivables dashboard (Laravel \"ReceivablesDashboardService::summary\").",
    ("DateOnly", "AsOf", "The day of the dashboard."),
    ("string", "Currency", "The currency."),
    ("ReceivablesKpisDto", "Kpis", "The key figures."),
    ("ReceivablesAgingDto", "Aging", "The aging."),
    ("IReadOnlyList<BlockedCustomerDto>", "Blocked", "The blocked customers."))

dto("CustomerLedgerEntryDto", "An entry of the customer sub-ledger (Laravel \"CustomerLedgerEntryResource\").",
    ("Guid", "Id", "The entry identifier."),
    ("Guid?", "TenantId", "The tenant."),
    ("Guid", "CustomerId", "The customer."),
    ("Guid?", "InvoiceId", "The invoice."),
    ("string", "EntryNumber", "The entry number."),
    ("DateOnly", "EntryDate", "The date of the movement."),
    ("DateOnly?", "DueDate", "The due date."),
    ("string", "EntryType", "\"invoice\", \"credit_note\" or \"payment\"."),
    ("string?", "DocumentReference", "The reference of the document."),
    ("decimal", "DebitAmount", "The debit amount."),
    ("decimal", "CreditAmount", "The credit amount."),
    ("decimal", "BalanceAfter", "The balance after the entry."),
    ("decimal", "ClearedAmount", "The amount collected."),
    ("decimal", "OutstandingAmount", "The amount still to collect."),
    ("string", "Currency", "The currency."),
    ("string", "Status", "The status."))

dto("CustomerLedgerAgingDto", "The aging of the sub-ledger of a customer.",
    ("Guid", "CustomerId", "The customer."),
    ("Guid?", "TenantId", "The tenant."),
    ("LedgerAgingBucketsDto", "AgingBuckets", "The amounts by bucket."))

dto("LedgerAgingBucketsDto", "The amounts of the sub-ledger by age.",
    ("decimal", "Current", "Not yet due."),
    ("decimal", "Days1To30", "Up to 30 days overdue.", "days_1_30"),
    ("decimal", "Days31To60", "31 to 60 days overdue.", "days_31_60"),
    ("decimal", "Days61To90", "61 to 90 days overdue.", "days_61_90"),
    ("decimal", "Days90Plus", "More than 90 days overdue.", "days_90_plus"),
    ("decimal", "TotalOverdue", "The overdue total."),
    ("decimal", "TotalOutstanding", "The outstanding total."))

dto("HoldReleaseDto", "The answer to the release of an order hold.",
    ("string", "HoldId", "The hold."),
    ("string", "Status", "The status of the hold."))

dto("SalesRegisterVatDto", "The VAT of a sales register row for one rate.",
    ("F2:decimal", "Rate", "The VAT rate."),
    ("F2:decimal", "Taxable", "The taxable amount."),
    ("F2:decimal", "Tax", "The tax amount."))

dto("SalesRegisterRowDto", "A document of the sales register.",
    ("Guid", "InvoiceId", "The document."),
    ("string", "InvoiceNumber", "The number."),
    ("DateOnly", "Date", "The date."),
    ("string", "DocumentType", "The fiscal document type."),
    ("Guid", "CustomerId", "The customer."),
    ("string?", "CustomerName", "The name of the customer."),
    ("string?", "CustomerVatNumber", "The VAT number of the customer."),
    ("string", "Currency", "The currency."),
    ("F6:decimal", "ExchangeRate", "The exchange rate."),
    ("F2:decimal", "TotalNet", "The net total, negative for a credit note."),
    ("F2:decimal", "TotalTax", "The tax total, negative for a credit note."),
    ("F2:decimal", "TotalGross", "The gross total, negative for a credit note."),
    ("Guid?", "JournalEntryId", "The journal entry of the general ledger."),
    ("IReadOnlyList<SalesRegisterVatDto>", "Vat", "The VAT by rate."))

dto("SalesRegisterTotalDto", "The totals of the sales register in one currency.",
    ("string", "Currency", "The currency."),
    ("int", "Documents", "The number of documents."),
    ("F2:decimal", "TotalNet", "The net total."),
    ("F2:decimal", "TotalTax", "The tax total."),
    ("F2:decimal", "TotalGross", "The gross total."))

dto("SalesRegisterDto", "The sales register of a period (Laravel \"SalesReportService::salesRegister\").",
    ("DateOnly", "From", "The first day."),
    ("DateOnly", "To", "The last day."),
    ("IReadOnlyList<SalesRegisterRowDto>", "Documents", "The documents."),
    ("IReadOnlyList<SalesRegisterTotalDto>", "Totals", "The totals by currency."))

dto("AgingReportDocumentDto", "An open installment of the receivables aging report.",
    ("Guid", "InvoiceId", "The invoice."),
    ("string", "InvoiceNumber", "The invoice number."),
    ("int", "Installment", "The installment."),
    ("DateOnly?", "DueDate", "The due date."),
    ("F2:decimal", "OpenAmount", "The open amount."),
    ("int", "DaysPastDue", "The days past the due date."),
    ("string", "Bucket", "The aging bucket."))

dto("AgingReportCustomerDto", "The aging report of one customer in one currency; the buckets are flat as in Laravel.",
    ("Guid", "CustomerId", "The customer."),
    ("string?", "CustomerName", "The name of the customer."),
    ("string", "Currency", "The currency."),
    ("F2:decimal", "Current", "Not yet due."),
    ("F2:decimal", "Days1To30", "Up to 30 days overdue.", "days_1_30"),
    ("F2:decimal", "Days31To60", "31 to 60 days overdue.", "days_31_60"),
    ("F2:decimal", "Days61To90", "61 to 90 days overdue.", "days_61_90"),
    ("F2:decimal", "Over90", "More than 90 days overdue."),
    ("F2:decimal", "TotalOpen", "The total open amount."),
    ("IReadOnlyList<AgingReportDocumentDto>", "Documents", "The open installments."))

dto("AgingReportTotalDto", "The totals of the aging report in one currency.",
    ("string", "Currency", "The currency."),
    ("F2:decimal", "Current", "Not yet due."),
    ("F2:decimal", "Days1To30", "Up to 30 days overdue.", "days_1_30"),
    ("F2:decimal", "Days31To60", "31 to 60 days overdue.", "days_31_60"),
    ("F2:decimal", "Days61To90", "61 to 90 days overdue.", "days_61_90"),
    ("F2:decimal", "Over90", "More than 90 days overdue."),
    ("F2:decimal", "TotalOpen", "The total open amount."))

dto("ReceivablesAgingReportDto", "The receivables aging report (Laravel \"SalesReportService::receivablesAging\").",
    ("DateOnly", "AsOf", "The day of the report."),
    ("IReadOnlyList<AgingReportCustomerDto>", "Customers", "The customers, the largest open amount first."),
    ("IReadOnlyList<AgingReportTotalDto>", "Totals", "The totals by currency."))

for name, (summary, fields) in specs.items():
    path = os.path.join(root, name + ".cs")
    with open(path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(render(name, summary, fields))
print(len(specs), "DTOs")
