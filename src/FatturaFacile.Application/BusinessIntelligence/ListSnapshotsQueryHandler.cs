// <copyright file="ListSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="ListSnapshotsQuery"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="resources">The sources.</param>
/// <param name="access">The access rules.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSnapshotsQueryHandler(
    IRepository<BiSnapshot> snapshots,
    BiResources resources,
    BiAccess access,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListSnapshotsQuery, GridResult<SnapshotDto>>
{
    private static readonly GridColumnMap<BiSnapshot> Columns = new GridColumnMap<BiSnapshot>()
        .Add("taken_on", s => s.TakenOn)
        .Add("trigger", s => s.Trigger)
        .Add("status", s => s.Status);

    /// <inheritdoc/>
    public Task<GridResult<SnapshotDto>> Handle(ListSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SnapshotDto>> HandleCoreAsync(ListSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var (type, id) = (request.SourceType!, request.SourceId!.Value);
        var resource = await resources.GetAsync(type, id, cancellationToken).ConfigureAwait(false);
        _ = await access.RequireViewAsync(resource, type, cancellationToken).ConfigureAwait(false);
        var ordered = snapshots.Query()
            .Where(s => s.SourceType == type && s.SourceId == id)
            .OrderByDescending(s => s.TakenOn)
            .ThenByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(s => mapper.Map<SnapshotDto>(s) with { Payload = null });
    }
}
