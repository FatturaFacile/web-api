// <copyright file="SetLedgerBudgetLinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="SetLedgerBudgetLinesCommand"/>: the old lines are removed and the new ones added, in the order they were sent. An
/// approved budget is locked (422).
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="lines">The budget line repository.</param>
public sealed class SetLedgerBudgetLinesCommandHandler(LedgerBudgetStore store, IRepository<LedgerBudgetLine> lines)
    : IRequestHandler<SetLedgerBudgetLinesCommand, LedgerBudgetDto>
{
    /// <inheritdoc/>
    public Task<LedgerBudgetDto> Handle(SetLedgerBudgetLinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerBudgetDto> HandleCoreAsync(SetLedgerBudgetLinesCommand command, CancellationToken cancellationToken)
    {
        var budget = await store.GetAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (budget.IsApproved)
        {
            throw BudgetErrors.Locked();
        }

        foreach (var old in await store.LinesAsync(budget.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(old);
        }

        var created = new List<LedgerBudgetLine>();
        foreach (var input in command.Lines ?? [])
        {
            var line = new LedgerBudgetLine(budget.Id, input.AccountId!.Value, input.CostCenterId, input.PeriodNumber!.Value, input.Amount!.Value);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            created.Add(line);
        }

        return LedgerBudgetDto.From(budget, [.. created.OrderBy(l => l.PeriodNumber).ThenBy(l => l.AccountId).ThenBy(l => l.CostCenterId)]);
    }
}
