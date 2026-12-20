// <copyright file="ListArubaTransmissionNotificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaTransmissionNotificationsQuery"/>.</summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListArubaTransmissionNotificationsQueryHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaNotification> notifications,
    ArubaTransmissionPresenter presenter)
    : IRequestHandler<ListArubaTransmissionNotificationsQuery, IReadOnlyList<ArubaNotificationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ArubaNotificationDto>> Handle(ListArubaTransmissionNotificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ArubaNotificationDto>> HandleCoreAsync(ListArubaTransmissionNotificationsQuery request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        var id = transmission.Id;
        var rows = await notifications.ListAsync(n => n.ArubaTransmissionId == id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(n => n.NotifiedAt).ThenBy(n => n.Id).Select(n => presenter.PresentNotification(n, request.WithXml))];
    }
}
