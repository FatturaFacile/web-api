// <copyright file="GetBudgetDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>Handles <see cref="GetBudgetDashboardQuery"/>: the version asked for, else the latest approved budget, else the latest one.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="reporter">The variance reporter.</param>
/// <param name="clock">The clock.</param>
public sealed class GetBudgetDashboardQueryHandler(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    IRepository<BudgetDriver> drivers,
    BudgetVarianceReporter reporter,
    TimeProvider clock) : IRequestHandler<GetBudgetDashboardQuery, BudgetDashboardDto>
{
    private const int TopOverrunCount = 5;

    /// <inheritdoc/>
    public Task<BudgetDashboardDto> Handle(GetBudgetDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BudgetVersion? Select(IReadOnlyList<BudgetVersion> all, string? wanted)
    {
        if (!string.IsNullOrEmpty(wanted))
        {
            var id = Guid.Parse(wanted, CultureInfo.InvariantCulture);
            return all.FirstOrDefault(v => v.Id == id) ?? throw BudgetErrors.DashboardVersionUnknown();
        }

        return all.FirstOrDefault(Governs)
            ?? (all.Count > 0 ? all[0] : null);
    }

    private static bool Governs(BudgetVersion version) =>
        string.Equals(version.VersionType, BudgetVersionTypes.Budget, StringComparison.Ordinal)
        && (Is(version, BudgetVersionStatuses.Approved) || Is(version, BudgetVersionStatuses.Locked));

    private static bool Is(BudgetVersion version, string status) => string.Equals(version.Status, status, StringComparison.Ordinal);

    private static BudgetDashboardDto Overview(IReadOnlyList<BudgetVersion> all) => new()
    {
        Versions = new BudgetDashboardVersionsDto(
            all.Count,
            BudgetVersionStatuses.All.ToDictionary(s => s, s => all.Count(v => Is(v, s)), StringComparer.Ordinal),
            BudgetVersionTypes.All.ToDictionary(t => t, t => all.Count(v => string.Equals(v.VersionType, t, StringComparison.Ordinal)), StringComparer.Ordinal)),
        PendingApproval =
        [
            .. all.Where(v => Is(v, BudgetVersionStatuses.Submitted)).Select(v => new BudgetPendingApprovalDto(v.Id, v.Name, v.FiscalYear, v.SubmittedAt)),
        ],
    };

    private static List<BudgetDashboardPointDto> Series(BudgetVersion version, IReadOnlyList<BudgetLine> budget, BudgetVarianceDto byPeriod, int through)
    {
        var actuals = byPeriod.Rows.ToDictionary(r => r.Key, r => decimal.Parse(r.Actual, CultureInfo.InvariantCulture), StringComparer.Ordinal);
        var series = new List<BudgetDashboardPointDto>(BudgetPeriods.Count);
        var cumulativeBudget = 0m;
        var cumulativeActual = 0m;
        for (var period = 1; period <= BudgetPeriods.Count; period++)
        {
            var planned = budget.Where(l => l.Period == period).Sum(l => l.Amount);
            decimal? actual = period <= through ? actuals.GetValueOrDefault(period.ToString(CultureInfo.InvariantCulture)) : null;
            cumulativeBudget += planned;
            cumulativeActual += actual ?? 0m;
            series.Add(new BudgetDashboardPointDto(
                period,
                BudgetPeriods.Label(version, period),
                BudgetNumbers.Amount(planned),
                actual is { } value ? BudgetNumbers.Amount(value) : null,
                BudgetNumbers.Amount(cumulativeBudget),
                actual is null ? null : BudgetNumbers.Amount(cumulativeActual)));
        }

        return series;
    }

    private async Task<BudgetDashboardDto> HandleCoreAsync(GetBudgetDashboardQuery request, CancellationToken cancellationToken)
    {
        var all = (await versions.ListAsync(_ => true, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(v => v.FiscalYear).ThenByDescending(v => v.Id).ToList();
        var overview = Overview(all);
        var selected = Select(all, request.VersionId);
        if (selected is null)
        {
            return overview;
        }

        var through = string.IsNullOrEmpty(request.ThroughPeriod)
            ? BudgetPeriods.CurrentPeriod(selected, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            : int.Parse(request.ThroughPeriod, CultureInfo.InvariantCulture);
        var versionId = selected.Id;
        var budget = await lines.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false);
        var annual = budget.Sum(l => l.Amount);
        var result = overview with
        {
            SelectedVersion = new BudgetSelectedVersionDto(selected.Id, selected.Name, selected.FiscalYear, selected.Status, selected.VersionType, selected.Currency),
            DriversCount = (await drivers.ListAsync(d => d.VersionId == versionId, cancellationToken).ConfigureAwait(false)).Count,
        };
        if (through == 0)
        {
            var zero = BudgetNumbers.Amount(0m);
            return result with { Totals = new BudgetDashboardTotalsDto(BudgetNumbers.Amount(annual), zero, zero, zero, VariancePercent: null, "0.0") };
        }

        var scope = new BudgetVarianceScope();
        var byPeriod = await reporter.ReportAsync(selected, through, BudgetVarianceGroupings.Period, scope, cancellationToken).ConfigureAwait(false);
        var byAccount = await reporter.ReportAsync(selected, through, BudgetVarianceGroupings.Account, scope, cancellationToken).ConfigureAwait(false);
        var actual = decimal.Parse(byAccount.Totals.Actual, CultureInfo.InvariantCulture);
        return result with
        {
            ThroughPeriod = through,
            Totals = new BudgetDashboardTotalsDto(
                BudgetNumbers.Amount(annual),
                byAccount.Totals.Budget,
                byAccount.Totals.Actual,
                byAccount.Totals.Variance,
                byAccount.Totals.VariancePercent,
                BudgetVarianceMath.Percent(actual, annual) ?? "0.0"),
            Series = Series(selected, budget, byPeriod, through),
            TopOverruns =
            [
                .. byAccount.Rows.Where(r => !r.IsFavorable).OrderByDescending(r => Math.Abs(decimal.Parse(r.Variance, CultureInfo.InvariantCulture))).Take(TopOverrunCount),
            ],
        };
    }
}
