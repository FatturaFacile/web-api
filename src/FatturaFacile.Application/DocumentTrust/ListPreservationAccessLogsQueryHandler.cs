// <copyright file="ListPreservationAccessLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListPreservationAccessLogsQuery"/>.</summary>
/// <param name="logs">The access log.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPreservationAccessLogsQueryHandler(IRepository<PreservationAccessLog> logs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPreservationAccessLogsQuery, GridResult<PreservationAccessLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationAccessLogDto>> Handle(ListPreservationAccessLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationAccessLogDto>> HandleCoreAsync(ListPreservationAccessLogsQuery request, CancellationToken cancellationToken)
    {
        var query = logs.Query();
        if (request.PackageId is { } packageId)
        {
            query = query.Where(l => l.PackageId == packageId);
        }

        if (request.Action is { } action)
        {
            query = query.Where(l => l.Action == action);
        }

        var ordered = query.OrderByDescending(l => l.CreatedAt).ThenBy(l => l.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.AccessLogs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PreservationAccessLogDto>);
    }
}
