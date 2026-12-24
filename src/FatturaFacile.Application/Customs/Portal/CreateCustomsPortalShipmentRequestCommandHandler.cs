// <copyright file="CreateCustomsPortalShipmentRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Handles <see cref="CreateCustomsPortalShipmentRequestCommand"/>.</summary>
/// <param name="access">The magic link.</param>
/// <param name="tokens">The audit of the portal.</param>
/// <param name="requests">The requests.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCustomsPortalShipmentRequestCommandHandler(
    CustomsPortalAccess access,
    PortalTokenService tokens,
    IRepository<CustomsShipmentRequest> requests,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomsPortalShipmentRequestCommand, CustomsShipmentRequestDto>
{
    /// <inheritdoc/>
    public Task<CustomsShipmentRequestDto> Handle(CreateCustomsPortalShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsShipmentRequestDto> HandleCoreAsync(CreateCustomsPortalShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        var link = await access.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var shipment = new CustomsShipmentRequest
        {
            ContactId = link.ContactId,
            ServiceType = request.ServiceType.Value!,
            Direction = request.Direction.Value!,
            OriginCountry = request.OriginCountry.Value!,
            DestinationCountry = request.DestinationCountry.Value!,
            GrossWeightKg = request.GrossWeightKg.Value!.Value,
            VolumeM3 = request.VolumeM3.Value ?? 0m,
            Packages = request.Packages.Value!.Value,
            PickupOn = request.PickupOn.Value,
            Notes = request.Notes.Value,
        };
        shipment.AssignTenant(link.TenantId);
        await requests.AddAsync(shipment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await tokens.LogActivityAsync(link, "customs_shipment_requested", "customs_shipment_request", shipment.Id, request.Client, cancellationToken: cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsShipmentRequestDto>(shipment);
    }
}
