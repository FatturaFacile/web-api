// <copyright file="ListTimeEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="ListTimeEventsQuery"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="views">The views.</param>
public sealed class ListTimeEventsQueryHandler(TimeActors actors, TimeViews views) : IRequestHandler<ListTimeEventsQuery, GridResult<ClockEventDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ClockEventDto>> Handle(ListTimeEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ClockEventDto>> HandleCoreAsync(ListTimeEventsQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        return await views.EventsAsync(employeeId, request.From, request.To, request.IncludeDeleted, request.Grid, cancellationToken).ConfigureAwait(false);
    }
}
