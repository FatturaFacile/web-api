// <copyright file="GetBudgetExecutivePackQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Cells;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Handles <see cref="GetBudgetExecutivePackQuery"/>: one workbook for the board.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="reporter">The variance reporter.</param>
/// <param name="analyzer">The volume and price analyzer.</param>
/// <param name="sender">The sender, for the grid.</param>
/// <param name="rules">The spend rules.</param>
/// <param name="commitments">The commitments.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="dimensions">The dimension names.</param>
/// <param name="translator">The translator.</param>
public sealed class GetBudgetExecutivePackQueryHandler(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    BudgetVarianceReporter reporter,
    BudgetVolumeAnalyzer analyzer,
    ISender sender,
    IRepository<BudgetSpendRule> rules,
    IRepository<BudgetCommitment> commitments,
    IRepository<BudgetOverride> overrides,
    BudgetDimensions dimensions,
    ITranslator translator) : IRequestHandler<GetBudgetExecutivePackQuery, BudgetFileDto>
{
    private static readonly char[] Forbidden = ['\\', '/', '?', '*', '[', ']', ':'];

    /// <inheritdoc/>
    public Task<BudgetFileDto> Handle(GetBudgetExecutivePackQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsRolling(BudgetVersion version) => string.Equals(version.VersionType, BudgetVersionTypes.RollingForecast, StringComparison.Ordinal);

    private static bool IsActual(BudgetLine line) => string.Equals(line.Source, BudgetLineSources.Actual, StringComparison.Ordinal);

    private static IReadOnlyList<object?> Cells(params object?[] values) => values;

    private static decimal Number(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private static object Number(string? value, string empty) => value is null ? empty : Number(value);

    private static string Date(DateTime? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static void Add(XlsxWorkbookWriter workbook, string title, IReadOnlyList<string> header, IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        // A sheet name has at most 31 characters and none of these.
        var clean = string.Concat(title.Split(Forbidden));
        _ = workbook.AddSheet(clean[..Math.Min(clean.Length, 31)], header, rows);
    }

    private static void Summary(XlsxWorkbookWriter workbook, BudgetPackLabels t, BudgetVersion version, BudgetVarianceDto variance)
    {
        var totals = variance.Totals;
        IReadOnlyList<IReadOnlyList<object?>> rows =
        [
            [t["field.version"], version.Name],
            [t["field.fiscal_year"], version.FiscalYear],
            [t["field.type"], t["type." + version.VersionType]],
            [t["field.status"], t["status." + version.Status]],
            [t["field.currency"], version.Currency],
            [t["field.approved_at"], Date(version.ApprovedAt)],
            [t["field.through_period"], BudgetPeriods.Label(version, variance.ThroughPeriod)],
            [t["field.budget"], Number(totals.Budget)],
            [t["field.actual"], Number(totals.Actual)],
            [t["field.variance"], Number(totals.Variance)],
            [t["field.variance_percent"], Number(totals.VariancePercent, string.Empty)],
        ];
        Add(workbook, t["sheet.summary"], [t["field.item"], t["field.value"]], rows);
    }

    private static void AddVariance(XlsxWorkbookWriter workbook, BudgetPackLabels t, string sheet, BudgetVarianceDto report) => Add(
        workbook,
        t["sheet." + sheet],
        [t["field.code"], t["field.name"], t["field.budget"], t["field.actual"], t["field.variance"], t["field.variance_percent"], t["field.traffic_light"]],
        [.. report.Rows.Select(r => Cells(r.Code, r.Label, Number(r.Budget), Number(r.Actual), Number(r.Variance), Number(r.VariancePercent, string.Empty), t["light." + r.TrafficLight]))]);

    private async Task BreakdownAsync(XlsxWorkbookWriter workbook, BudgetPackLabels t, BudgetVersion version, CancellationToken cancellationToken)
    {
        var grid = await sender.Send(new GetBudgetGridQuery(version.Id), cancellationToken).ConfigureAwait(false);
        var rows = grid.Rows.Select(r => Cells(
        [
            r.AccountCode, r.AccountName, r.CostCenterCode, r.ProjectCode,
            .. grid.Slots.Select(s => (object?)(r.Cells.TryGetValue(s.Slot, out var cell) ? Number(cell.Amount) : 0m)),
            Number(r.Total),
        ]));
        Add(
            workbook,
            t["sheet.breakdown"],
            [t["field.account"], t["field.account_name"], t["field.cost_center"], t["field.project"], .. grid.Slots.Select(s => s.Label), t["field.total"]],
            [.. rows]);
    }

    private async Task VersionsAsync(XlsxWorkbookWriter workbook, BudgetPackLabels t, BudgetVersion version, CancellationToken cancellationToken)
    {
        var year = version.FiscalYear;
        var family = (await versions.ListAsync(v => v.FiscalYear == year, cancellationToken).ConfigureAwait(false)).OrderBy(v => v.Id).ToList();
        Guid[] ids = [.. family.Select(v => v.Id)];
        var amounts = await lines.ListAsync(l => ids.Contains(l.VersionId), cancellationToken).ConfigureAwait(false);
        var totals = amounts.GroupBy(l => l.VersionId).ToDictionary(g => g.Key, g => g.Sum(l => l.Amount));
        Add(
            workbook,
            t["sheet.versions"],
            [t["field.version"], t["field.type"], t["field.scenario"], t["field.revision"], t["field.status"], t["field.total"], t["field.approved_at"], t["field.reason"]],
            [.. family.Select(v => Cells(v.Name, t["type." + v.VersionType], v.ScenarioKind is null ? string.Empty : t["scenario." + v.ScenarioKind], v.RevisionNumber, t["status." + v.Status], totals.GetValueOrDefault(v.Id), Date(v.ApprovedAt), v.RevisionReason ?? string.Empty))]);

        var rolling = IsRolling(version)
            ? version
            : family.LastOrDefault(IsRolling);
        var rows = new List<IReadOnlyList<object?>>();
        if (rolling is not null)
        {
            var rollingId = rolling.Id;
            var planned = await lines.ListAsync(l => l.VersionId == rollingId, cancellationToken).ConfigureAwait(false);
            for (var period = 1; period <= BudgetPeriods.Count; period++)
            {
                var actual = planned.Where(l => l.Period == period && IsActual(l)).Sum(l => l.Amount);
                var forecast = planned.Where(l => l.Period == period && !IsActual(l)).Sum(l => l.Amount);
                rows.Add([BudgetPeriods.Label(rolling, period), rolling.Name, actual, forecast, actual + forecast]);
            }
        }

        Add(workbook, t["sheet.rolling"], [t["field.period"], t["field.version"], t["field.actual"], t["field.forecast"], t["field.total"]], rows);
    }

    private async Task SpendControlAsync(XlsxWorkbookWriter workbook, BudgetPackLabels t, BudgetVersion version, CancellationToken cancellationToken)
    {
        var ruleRows = (await rules.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.Priority).ThenBy(r => r.Id).ToList();
        var year = version.FiscalYear;
        var open = (await commitments.ListAsync(c => c.FiscalYear == year && c.Status == BudgetCommitmentStatuses.Open, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.CommitmentDate).ThenBy(c => c.Id).ToList();
        var requests = (await overrides.ListAsync(o => o.FiscalYear == year, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.Id).ToList();
        var accounts = await dimensions.AccountsAsync([.. ruleRows.Select(r => r.AccountId).OfType<Guid>()], cancellationToken).ConfigureAwait(false);
        var centers = await dimensions.CostCentersAsync(
            [.. ruleRows.Select(r => r.CostCenterId).Concat(open.Select(c => c.CostCenterId)).OfType<Guid>()],
            cancellationToken).ConfigureAwait(false);
        string Account(Guid? id) => id is { } key && accounts.TryGetValue(key, out var found) ? found.Code : string.Empty;
        string Center(Guid? id) => id is { } key && centers.TryGetValue(key, out var found) ? found.Code : string.Empty;

        Add(
            workbook,
            t["sheet.rules"],
            [t["field.name"], t["field.mode"], t["field.threshold"], t["field.account"], t["field.cost_center"], t["field.stages"], t["field.active"]],
            [.. ruleRows.Select(r => Cells(r.Name, t["mode." + r.Mode], r.ThresholdPercent, Account(r.AccountId), Center(r.CostCenterId), r.Stages, t[r.IsActive ? "yes" : "no"]))]);
        Add(
            workbook,
            t["sheet.commitments"],
            [t["field.source"], t["field.number"], t["field.date"], t["field.cost_center"], t["field.amount"], t["field.open_amount"]],
            [.. open.Select(c => Cells(t["source." + c.SourceType], c.SourceNumber, Day(c.CommitmentDate), Center(c.CostCenterId), c.Amount, c.OpenAmount))]);
        Add(
            workbook,
            t["sheet.overrides"],
            [t["field.scope"], t["field.number"], t["field.requested"], t["field.approved"], t["field.status"], t["field.reason"], t["field.decision_comment"], t["field.decided_at"], t["field.valid_until"]],
            [.. requests.Select(o => Cells(t["scope." + o.Scope], o.SourceNumber ?? string.Empty, o.RequestedAmount, o.ApprovedAmount is { } approved ? approved : string.Empty, t["override_status." + o.Status], o.Reason, o.DecisionComment ?? string.Empty, Date(o.DecidedAt), o.ValidUntil is { } until ? Day(until) : string.Empty))]);
    }

    private async Task<BudgetFileDto> HandleCoreAsync(GetBudgetExecutivePackQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.VersionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var through = string.IsNullOrEmpty(request.ThroughPeriod) ? BudgetPeriods.Count : int.Parse(request.ThroughPeriod, CultureInfo.InvariantCulture);
        var t = await BudgetPackLabels.LoadAsync(translator, cancellationToken).ConfigureAwait(false);
        var scope = new BudgetVarianceScope();
        var byAccount = await reporter.ReportAsync(version, through, BudgetVarianceGroupings.Account, scope, cancellationToken).ConfigureAwait(false);
        var byCenter = await reporter.ReportAsync(version, through, BudgetVarianceGroupings.CostCenter, scope, cancellationToken).ConfigureAwait(false);
        var volume = await analyzer.DecomposeAsync(version, through, BudgetVarianceGroupings.Account, scope, cancellationToken).ConfigureAwait(false);

        var workbook = new XlsxWorkbookWriter();
        Summary(workbook, t, version, byAccount);
        await BreakdownAsync(workbook, t, version, cancellationToken).ConfigureAwait(false);
        await VersionsAsync(workbook, t, version, cancellationToken).ConfigureAwait(false);
        AddVariance(workbook, t, "variance_account", byAccount);
        AddVariance(workbook, t, "variance_cost_center", byCenter);
        Add(
            workbook,
            t["sheet.volume_price"],
            [t["field.code"], t["field.name"], t["field.budget"], t["field.actual"], t["field.variance"], t["field.volume_variance"], t["field.price_variance"], t["field.decomposable"]],
            [.. volume.Rows.Select(r => Cells(r.Code, r.Label, Number(r.Budget), Number(r.Actual), Number(r.Variance), Number(r.VolumeVariance, string.Empty), Number(r.PriceVariance, string.Empty), t[r.Decomposable ? "yes" : "no"]))]);
        await SpendControlAsync(workbook, t, version, cancellationToken).ConfigureAwait(false);
        var name = string.Create(CultureInfo.InvariantCulture, $"budget-pack-{version.FiscalYear}.xlsx");
        return new BudgetFileDto(workbook.ToArray(), name);
    }
}
