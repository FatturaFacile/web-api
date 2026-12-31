// <copyright file="KpiDrillDownSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The source documents of each indicator.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="commerce">The invoices.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="people">The employees.</param>
/// <param name="operations">The production orders and opportunities.</param>
public sealed class KpiDrillDownSources(
    KpiLedgerData ledger,
    KpiCommerceData commerce,
    KpiOrderData orders,
    KpiPeopleData people,
    KpiOperationsData operations)
{
    private static readonly string[] BalanceCodes = [KpiCodes.NetFinancialPosition, KpiCodes.NetWorkingCapital, KpiCodes.CashRunway];
    private static readonly string[] OpenItemCodes = [KpiCodes.ArApAging, KpiCodes.Dso];

    /// <summary>The documents behind an indicator, newest first.</summary>
    /// <param name="kpi">The indicator.</param>
    /// <param name="filter">The narrowed filter.</param>
    /// <param name="segment">The clicked segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public Task<KpiSource> ReadAsync(KpiDefinition kpi, KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kpi);
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(segment);
        return kpi.SourceDocumentType switch
        {
            KpiSources.JournalEntries => JournalEntriesAsync(kpi.Code, filter, segment, cancellationToken),
            KpiSources.Invoices when string.Equals(segment.Side, "payable", StringComparison.Ordinal) => PassiveInvoicesAsync(filter, segment, cancellationToken),
            KpiSources.Invoices => InvoicesAsync(kpi.Code, filter, segment, cancellationToken),
            KpiSources.PassiveInvoices => PassiveInvoicesAsync(filter, segment, cancellationToken),
            KpiSources.SalesOrders => SalesOrdersAsync(kpi.Code, filter, cancellationToken),
            KpiSources.Opportunities => OpportunitiesAsync(kpi.Code, filter, segment, cancellationToken),
            KpiSources.Employees => EmployeesAsync(kpi.Code, filter, cancellationToken),
            KpiSources.LeaveRequests => LeaveRequestsAsync(filter, cancellationToken),
            KpiSources.Timesheets => TimesheetsAsync(filter, segment, cancellationToken),
            _ => ProductionOrdersAsync(filter, cancellationToken),
        };
    }

    private static (DateOnly From, DateOnly To) Bounds(KpiFilter filter, KpiSegment segment)
    {
        // The bounds of a clicked month inside the period, else the whole period.
        if (KpiFilterInputValidator.Day(segment.Period + "-01") is not { } month)
        {
            return (filter.From, filter.To);
        }

        var end = month.AddMonths(1).AddDays(-1);
        return (month > filter.From ? month : filter.From, end < filter.To ? end : filter.To);
    }

    private static Dictionary<string, object?> Row(Guid id, params (string Key, object? Value)[] cells)
    {
        Dictionary<string, object?> row = new(StringComparer.Ordinal) { ["id"] = id };
        foreach (var (key, value) in cells)
        {
            row[key] = value;
        }

        return row;
    }

    private static bool Matches(string type, string? reportingClass, KpiLedgerLine line) =>
        string.Equals(type, line.AccountType, StringComparison.Ordinal)
        && (reportingClass is null || string.Equals(reportingClass, line.ReportingClass, StringComparison.Ordinal));

    private static bool IsClosed(SbcOpportunityForecast opportunity, string? wanted, KpiFilter filter) =>
        !SalesKpiWidgetCalculator.IsOpen(opportunity.KanbanStage)
        && string.Equals(wanted ?? opportunity.KanbanStage, opportunity.KanbanStage, StringComparison.Ordinal)
        && KpiFilter.Between(opportunity.ExpectedCloseDate, filter.From, filter.To);

    private static KpiSource Source(string route, IEnumerable<IReadOnlyDictionary<string, object?>> rows, params string[] columns) =>
        new(columns, route, [.. rows]);

    private static (string Type, string? Class)[] Scopes(string code) => code switch
    {
        KpiCodes.RevenueYtdVsBudget => [(LedgerAccountTypes.Revenue, null)],
        KpiCodes.GrossMargin => [(LedgerAccountTypes.Revenue, null), (LedgerAccountTypes.Cogs, null)],
        KpiCodes.Ebitda => [(LedgerAccountTypes.Revenue, null), (LedgerAccountTypes.Cogs, null), (LedgerAccountTypes.Expense, null)],
        KpiCodes.NetFinancialPosition => [(LedgerAccountTypes.Asset, ReportingClasses.Cash), (LedgerAccountTypes.Liability, ReportingClasses.NonCurrentLiability)],
        KpiCodes.NetWorkingCapital => [(LedgerAccountTypes.Asset, ReportingClasses.Inventory)],
        KpiCodes.InventoryTurnover => [(LedgerAccountTypes.Cogs, null), (LedgerAccountTypes.Asset, ReportingClasses.Inventory)],
        _ => [(LedgerAccountTypes.Asset, ReportingClasses.Cash)],
    };

    private async Task<KpiSource> JournalEntriesAsync(string code, KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        var (from, to) = Bounds(filter, segment);
        var scopes = Scopes(code);
        var isBalance = BalanceCodes.Contains(code, StringComparer.Ordinal);
        var first = isBalance ? DateOnly.MinValue : from;
        var rows = (await ledger.LinesAsync(cancellationToken).ConfigureAwait(false))
            .Where(l => KpiFilter.Between(l.Date, first, to) && filter.Covers(l.CompanyId, l.CostCenterId)
                && scopes.Any(s => Matches(s.Type, s.Class, l)))
            .GroupBy(l => l.EntryId)
            .Select(g => (Head: g.First(), Debit: g.Sum(l => l.Debit), Credit: g.Sum(l => l.Credit)))
            .OrderByDescending(e => e.Head.Date)
            .ThenBy(e => e.Head.EntryNumber, StringComparer.Ordinal)
            .Select(e => Row(
                e.Head.EntryId,
                ("entry_number", e.Head.EntryNumber),
                ("posting_date", e.Head.Date),
                ("description", e.Head.Description),
                ("debit", KpiMath.Round(e.Debit)),
                ("credit", KpiMath.Round(e.Credit)),
                ("status", e.Head.Status),
                ("company_id", e.Head.CompanyId)));
        return Source("/general-ledger/journal-entries", rows, "entry_number", "posting_date", "description", "debit", "credit", "status");
    }

    private async Task<KpiSource> InvoicesAsync(string code, KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        var (from, to) = Bounds(filter, segment);
        var openOnly = OpenItemCodes.Contains(code, StringComparer.Ordinal);
        var sales = (await commerce.SalesAsync(cancellationToken).ConfigureAwait(false))
            .Where(s => s.Date <= to && (openOnly ? s.Open != 0m : s.Date >= from));
        if (openOnly && segment.Bucket is { } bucket)
        {
            sales = sales.Where(s => string.Equals(FinanceKpiWidgetCalculator.Bucket(s.DueDate, filter.To), bucket, StringComparison.Ordinal));
        }

        if (Guid.TryParse(segment.ContactId, out var contact))
        {
            sales = sales.Where(s => s.ContactId == contact);
        }

        if (Guid.TryParse(segment.ProductId, out var product))
        {
            var ids = (await commerce.SaleLinesAsync(cancellationToken).ConfigureAwait(false))
                .Where(l => l.ProductId == product)
                .Select(l => l.InvoiceId)
                .ToHashSet();
            sales = sales.Where(s => ids.Contains(s.Id));
        }

        var rows = sales.OrderByDescending(s => s.Date).ThenBy(s => s.Number, StringComparer.Ordinal).Select(s => Row(
            s.Id,
            ("invoice_number", s.Number),
            ("date", s.Date),
            ("due_date", s.DueDate),
            ("contact_id", s.ContactId),
            ("currency", s.Currency),
            ("total_net", s.TotalNet),
            ("total_gross", s.TotalGross),
            ("total_paid", s.TotalPaid),
            ("payment_status", s.PaymentStatus)));
        return Source(
            "/invoicing/invoices", rows, "invoice_number", "date", "due_date", "contact_id", "currency", "total_net", "total_gross", "total_paid", "payment_status");
    }

    private async Task<KpiSource> PassiveInvoicesAsync(KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        var rows = (await commerce.PurchasesAsync(cancellationToken).ConfigureAwait(false))
            .Where(p => p.Date <= filter.To && p.Open != 0m
                && (segment.Bucket is null || string.Equals(FinanceKpiWidgetCalculator.Bucket(p.DueDate, filter.To), segment.Bucket, StringComparison.Ordinal)))
            .OrderByDescending(p => p.Date)
            .ThenBy(p => p.Number, StringComparer.Ordinal)
            .Select(p => Row(
                p.Id,
                ("invoice_number", p.Number),
                ("date", p.Date),
                ("due_date", p.DueDate),
                ("supplier_id", p.SupplierId),
                ("currency", p.Currency),
                ("total_amount", p.TotalAmount),
                ("total_paid", p.TotalPaid),
                ("payment_status", p.PaymentStatus)));
        return Source(
            "/procurement/vendor-invoices", rows, "invoice_number", "date", "due_date", "supplier_id", "currency", "total_amount", "total_paid", "payment_status");
    }

    private async Task<KpiSource> SalesOrdersAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        var all = await orders.OrdersAsync(cancellationToken).ConfigureAwait(false);
        var rows = all
            .Where(o => string.Equals(code, KpiCodes.Otif, StringComparison.Ordinal)
                ? OperationsKpiWidgetCalculator.IsDue(o, filter)
                : ExecutiveKpiWidgetCalculator.IsOpenOrder(o.Status) && o.Date <= filter.To)
            .OrderByDescending(o => o.Date)
            .ThenBy(o => o.Number, StringComparer.Ordinal)
            .Select(o => Row(
                o.Id,
                ("order_number", o.Number),
                ("date", o.Date),
                ("requested_delivery_date", o.RequestedDeliveryDate),
                ("contact_id", o.ContactId),
                ("currency", o.Currency),
                ("total_net", o.TotalNet),
                ("status", o.Status),
                ("delivered_percentage", KpiMath.Round(o.DeliveredPercentage))));
        return Source("/sales/orders", rows, "order_number", "date", "requested_delivery_date", "contact_id", "total_net", "status", "delivered_percentage");
    }

    private async Task<KpiSource> OpportunitiesAsync(string code, KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        var winRate = string.Equals(code, KpiCodes.WinRate, StringComparison.Ordinal);
        var wanted = segment.Outcome is { } outcome ? "closed_" + outcome : null;
        var rows = (await operations.OpportunitiesAsync(cancellationToken).ConfigureAwait(false))
            .Where(o => winRate ? IsClosed(o, wanted, filter) : SalesKpiWidgetCalculator.IsOpen(o.KanbanStage))
            .OrderByDescending(o => o.GrossAmount)
            .ThenBy(o => o.OpportunityCode, StringComparer.Ordinal)
            .Select(o => Row(
                o.Id,
                ("opportunity_number", o.OpportunityCode),
                ("name", o.Title),
                ("stage", o.KanbanStage),
                ("amount", o.GrossAmount),
                ("currency", o.Currency),
                ("probability", o.WinProbabilityPct),
                ("expected_close_date", o.ExpectedCloseDate)));
        return Source("/crm/opportunities", rows, "opportunity_number", "name", "stage", "amount", "probability", "expected_close_date");
    }

    private async Task<KpiSource> EmployeesAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        var leavers = string.Equals(code, KpiCodes.HeadcountTurnover, StringComparison.Ordinal);
        var rows = (await people.PeopleAsync(cancellationToken).ConfigureAwait(false))
            .Where(p => filter.Covers(p.CompanyId, p.CostCenterId)
                && (leavers ? KpiFilter.Between(p.TerminationDate, filter.From, filter.To) : p.EmployedOn(filter.To)))
            .OrderBy(p => p.Number, StringComparer.Ordinal)
            .Select(p => Row(
                p.Id,
                ("employee_number", p.Number),
                ("full_name", p.FullName),
                ("company_id", p.CompanyId),
                ("department_id", p.DepartmentId),
                ("team_id", p.TeamId),
                ("fte_ratio", p.FteRatio),
                ("hire_date", p.HireDate),
                ("termination_date", p.TerminationDate),
                ("employment_status", p.Status)));
        return Source("/hr/employees", rows, "employee_number", "full_name", "department_id", "fte_ratio", "hire_date", "termination_date");
    }

    private async Task<KpiSource> LeaveRequestsAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var rows = (await people.AbsencesAsync(cancellationToken).ConfigureAwait(false))
            .Where(a => KpiFilter.Between(a.Start, filter.From, filter.To) && filter.IncludesCompany(a.CompanyId))
            .OrderByDescending(a => a.Start)
            .ThenBy(a => a.Number, StringComparer.Ordinal)
            .Select(a => Row(
                a.Id,
                ("request_number", a.Number),
                ("employee_id", a.EmployeeId),
                ("category", a.Category),
                ("start_date", a.Start),
                ("end_date", a.End),
                ("total_hours", a.Hours)));
        return Source("/hr/leave-requests", rows, "request_number", "employee_id", "category", "start_date", "end_date", "total_hours");
    }

    private async Task<KpiSource> TimesheetsAsync(KpiFilter filter, KpiSegment segment, CancellationToken cancellationToken)
    {
        var (from, to) = Bounds(filter, segment);
        var times = (await people.TimeAsync(cancellationToken).ConfigureAwait(false))
            .Where(t => KpiFilter.Between(t.Date, from, to) && filter.Covers(t.CompanyId, t.CostCenterId));
        if (Guid.TryParse(segment.TeamId, out var team))
        {
            times = times.Where(t => t.TeamId == team);
        }

        var rows = times.OrderByDescending(t => t.Date).ThenBy(t => t.Number, StringComparer.Ordinal).Select(t => Row(
            t.Id,
            ("timesheet_number", t.Number),
            ("employee_id", t.EmployeeId),
            ("work_date", t.Date),
            ("regular_hours", t.Regular),
            ("overtime_hours", t.Overtime),
            ("billable_hours", t.Billable),
            ("total_hours", t.Total),
            ("hourly_cost_rate", t.HourlyCost),
            ("total_labor_cost", t.LaborCost)));
        return Source(
            "/hr/timesheets", rows, "timesheet_number", "employee_id", "work_date", "regular_hours", "overtime_hours", "billable_hours", "hourly_cost_rate", "total_labor_cost");
    }

    private async Task<KpiSource> ProductionOrdersAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var rows = (await operations.FinishedOrdersAsync(cancellationToken).ConfigureAwait(false))
            .Where(o => OperationsKpiWidgetCalculator.IsFinishedIn(o, filter))
            .OrderByDescending(o => o.ActualEndDate)
            .ThenBy(o => o.OrderNumber, StringComparer.Ordinal)
            .Select(o => Row(
                o.Id,
                ("order_number", o.OrderNumber),
                ("status", o.Status),
                ("target_quantity", o.TargetQuantity),
                ("completed_quantity", o.CompletedQuantity),
                ("scrapped_quantity", o.ScrappedQuantity),
                ("actual_end_date", o.ActualEndDate)));
        return Source(
            "/manufacturing/production-orders", rows, "order_number", "status", "target_quantity", "completed_quantity", "scrapped_quantity", "actual_end_date");
    }
}
