// <copyright file="AcceptCustomsShipmentRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="AcceptCustomsShipmentRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="opener">The numbering of new dossiers.</param>
/// <param name="store">The presentation of a dossier.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcceptCustomsShipmentRequestCommandHandler(IRepository<CustomsShipmentRequest> requests, CustomsDossierOpener opener, CustomsDossierStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<AcceptCustomsShipmentRequestCommand, CustomsDossierDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierDto> Handle(AcceptCustomsShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierDto> HandleCoreAsync(AcceptCustomsShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        var shipment = await requests.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.ShipmentRequestNotFound();
        if (!string.Equals(shipment.Status, CustomsShipmentStatuses.Pending, StringComparison.Ordinal))
        {
            throw CustomsErrors.ShipmentRequestAnswered();
        }

        var dossier = new CustomsDossier
        {
            CustomerContactId = shipment.ContactId,
            ServiceType = shipment.ServiceType,
            Direction = shipment.Direction,
            OriginCountry = shipment.OriginCountry,
            DestinationCountry = shipment.DestinationCountry,
            GrossWeightKg = shipment.GrossWeightKg,
            VolumeM3 = shipment.VolumeM3,
            Packages = shipment.Packages,
            Currency = request.Currency.Value!,
            Notes = shipment.Notes,
        };
        await opener.OpenAsync(dossier, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        shipment.Status = CustomsShipmentStatuses.Accepted;
        shipment.DossierId = dossier.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(dossier);
    }
}
