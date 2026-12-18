// <copyright file="ListOwnClockEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.SelfService;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="ListOwnClockEventsQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="actors">The actors.</param>
/// <param name="views">The views.</param>
public sealed class ListOwnClockEventsQueryHandler(OwnEmployee own, TimeActors actors, TimeViews views)
    : IRequestHandler<ListOwnClockEventsQuery, GridResult<ClockEventDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ClockEventDto>> Handle(ListOwnClockEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ClockEventDto>> HandleCoreAsync(ListOwnClockEventsQuery request, CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        return await views.EventsAsync(actors.RequireUserId(), request.From, request.To, includeVoided: false, request.Grid, cancellationToken).ConfigureAwait(false);
    }
}
