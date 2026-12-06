// <copyright file="ListRetentionRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Handles <see cref="ListRetentionRunsQuery"/>.
/// </summary>
/// <param name="runs">The run log repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetentionRunsQueryHandler(IRepository<RetentionRunLog> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRetentionRunsQuery, GridResult<RetentionRunLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RetentionRunLogDto>> Handle(ListRetentionRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RetentionRunLogDto>> HandleCoreAsync(ListRetentionRunsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            runs.Query().OrderByDescending(r => r.StartedAt).ThenBy(r => r.Id),
            RetentionRunListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RetentionRunLogDto>);
    }
}
