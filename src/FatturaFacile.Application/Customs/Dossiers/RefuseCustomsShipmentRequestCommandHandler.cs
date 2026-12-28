// <copyright file="RefuseCustomsShipmentRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="RefuseCustomsShipmentRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefuseCustomsShipmentRequestCommandHandler(IRepository<CustomsShipmentRequest> requests, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<RefuseCustomsShipmentRequestCommand, CustomsShipmentRequestDto>
{
    /// <inheritdoc/>
    public Task<CustomsShipmentRequestDto> Handle(RefuseCustomsShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsShipmentRequestDto> HandleCoreAsync(RefuseCustomsShipmentRequestCommand request, CancellationToken cancellationToken)
    {
        var shipment = await requests.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.ShipmentRequestNotFound();
        if (!string.Equals(shipment.Status, CustomsShipmentStatuses.Pending, StringComparison.Ordinal))
        {
            throw CustomsErrors.ShipmentRequestAnswered();
        }

        shipment.Status = CustomsShipmentStatuses.Refused;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsShipmentRequestDto>(shipment);
    }
}
