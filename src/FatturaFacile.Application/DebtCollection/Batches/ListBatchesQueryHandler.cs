// <copyright file="ListBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Handles <see cref="ListBatchesQuery"/>.</summary>
/// <param name="batches">The batches.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBatchesQueryHandler(IRepository<DunningBatch> batches, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBatchesQuery, GridResult<BatchDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BatchDto>> Handle(ListBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BatchDto>> HandleCoreAsync(ListBatchesQuery request, CancellationToken cancellationToken)
    {
        var source = batches.Query().OrderByDescending(b => b.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, BatchGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<BatchDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<BatchDto>([.. page.Items.Select(mapper.Map<BatchDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
