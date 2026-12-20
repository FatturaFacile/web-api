// <copyright file="GetArubaNotificationRemoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaNotificationRemoteQuery"/>.</summary>
/// <param name="notifications">The notifications.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetArubaNotificationRemoteQueryHandler(IRepository<ArubaNotification> notifications, IArubaGateway gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<GetArubaNotificationRemoteQuery, ArubaNotificationRemoteDto>
{
    /// <inheritdoc/>
    public Task<ArubaNotificationRemoteDto> Handle(GetArubaNotificationRemoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaNotificationRemoteDto> HandleCoreAsync(GetArubaNotificationRemoteQuery request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.NotificationNotFound();
        var detail = await gateway.GetNotificationAsync(notification.Direction, notification.Filename, cancellationToken).ConfigureAwait(false)
            ?? throw ArubaErrors.FileNotFound();
        if (!string.IsNullOrEmpty(detail.Xml) && notification.XmlContent is null)
        {
            notification.XmlContent = detail.Xml;
            notifications.Update(notification);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new ArubaNotificationRemoteDto(
            detail.Filename,
            detail.NotifyType,
            detail.InvoiceFilename,
            detail.SdiId,
            detail.Result,
            detail.OutcomeCode,
            detail.NotifiedAt,
            notification.XmlContent);
    }
}
