// <copyright file="ListFinancialSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="ListFinancialSnapshotsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="gridQuery">The grid runner.</param>
public sealed class ListFinancialSnapshotsQueryHandler(ProjectBook projects, IRepository<PrjFinancialSnapshot> snapshots, IGridQuery gridQuery)
    : IRequestHandler<ListFinancialSnapshotsQuery, GridResult<FinancialSnapshotDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<FinancialSnapshotDto>> Handle(ListFinancialSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FinancialSnapshotDto>> HandleCoreAsync(ListFinancialSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = snapshots.Query().Where(s => s.ProjectId == project.Id && s.WbsNodeId == null).OrderByDescending(s => s.SnapshotDate);
        var result = await gridQuery.ExecuteAsync(query, FinancialListing.Snapshots, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(FinancialSnapshotDto.From);
    }
}
