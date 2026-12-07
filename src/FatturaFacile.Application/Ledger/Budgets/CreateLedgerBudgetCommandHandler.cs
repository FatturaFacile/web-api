// <copyright file="CreateLedgerBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="CreateLedgerBudgetCommand"/>: a draft of version 1 without lines.
/// </summary>
/// <param name="budgets">The budget repository.</param>
public sealed class CreateLedgerBudgetCommandHandler(IRepository<LedgerBudget> budgets) : IRequestHandler<CreateLedgerBudgetCommand, LedgerBudgetDto>
{
    /// <inheritdoc/>
    public Task<LedgerBudgetDto> Handle(CreateLedgerBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerBudgetDto> HandleCoreAsync(CreateLedgerBudgetCommand command, CancellationToken cancellationToken)
    {
        var budget = new LedgerBudget(command.FiscalYearId!.Value, command.Name!, LedgerBudget.FirstVersion);
        budget.Annotate(command.Notes);
        await budgets.AddAsync(budget, cancellationToken).ConfigureAwait(false);
        return LedgerBudgetDto.From(budget, lines: null);
    }
}
