// <copyright file="ApproveLedgerBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="ApproveLedgerBudgetCommand"/>: the signed-in user approves at the current instant.
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="budgets">The budget repository.</param>
/// <param name="actor">The signed-in user and the clock.</param>
public sealed class ApproveLedgerBudgetCommandHandler(LedgerBudgetStore store, IRepository<LedgerBudget> budgets, ClosingActor actor)
    : IRequestHandler<ApproveLedgerBudgetCommand, LedgerBudgetDto>
{
    /// <inheritdoc/>
    public Task<LedgerBudgetDto> Handle(ApproveLedgerBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerBudgetDto> HandleCoreAsync(ApproveLedgerBudgetCommand command, CancellationToken cancellationToken)
    {
        var budget = await store.GetAsync(command.Id, cancellationToken).ConfigureAwait(false);
        budget.Approve(actor.UtcNow, actor.Id);
        budgets.Update(budget);
        return LedgerBudgetDto.From(budget, lines: null);
    }
}
