// <copyright file="ArubaTransmissionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Builds the views of the invoice transmissions.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="esiti">The answers of the buyer.</param>
public sealed class ArubaTransmissionPresenter(IMapper mapper, IRepository<ArubaNotification> notifications, IRepository<ArubaEsitoCommittente> esiti)
{
    /// <summary>Builds the view of a transmission for a list, without its notifications and answers.</summary>
    /// <param name="transmission">The transmission.</param>
    /// <returns>The view.</returns>
    public ArubaTransmissionDto Present(ArubaTransmission transmission) => mapper.Map<ArubaTransmissionDto>(transmission);

    /// <summary>Builds the view of a transmission with its notifications and answers.</summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ArubaTransmissionDto> PresentDetailAsync(ArubaTransmission transmission, CancellationToken cancellationToken) =>
        PresentDetailAsync(transmission, withXml: false, cancellationToken);

    /// <summary>Builds the view of a transmission with its notifications and answers.</summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="withXml">Whether the notifications carry their XML.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ArubaTransmissionDto> PresentDetailAsync(ArubaTransmission transmission, bool withXml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return PresentDetailCoreAsync(transmission, withXml, cancellationToken);
    }

    /// <summary>Builds the view of a notification.</summary>
    /// <param name="notification">The notification.</param>
    /// <param name="withXml">Whether the view carries the XML of the notification.</param>
    /// <returns>The view.</returns>
    public ArubaNotificationDto PresentNotification(ArubaNotification notification, bool withXml)
    {
        ArgumentNullException.ThrowIfNull(notification);
        var view = mapper.Map<ArubaNotificationDto>(notification);
        return withXml ? view with { XmlContent = notification.XmlContent } : view;
    }

    private async Task<ArubaTransmissionDto> PresentDetailCoreAsync(ArubaTransmission transmission, bool withXml, CancellationToken cancellationToken)
    {
        var id = transmission.Id;
        var notices = (await notifications.ListAsync(n => n.ArubaTransmissionId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(n => n.NotifiedAt)
            .ThenBy(n => n.Id)
            .Select(n => PresentNotification(n, withXml))
            .ToList();
        var answers = (await esiti.ListAsync(e => e.ArubaTransmissionId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(e => e.SubmittedAt)
            .ThenBy(e => e.Id)
            .Select(mapper.Map<ArubaEsitoDto>)
            .ToList();
        return Present(transmission) with { Notifications = notices, Esiti = answers };
    }
}
