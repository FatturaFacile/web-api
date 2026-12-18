// <copyright file="ListEvmSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="ListEvmSnapshotsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="gridQuery">The grid runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEvmSnapshotsQueryHandler(ProjectBook projects, IRepository<PrjEvmSnapshot> snapshots, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListEvmSnapshotsQuery, GridResult<EvmSnapshotDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EvmSnapshotDto>> Handle(ListEvmSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EvmSnapshotDto>> HandleCoreAsync(ListEvmSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = snapshots.Query().Where(s => s.ProjectId == project.Id).OrderByDescending(s => s.SnapshotDate);
        var result = await gridQuery.ExecuteAsync(query, EvmListing.Snapshots, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<EvmSnapshotDto>);
    }
}
