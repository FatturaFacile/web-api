// <copyright file="ListArubaNotificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaNotificationsQuery"/>.</summary>
/// <param name="notifications">The notifications.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListArubaNotificationsQueryHandler(IRepository<ArubaNotification> notifications, IGridQuery gridQuery, ArubaTransmissionPresenter presenter)
    : IRequestHandler<ListArubaNotificationsQuery, GridResult<ArubaNotificationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaNotificationDto>> Handle(ListArubaNotificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaNotificationDto>> HandleCoreAsync(ListArubaNotificationsQuery request, CancellationToken cancellationToken)
    {
        var query = notifications.Query();
        if (request.Direction is { } direction)
        {
            query = query.Where(n => n.Direction == direction);
        }

        if (request.Type is { } type)
        {
            query = query.Where(n => n.NotifyType == type);
        }

        if (request.Search is { } search)
        {
            query = query.Where(ArubaListings.SearchNotifications(search));
        }

        var ordered = query.OrderByDescending(n => n.NotifiedAt).ThenByDescending(n => n.CreatedAt).ThenBy(n => n.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.Notifications, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(n => presenter.PresentNotification(n, request.WithXml));
    }
}
