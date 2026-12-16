// <copyright file="ListPackingSessionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="ListPackingSessionsQuery"/>.</summary>
/// <param name="sessions">The packing sessions.</param>
/// <param name="snapshots">The presenter of sessions.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPackingSessionsQueryHandler(IRepository<PackingSession> sessions, PackingSnapshotBuilder snapshots, IGridQuery gridQuery)
    : IRequestHandler<ListPackingSessionsQuery, GridResult<PackingSessionDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PackingSessionDto>> Handle(ListPackingSessionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PackingSession> Narrow(IQueryable<PackingSession> query, ListPackingSessionsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        return Guid.TryParse(request.WaveId, out var waveId) ? query.Where(s => s.PickingWaveId == waveId) : query;
    }

    private async Task<GridResult<PackingSessionDto>> HandleCoreAsync(ListPackingSessionsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(sessions.Query(), request).OrderByDescending(s => s.StartedAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, PackingSessionGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PackingSessionDto>(values);
        }

        var page = result.Page!;
        var rows = await snapshots.HeadsAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PackingSessionDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
