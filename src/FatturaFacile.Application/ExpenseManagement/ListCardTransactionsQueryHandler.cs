// <copyright file="ListCardTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListCardTransactionsQuery"/>.</summary>
/// <param name="transactions">The statement lines.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCardTransactionsQueryHandler(IRepository<ExpenseCardTransaction> transactions, ExpenseActors actors, ExpenseCardPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListCardTransactionsQuery, GridResult<ExpenseCardTransactionDto>>
{
    private static ExpenseCardContext EmptyContext { get; } = new(
        new Dictionary<Guid, ExpenseCardAccount>(),
        Enumerable.Empty<ExpenseLine>().ToLookup(l => l.Id),
        new Dictionary<Guid, ExpenseReport>());

    /// <inheritdoc/>
    public Task<GridResult<ExpenseCardTransactionDto>> Handle(ListCardTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExpenseCardTransactionDto>> HandleCoreAsync(ListCardTransactionsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureCardViewerAsync(cancellationToken).ConfigureAwait(false);
        var query = transactions.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        if (request.CardAccountId is { } accountId)
        {
            query = query.Where(x => x.CardAccountId == accountId);
        }

        var ordered = query.OrderByDescending(x => x.TransactionDate).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ExpenseListing.CardTransactions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var context = result.Page is { } page
            ? await presenter.LoadAsync(page.Items, cancellationToken).ConfigureAwait(false)
            : null;
        return context is null ? result.Map(row => ExpenseCardPresenter.Present(row, EmptyContext)) : result.Map(row => ExpenseCardPresenter.Present(row, context));
    }
}
