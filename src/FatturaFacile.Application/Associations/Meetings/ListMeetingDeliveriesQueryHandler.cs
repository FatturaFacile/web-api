// <copyright file="ListMeetingDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="ListMeetingDeliveriesQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="pages">The deliveries.</param>
public sealed class ListMeetingDeliveriesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    MeetingDeliveryPages pages)
    : IRequestHandler<ListMeetingDeliveriesQuery, GridResult<MeetingDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MeetingDeliveryDto>> Handle(ListMeetingDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MeetingDeliveryDto>> HandleCoreAsync(ListMeetingDeliveriesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        return await pages.ReadAsync(meeting.Id, request.Grid, cancellationToken).ConfigureAwait(false);
    }
}
