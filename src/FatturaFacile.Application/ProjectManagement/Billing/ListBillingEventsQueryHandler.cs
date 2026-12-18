// <copyright file="ListBillingEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="ListBillingEventsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="events">The billing events.</param>
/// <param name="gridQuery">The grid runner.</param>
public sealed class ListBillingEventsQueryHandler(ProjectBook projects, IRepository<PrjBillingEvent> events, IGridQuery gridQuery)
    : IRequestHandler<ListBillingEventsQuery, GridResult<BillingEventDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BillingEventDto>> Handle(ListBillingEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BillingEventDto>> HandleCoreAsync(ListBillingEventsQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = events.Query().Where(e => e.ProjectId == project.Id).OrderByDescending(e => e.CreatedAt);
        var result = await gridQuery.ExecuteAsync(query, BillingListing.Events, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(BillingEventDto.From);
    }
}
