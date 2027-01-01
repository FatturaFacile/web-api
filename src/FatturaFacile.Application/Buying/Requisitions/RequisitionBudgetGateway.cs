// <copyright file="RequisitionBudgetGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The <see cref="IRequisitionBudgetGateway"/> over the ported budget data (Laravel "Mod019BudgetAvailabilityAdapter"): per
/// cost center, budget less actual costs and open commitments; the policy of the procurement settings decides whether an
/// overrun warns or blocks.
/// </summary>
/// <param name="allocations">The budgets.</param>
/// <param name="consumption">The costs and commitments.</param>
/// <param name="settings">The procurement settings.</param>
/// <param name="costCenters">The ledger cost centers.</param>
/// <param name="controllingCenters">The controlling cost centers.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="clock">The clock.</param>
public sealed class RequisitionBudgetGateway(
    RequisitionBudgetAllocations allocations,
    RequisitionBudgetConsumption consumption,
    ProcurementSettingsService settings,
    IRepository<CostCenter> costCenters,
    IRepository<ControllingCostCenter> controllingCenters,
    ExchangeRateResolver rates,
    IDateTimeProvider clock) : IRequisitionBudgetGateway
{
    private const string DefaultCurrency = "EUR";

    private const string UnassignedName = "Unassigned";

    /// <inheritdoc/>
    public Task<RequisitionBudgetCheck> CheckAsync(IReadOnlyDictionary<string, decimal> amountsByCostCenter, string currency, int fiscalYear, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(amountsByCostCenter);
        return CheckCoreAsync(amountsByCostCenter, currency, fiscalYear, excludeRequisitionId, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<RequisitionBudgetCheck> CheckCoreAsync(IReadOnlyDictionary<string, decimal> amountsByCostCenter, string currency, int fiscalYear, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        var requisitionCurrency = string.IsNullOrWhiteSpace(currency) ? DefaultCurrency : currency.Trim().ToUpperInvariant();
        var policy = (await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false)).BudgetEnforcementPolicy;
        var checks = new List<CostCenterBudgetCheck>();
        var allocated = 0m;
        var actual = 0m;
        var committed = 0m;
        var residual = 0m;
        var requested = 0m;
        var projected = 0m;
        var overage = 0m;
        foreach (var (key, amount) in amountsByCostCenter)
        {
            var check = await EvaluateAsync(key, Round(amount), requisitionCurrency, fiscalYear, excludeRequisitionId, cancellationToken).ConfigureAwait(false);
            checks.Add(check);

            // The totals are stated in the currency of the requisition.
            var rate = await rates.ResolveAsync(check.BudgetCurrency, requisitionCurrency, cancellationToken).ConfigureAwait(false);
            allocated += Round(check.AllocatedBudget * rate);
            actual += Round(check.ActualSpent * rate);
            committed += Round(check.CommittedAmount * rate);
            residual += Round(check.ResidualAvailable * rate);
            requested += check.RequestedAmountOriginal;
            projected += Round(check.ProjectedResidual * rate);
            overage += Round(check.OverageAmount * rate);
        }

        return new RequisitionBudgetCheck(
            requisitionCurrency,
            fiscalYear,
            policy,
            allocated,
            actual,
            committed,
            residual,
            requested,
            projected,
            checks.Exists(c => c.IsOverBudget),
            overage,
            checks.Exists(c => c.HasConfiguredBudget),
            clock.UtcNow,
            checks);
    }

    private async Task<CostCenterBudgetCheck> EvaluateAsync(string key, decimal requested, string currency, int fiscalYear, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(key, out var costCenterId))
        {
            return new CostCenterBudgetCheck(key, CostCenterCode: null, UnassignedName, currency, currency, 1m, fiscalYear, HasConfiguredBudget: false, 0m, 0m, 0m, 0m, requested, requested, -requested, IsOverBudget: false, 0m, BudgetAllocation.None);
        }

        var (code, name) = await DescribeAsync(costCenterId, cancellationToken).ConfigureAwait(false);
        var budget = await allocations.ResolveAsync(costCenterId, fiscalYear, currency, cancellationToken).ConfigureAwait(false);
        var rate = await rates.ResolveAsync(currency, budget.Currency, cancellationToken).ConfigureAwait(false);
        var converted = Round(requested * rate);
        var actual = await consumption.ActualAsync(costCenterId, fiscalYear, budget.Source, cancellationToken).ConfigureAwait(false);
        var committed = await consumption.CommittedAsync(costCenterId, fiscalYear, budget.Currency, excludeRequisitionId, cancellationToken).ConfigureAwait(false);
        var residual = budget.Allocated - actual - committed;
        var projected = residual - converted;
        var over = budget.HasBudget && projected < 0m;
        return new CostCenterBudgetCheck(key, code, name, budget.Currency, currency, rate, fiscalYear, budget.HasBudget, budget.Allocated, actual, committed, residual, requested, converted, projected, over, over ? -projected : 0m, budget.Source);
    }

    private async Task<(string? Code, string? Name)> DescribeAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await costCenters.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } ledger)
        {
            return (ledger.Code, ledger.Name);
        }

        var controlling = await controllingCenters.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return (controlling?.Code, controlling?.Name);
    }
}
