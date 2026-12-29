// <copyright file="ListMinutesDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="ListMinutesDeliveriesQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="pages">The deliveries.</param>
public sealed class ListMinutesDeliveriesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    MeetingDeliveryPages pages)
    : IRequestHandler<ListMinutesDeliveriesQuery, GridResult<MeetingDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MeetingDeliveryDto>> Handle(ListMinutesDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MeetingDeliveryDto>> HandleCoreAsync(ListMinutesDeliveriesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
        return await pages.ReadAsync(found.Id, request.Grid, cancellationToken).ConfigureAwait(false);
    }
}
