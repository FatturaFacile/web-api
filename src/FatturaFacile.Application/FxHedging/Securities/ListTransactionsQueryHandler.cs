// <copyright file="ListTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="ListTransactionsQuery"/>.</summary>
/// <param name="holdings">The positions.</param>
/// <param name="transactions">The movements.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTransactionsQueryHandler(
    IRepository<FxSecuritiesHolding> holdings,
    IRepository<FxSecuritiesTransaction> transactions,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListTransactionsQuery, IReadOnlyList<TransactionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TransactionDto>> Handle(ListTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<TransactionDto>> HandleCoreAsync(ListTransactionsQuery request, CancellationToken cancellationToken)
    {
        var holding = await holdings.GetByIdAsync(request.HoldingId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.HoldingNotFound();
        var query = transactions.Query().Where(t => t.HoldingId == holding.Id).OrderByDescending(t => t.TradeDate).ThenByDescending(t => t.CreatedAt);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<TransactionDto>)];
    }
}
