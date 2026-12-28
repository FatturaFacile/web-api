// <copyright file="ListRetailSyncConflictsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListRetailSyncConflictsQuery"/>.</summary>
/// <param name="conflicts">The conflicts.</param>
/// <param name="gridQuery">The grid execution.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetailSyncConflictsQueryHandler(IRepository<RetailSyncConflict> conflicts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRetailSyncConflictsQuery, GridResult<RetailSyncConflictDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RetailSyncConflictDto>> Handle(ListRetailSyncConflictsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RetailSyncConflictDto>> HandleCoreAsync(ListRetailSyncConflictsQuery request, CancellationToken cancellationToken)
    {
        var ordered = conflicts.Query().OrderBy(c => c.ResolvedAt != null).ThenByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RetailSyncConflictListings.Conflicts, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RetailSyncConflictDto>);
    }
}
