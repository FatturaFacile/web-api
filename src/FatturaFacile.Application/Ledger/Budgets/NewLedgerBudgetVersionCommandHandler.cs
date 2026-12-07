// <copyright file="NewLedgerBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="NewLedgerBudgetVersionCommand"/>: the copy is a draft of the same fiscal year and name, one version above the
/// highest one that exists, with the notes and the lines of the source.
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="budgets">The budget repository.</param>
/// <param name="lines">The budget line repository.</param>
public sealed class NewLedgerBudgetVersionCommandHandler(LedgerBudgetStore store, IRepository<LedgerBudget> budgets, IRepository<LedgerBudgetLine> lines)
    : IRequestHandler<NewLedgerBudgetVersionCommand, LedgerBudgetDto>
{
    /// <inheritdoc/>
    public Task<LedgerBudgetDto> Handle(NewLedgerBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerBudgetDto> HandleCoreAsync(NewLedgerBudgetVersionCommand command, CancellationToken cancellationToken)
    {
        var source = await store.GetAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var yearId = source.FiscalYearId;
        var name = source.Name;
        var siblings = await budgets.ListAsync(b => b.FiscalYearId == yearId && b.Name == name, cancellationToken).ConfigureAwait(false);
        var copy = new LedgerBudget(source.FiscalYearId, source.Name, siblings.Max(b => b.Version) + 1);
        copy.Annotate(source.Notes);
        await budgets.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        var copies = new List<LedgerBudgetLine>();
        foreach (var line in await store.LinesAsync(source.Id, cancellationToken).ConfigureAwait(false))
        {
            var clone = new LedgerBudgetLine(copy.Id, line.AccountId, line.CostCenterId, line.PeriodNumber, line.Amount);
            await lines.AddAsync(clone, cancellationToken).ConfigureAwait(false);
            copies.Add(clone);
        }

        return LedgerBudgetDto.From(copy, copies);
    }
}
