// <copyright file="ListSyncRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>Handles <see cref="ListSyncRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListSyncRunsQueryHandler(IRepository<ExchangeRateSyncRun> runs, IGridQuery gridQuery)
    : IRequestHandler<ListSyncRunsQuery, GridResult<ExchangeRateSyncRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ExchangeRateSyncRunDto>> Handle(ListSyncRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExchangeRateSyncRunDto>> HandleCoreAsync(ListSyncRunsQuery request, CancellationToken cancellationToken)
    {
        var ordered = runs.Query().OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, SyncRunGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(ExchangeRateSyncRunDto.From);
    }
}
