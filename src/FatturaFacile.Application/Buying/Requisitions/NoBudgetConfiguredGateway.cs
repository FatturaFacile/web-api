// <copyright file="NoBudgetConfiguredGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The default <see cref="IRequisitionBudgetGateway"/>: budgeting, controlling and the general ledger are not ported, so no
/// cost center has a budget and no requisition is ever over budget (Laravel behaves the same when no budget exists).
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class NoBudgetConfiguredGateway(IDateTimeProvider clock) : IRequisitionBudgetGateway
{
    /// <inheritdoc/>
    public Task<RequisitionBudgetCheck> CheckAsync(IReadOnlyDictionary<string, decimal> amountsByCostCenter, string currency, int fiscalYear, Guid? excludeRequisitionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(amountsByCostCenter);
        var requested = amountsByCostCenter.Values.Sum();
        return Task.FromResult(new RequisitionBudgetCheck(
            currency,
            fiscalYear,
            RequisitionBudgetCheck.Warning,
            0m,
            0m,
            0m,
            0m,
            requested,
            -requested,
            IsOverBudget: false,
            0m,
            HasConfiguredBudget: false,
            clock.UtcNow));
    }
}
