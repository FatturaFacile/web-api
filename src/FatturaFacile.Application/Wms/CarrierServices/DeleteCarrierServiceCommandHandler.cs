// <copyright file="DeleteCarrierServiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Handles <see cref="DeleteCarrierServiceCommand"/> (Laravel "CarrierServiceController::destroy").
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCarrierServiceCommandHandler(IRepository<CarrierService> services, IRepository<WmsShipment> shipments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCarrierServiceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCarrierServiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCarrierServiceCommand command, CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(command.CarrierServiceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CarrierServiceNotFound();
        var serviceId = service.Id;
        if (await shipments.AnyAsync(s => s.CarrierServiceId == serviceId, cancellationToken).ConfigureAwait(false))
        {
            throw ShipmentErrors.ServiceInUse();
        }

        services.Remove(service);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
