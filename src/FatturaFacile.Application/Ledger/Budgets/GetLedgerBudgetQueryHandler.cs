// <copyright file="GetLedgerBudgetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="GetLedgerBudgetQuery"/>.
/// </summary>
/// <param name="store">The budget store.</param>
public sealed class GetLedgerBudgetQueryHandler(LedgerBudgetStore store) : IRequestHandler<GetLedgerBudgetQuery, LedgerBudgetDto>
{
    /// <inheritdoc/>
    public Task<LedgerBudgetDto> Handle(GetLedgerBudgetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerBudgetDto> HandleCoreAsync(GetLedgerBudgetQuery request, CancellationToken cancellationToken)
    {
        var budget = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return LedgerBudgetDto.From(budget, await store.LinesAsync(budget.Id, cancellationToken).ConfigureAwait(false));
    }
}
