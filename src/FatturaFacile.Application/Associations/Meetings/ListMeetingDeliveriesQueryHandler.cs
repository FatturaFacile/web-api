// <copyright file="ListMeetingDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="ListMeetingDeliveriesQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="protector">The field protection.</param>
/// <param name="grid">The grid.</param>
public sealed class ListMeetingDeliveriesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationDelivery> deliveries,
    ISecretProtector protector,
    IGridQuery grid)
    : IRequestHandler<ListMeetingDeliveriesQuery, GridResult<MeetingDeliveryDto>>
{
    private static readonly GridColumnMap<AssociationDelivery> Columns = new GridColumnMap<AssociationDelivery>()
        .Add("attempted_at", x => x.AttemptedAt)
        .Add("channel", x => x.Channel)
        .Add("status", x => x.Status);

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
        var result = await grid.ExecuteAsync(
            deliveries.Query().Where(d => d.SubjectId == meeting.Id).OrderByDescending(d => d.AttemptedAt).ThenByDescending(d => d.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(d => new MeetingDeliveryDto(
            d.Id,
            d.SubjectType,
            d.SubjectId,
            d.MemberId,
            d.Channel,
            d.RecipientProtected is null ? null : protector.Unprotect(d.RecipientProtected),
            d.Driver,
            d.Status,
            d.ProviderReference,
            d.Error,
            d.SentBy,
            d.AttemptedAt));
    }
}
