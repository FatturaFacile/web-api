// <copyright file="BudgetPreviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="BudgetPreviewQuery"/> (Laravel "CheckPurchaseRequisitionBudgetHandler"): every amount needs a cost center
/// (the header one or the one of the line).
/// </summary>
/// <param name="budget">The budget gateway.</param>
/// <param name="clock">The clock.</param>
public sealed class BudgetPreviewQueryHandler(IRequisitionBudgetGateway budget, IDateTimeProvider clock)
    : IRequestHandler<BudgetPreviewQuery, RequisitionBudgetCheck>
{
    /// <summary>
    /// The code of the refusal of a line without a cost center.
    /// </summary>
    public const string CostCenterRequiredCode = "requisition_cost_center_required";

    /// <inheritdoc/>
    public Task<RequisitionBudgetCheck> Handle(BudgetPreviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var amounts = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in request.Lines.Value!)
        {
            var costCenter = line.CostCenterId ?? request.CostCenterId.Value ?? throw new BusinessRuleViolationException(CostCenterRequiredCode, "Every line needs a cost center, on the line or on the requisition.");
            var key = costCenter.ToString();
            amounts[key] = amounts.GetValueOrDefault(key) + Math.Round(line.Quantity!.Value * line.EstimatedUnitPrice!.Value, 2, MidpointRounding.AwayFromZero);
        }

        return budget.CheckAsync(amounts, request.Currency.Value ?? "EUR", request.FiscalYear.Value ?? clock.UtcNow.Year, request.ExcludeRequisitionId.Value, cancellationToken);
    }
}
