// <copyright file="GetArubaNotificationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaNotificationQuery"/>.</summary>
/// <param name="notifications">The notifications.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetArubaNotificationQueryHandler(IRepository<ArubaNotification> notifications, ArubaTransmissionPresenter presenter)
    : IRequestHandler<GetArubaNotificationQuery, ArubaNotificationDto>
{
    /// <inheritdoc/>
    public Task<ArubaNotificationDto> Handle(GetArubaNotificationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaNotificationDto> HandleCoreAsync(GetArubaNotificationQuery request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.NotificationNotFound();
        return presenter.PresentNotification(notification, request.WithXml);
    }
}
