// <copyright file="RequisitionBudgetAllocations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Finds the budget of a cost center in the priority order of Laravel "Mod019BudgetAvailabilityAdapter": the budgeting
/// version, else the controlling annual plan, else the approved general ledger budget. The annual budget of the HR cost
/// centers, the last Laravel source, does not exist in this model.
/// </summary>
/// <param name="versions">The budgeting versions.</param>
/// <param name="versionLines">The budgeting lines.</param>
/// <param name="plans">The controlling plans.</param>
/// <param name="planLines">The controlling plan lines.</param>
/// <param name="ledgerBudgets">The general ledger budgets.</param>
/// <param name="ledgerLines">The general ledger budget lines.</param>
/// <param name="fiscalYears">The fiscal years.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The tenant of the request.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per budget table.")]
public sealed class RequisitionBudgetAllocations(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> versionLines,
    IRepository<ControllingBudgetPlan> plans,
    IRepository<ControllingBudgetLine> planLines,
    IRepository<LedgerBudget> ledgerBudgets,
    IRepository<LedgerBudgetLine> ledgerLines,
    IRepository<FiscalYear> fiscalYears,
    IRepository<LedgerAccount> accounts,
    IRepository<Tenant> companies,
    ITenantProvider tenants)
{
    private const string Revenue = "revenue";

    private const string AnnualBudgetPlan = "annual_budget";

    private const string Locked = "locked";

    private const string Approved = "approved";

    /// <summary>
    /// Resolves the budget of a cost center.
    /// </summary>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="fallbackCurrency">The currency used when no budget names one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation.</returns>
    public async Task<BudgetAllocation> ResolveAsync(Guid costCenterId, int fiscalYear, string fallbackCurrency, CancellationToken cancellationToken) =>
        await FromBudgetingAsync(costCenterId, fiscalYear, fallbackCurrency, cancellationToken).ConfigureAwait(false)
            ?? await FromControllingAsync(costCenterId, fiscalYear, fallbackCurrency, cancellationToken).ConfigureAwait(false)
            ?? await FromLedgerAsync(costCenterId, fiscalYear, fallbackCurrency, cancellationToken).ConfigureAwait(false)
            ?? new BudgetAllocation(HasBudget: false, 0m, fallbackCurrency, BudgetAllocation.None);

    private static string CurrencyOr(string? currency, string fallback) =>
        string.IsNullOrWhiteSpace(currency) ? fallback : currency.Trim().ToUpperInvariant();

    private async Task<HashSet<Guid>> RevenueAccountsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var rows = await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(a => string.Equals(a.AccountType, Revenue, StringComparison.Ordinal) || string.Equals(a.AccountClass, Revenue, StringComparison.Ordinal)).Select(a => a.Id)];
    }

    private async Task<BudgetAllocation?> FromBudgetingAsync(Guid costCenterId, int fiscalYear, string fallback, CancellationToken cancellationToken)
    {
        var candidates = await versions.ListAsync(
            v => v.FiscalYear == fiscalYear && v.VersionType == BudgetVersionTypes.Budget && (v.Status == BudgetVersionStatuses.Locked || v.Status == BudgetVersionStatuses.Approved),
            cancellationToken).ConfigureAwait(false);
        var version = candidates
            .OrderBy(v => string.Equals(v.Status, BudgetVersionStatuses.Locked, StringComparison.Ordinal) ? 0 : 1)
            .ThenByDescending(v => v.ApprovedAt)
            .ThenByDescending(v => v.CreatedAt)
            .FirstOrDefault();
        if (version is null)
        {
            return null;
        }

        var versionId = version.Id;
        var rows = await versionLines.ListAsync(l => l.VersionId == versionId && l.CostCenterId == costCenterId, cancellationToken).ConfigureAwait(false);
        var revenue = await RevenueAccountsAsync([.. rows.Select(l => l.AccountId).Distinct()], cancellationToken).ConfigureAwait(false);
        var spending = rows.Where(l => !revenue.Contains(l.AccountId)).ToList();
        return spending.Count == 0
            ? null
            : new BudgetAllocation(HasBudget: true, spending.Sum(l => l.Amount), CurrencyOr(version.Currency, fallback), BudgetAllocation.Budgeting);
    }

    private async Task<BudgetAllocation?> FromControllingAsync(Guid costCenterId, int fiscalYear, string fallback, CancellationToken cancellationToken)
    {
        var candidates = await plans.ListAsync(
            p => p.FiscalYear == fiscalYear && p.PlanType == AnnualBudgetPlan && (p.Status == Locked || p.Status == Approved),
            cancellationToken).ConfigureAwait(false);
        var plan = candidates
            .OrderBy(p => string.Equals(p.Status, Locked, StringComparison.Ordinal) ? 0 : 1)
            .ThenByDescending(p => p.VersionNumber)
            .ThenByDescending(p => p.CreatedAt)
            .FirstOrDefault();
        if (plan is null)
        {
            return null;
        }

        var planId = plan.Id;
        var rows = await planLines.ListAsync(l => l.PlanId == planId && l.CostCenterId == costCenterId && l.NatureType != Revenue, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0
            ? null
            : new BudgetAllocation(HasBudget: true, rows.Sum(l => l.AnnualTotal), CurrencyOr(plan.CurrencyCode, fallback), BudgetAllocation.Controlling);
    }

    private async Task<BudgetAllocation?> FromLedgerAsync(Guid costCenterId, int fiscalYear, string fallback, CancellationToken cancellationToken)
    {
        var first = new DateOnly(fiscalYear, 1, 1);
        var last = new DateOnly(fiscalYear, 12, 31);
        var years = await fiscalYears.ListAsync(y => y.StartDate <= last && y.EndDate >= first, cancellationToken).ConfigureAwait(false);
        var yearIds = years.Select(y => y.Id).ToHashSet();
        var approved = await ledgerBudgets.ListAsync(b => b.Status == BudgetStatuses.Approved, cancellationToken).ConfigureAwait(false);
        var budget = approved
            .Where(b => yearIds.Contains(b.FiscalYearId))
            .OrderByDescending(b => b.Version)
            .ThenByDescending(b => b.ApprovedAt)
            .FirstOrDefault();
        if (budget is null)
        {
            return null;
        }

        var budgetId = budget.Id;
        var rows = await ledgerLines.ListAsync(l => l.BudgetId == budgetId && l.CostCenterId == costCenterId, cancellationToken).ConfigureAwait(false);
        var revenue = await RevenueAccountsAsync([.. rows.Select(l => l.AccountId).Distinct()], cancellationToken).ConfigureAwait(false);
        var spending = rows.Where(l => !revenue.Contains(l.AccountId)).ToList();
        if (spending.Count == 0)
        {
            return null;
        }

        var company = tenants.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return new BudgetAllocation(HasBudget: true, spending.Sum(l => l.Amount), CurrencyOr(company?.DefaultCurrency, fallback), BudgetAllocation.GeneralLedger);
    }
}
