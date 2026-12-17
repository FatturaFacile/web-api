// <copyright file="BudgetAvailabilityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Available budget = budget - (actual costs + open commitments) over the fiscal year of a date, on the governing budget.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="commitments">The commitments.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="dimensions">The dimensions.</param>
/// <param name="actuals">The actuals.</param>
public sealed class BudgetAvailabilityCalculator(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    IRepository<BudgetCommitment> commitments,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    BudgetDimensions dimensions,
    BudgetActuals actuals)
{
    private static readonly string[] GoverningTypes = [BudgetVersionTypes.Budget, BudgetVersionTypes.Revised];
    private static readonly string[] GoverningStatuses = [BudgetVersionStatuses.Approved, BudgetVersionStatuses.Locked];

    /// <summary>Finds the budget that governs a date: the latest approved revision, else the approved original budget.</summary>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The version, or null.</returns>
    public async Task<BudgetVersion?> GoverningAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var earliest = date.AddMonths(-BudgetPeriods.Count);
        var candidates = await versions.ListAsync(v => v.YearStart <= date && v.YearStart > earliest, cancellationToken).ConfigureAwait(false);
        return candidates
            .Where(Governs)
            .OrderByDescending(v => string.Equals(v.VersionType, BudgetVersionTypes.Revised, StringComparison.Ordinal))
            .ThenByDescending(v => v.RevisionNumber)
            .ThenByDescending(v => v.ApprovedAt)
            .FirstOrDefault();
    }

    /// <summary>Gets the currency of the governing budget, else the one of the company.</summary>
    /// <param name="version">The governing version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The currency.</returns>
    public async Task<string> CurrencyAsync(BudgetVersion? version, CancellationToken cancellationToken)
    {
        if (version is not null)
        {
            return version.Currency;
        }

        var company = tenants.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return company?.DefaultCurrency ?? "EUR";
    }

    /// <summary>Computes the availability of the scope of a request; the document of the request is not counted twice.</summary>
    /// <param name="request">The request (its stage is ignored).</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The availability.</returns>
    public Task<SpendAvailability> ForAsync(SpendRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ForCoreAsync(request, cancellationToken);
    }

    private static bool Matches(SpendRequest request, Guid? accountId, Guid? costCenterId, Guid? projectId) =>
        Includes(request.AccountId, accountId) && Includes(request.CostCenterId, costCenterId) && Includes(request.ProjectId, projectId);

    private static bool Includes(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;

    private static bool Governs(BudgetVersion version) =>
        GoverningTypes.Contains(version.VersionType, StringComparer.Ordinal) && GoverningStatuses.Contains(version.Status, StringComparer.Ordinal);

    private async Task<SpendAvailability> ForCoreAsync(SpendRequest request, CancellationToken cancellationToken)
    {
        var version = await GoverningAsync(request.Date, cancellationToken).ConfigureAwait(false);
        var currency = await CurrencyAsync(version, cancellationToken).ConfigureAwait(false);
        var year = version?.FiscalYear ?? request.Date.Year;
        var committed = await CommittedAsync(year, request, cancellationToken).ConfigureAwait(false);
        if (version is null)
        {
            return new SpendAvailability(VersionId: null, year, HasBudget: false, currency, Budget: 0m, Actual: 0m, committed);
        }

        var versionId = version.Id;
        var scope = (await lines.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false))
            .Where(l => Matches(request, l.AccountId, l.CostCenterId, l.ProjectId))
            .ToList();
        var accounts = await dimensions.AccountsAsync([.. scope.Select(l => l.AccountId)], cancellationToken).ConfigureAwait(false);
        var spending = accounts.Where(a => !a.Value.IsRevenue).Select(a => a.Key).ToHashSet();
        var budget = scope.Where(l => spending.Contains(l.AccountId)).Sum(l => l.Amount);
        var actual = 0m;
        if (spending.Count > 0)
        {
            var rows = await actuals.MonthlyAsync(BudgetPeriods.FirstMonth(version), BudgetPeriods.PeriodEnd(version, BudgetPeriods.Count), cancellationToken).ConfigureAwait(false);
            actual = rows.Where(r => spending.Contains(r.Key.AccountId) && Matches(request, r.Key.AccountId, r.Key.CostCenterId, r.Key.ProjectId)).Sum(r => r.Amount);
        }

        return new SpendAvailability(version.Id, version.FiscalYear, scope.Count > 0, currency, budget, actual, committed);
    }

    private async Task<decimal> CommittedAsync(int year, SpendRequest request, CancellationToken cancellationToken)
    {
        var open = await commitments.ListAsync(c => c.FiscalYear == year && c.Status == BudgetCommitmentStatuses.Open, cancellationToken).ConfigureAwait(false);
        var total = open
            .Where(c => Matches(request, c.AccountId, c.CostCenterId, c.ProjectId) && !(string.Equals(c.SourceType, request.SourceType, StringComparison.Ordinal) && c.SourceId == request.SourceId))
            .Sum(c => c.OpenAmount);

        // An order that comes from a requisition replaces the requisition commitment up to its own amount.
        if (request.ReplacesRequisitionId is { } requisition)
        {
            var credit = open.Where(c => string.Equals(c.SourceType, BudgetSourceTypes.Requisition, StringComparison.Ordinal) && c.SourceId == requisition).Sum(c => c.OpenAmount);
            total = Math.Max(0m, total - Math.Min(credit, request.Amount));
        }

        return total;
    }
}
