// <copyright file="ListProcessingActivitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="ListProcessingActivitiesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListProcessingActivitiesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    IGridQuery grid,
    IMapper mapper)
    : IRequestHandler<ListProcessingActivitiesQuery, GridResult<ProcessingActivityDto>>
{
    private static readonly GridColumnMap<AssociationProcessingActivity> Columns = new GridColumnMap<AssociationProcessingActivity>()
        .Add("name", x => x.Name)
        .Add("version", x => x.Version)
        .Add("status", x => x.Status)
        .Add("finalized_at", x => x.FinalizedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ProcessingActivityDto>> Handle(ListProcessingActivitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProcessingActivityDto>> HandleCoreAsync(ListProcessingActivitiesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var source = activities.Query();
        if (request.Current)
        {
            source = source.Where(a => a.Status == AssociationProcessingActivity.FinalStatus);
        }

        var result = await grid.ExecuteAsync(
            source.OrderBy(a => a.Name).ThenByDescending(a => a.Version).ThenBy(a => a.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ProcessingActivityDto>);
    }
}
