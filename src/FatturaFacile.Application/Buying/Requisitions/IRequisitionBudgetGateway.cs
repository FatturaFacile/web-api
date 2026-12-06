// <copyright file="IRequisitionBudgetGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Checks the amounts of a requisition against the budget of its cost centers (Laravel "BudgetAvailabilityGatewayInterface").
/// </summary>
public interface IRequisitionBudgetGateway
{
    /// <summary>
    /// Checks the availability of the budget.
    /// </summary>
    /// <param name="amountsByCostCenter">The requested amount per cost center ("__UNASSIGNED__" when a line has none).</param>
    /// <param name="currency">The requisition currency.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="excludeRequisitionId">A requisition whose commitment is left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check.</returns>
    public Task<RequisitionBudgetCheck> CheckAsync(IReadOnlyDictionary<string, decimal> amountsByCostCenter, string currency, int fiscalYear, Guid? excludeRequisitionId, CancellationToken cancellationToken);
}
