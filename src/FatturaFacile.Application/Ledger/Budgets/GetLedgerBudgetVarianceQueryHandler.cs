// <copyright file="GetLedgerBudgetVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="GetLedgerBudgetVarianceQuery"/>.
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="variance">The variance service.</param>
public sealed class GetLedgerBudgetVarianceQueryHandler(LedgerBudgetStore store, BudgetVarianceService variance)
    : IRequestHandler<GetLedgerBudgetVarianceQuery, BudgetVarianceDto>
{
    /// <inheritdoc/>
    public Task<BudgetVarianceDto> Handle(GetLedgerBudgetVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVarianceDto> HandleCoreAsync(GetLedgerBudgetVarianceQuery query, CancellationToken cancellationToken)
    {
        var budget = await store.GetAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var from = Math.Max(LedgerBudgetLine.FirstPeriod, query.PeriodFrom ?? LedgerBudgetLine.FirstPeriod);
        var to = Math.Min(LedgerBudgetLine.LastPeriod, query.PeriodTo ?? LedgerBudgetLine.LastPeriod);
        return await variance.BuildAsync(budget, from, to, query.CostCenterId, cancellationToken).ConfigureAwait(false);
    }
}
