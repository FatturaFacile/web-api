// <copyright file="ListInlNotificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ListInlNotificationsQuery"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="notifications">The communications.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListInlNotificationsQueryHandler(RecipientRecords records, IRepository<OccasionalInlNotification> notifications, IMapper mapper)
    : IRequestHandler<ListInlNotificationsQuery, IReadOnlyList<RecipientInlNotificationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RecipientInlNotificationDto>> Handle(ListInlNotificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RecipientInlNotificationDto>> HandleCoreAsync(ListInlNotificationsQuery request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.RecipientId, cancellationToken).ConfigureAwait(false);
        var id = profile.Id;
        var rows = await notifications.ListAsync(n => n.RecipientProfileId == id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(n => n.WorkStartDate).ThenBy(n => n.Id).Select(mapper.Map<RecipientInlNotificationDto>)];
    }
}
