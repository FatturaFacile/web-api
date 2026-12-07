// <copyright file="ListIntragroupTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListIntragroupTransactionsQuery"/>: the transactions of the group, the latest date first.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="transactions">The transaction repository.</param>
public sealed class ListIntragroupTransactionsQueryHandler(ConsolidationGroupStore groups, IRepository<IntragroupTransaction> transactions)
    : IRequestHandler<ListIntragroupTransactionsQuery, IReadOnlyList<IntragroupTransactionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<IntragroupTransactionDto>> Handle(ListIntragroupTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntragroupTransactionDto>> HandleCoreAsync(ListIntragroupTransactionsQuery query, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(query.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await transactions.ListAsync(t => t.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(t => t.TransactionDate).ThenBy(t => t.Id).Select(IntragroupTransactionDto.From)];
    }
}
