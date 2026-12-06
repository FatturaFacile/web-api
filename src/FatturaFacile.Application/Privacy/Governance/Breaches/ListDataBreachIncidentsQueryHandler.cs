// <copyright file="ListDataBreachIncidentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Handles <see cref="ListDataBreachIncidentsQuery"/>.
/// </summary>
/// <param name="incidents">The incident repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDataBreachIncidentsQueryHandler(IRepository<DataBreachIncident> incidents, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDataBreachIncidentsQuery, GridResult<DataBreachIncidentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DataBreachIncidentDto>> Handle(ListDataBreachIncidentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DataBreachIncidentDto>> HandleCoreAsync(ListDataBreachIncidentsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            incidents.Query().OrderByDescending(i => i.DetectedAt).ThenBy(i => i.Id),
            BreachListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DataBreachIncidentDto>);
    }
}
