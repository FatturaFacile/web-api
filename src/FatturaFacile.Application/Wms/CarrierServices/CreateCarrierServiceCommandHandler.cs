// <copyright file="CreateCarrierServiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Handles <see cref="CreateCarrierServiceCommand"/> (Laravel "CarrierServiceController::store").
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="reader">The service presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCarrierServiceCommandHandler(IRepository<CarrierService> services, CarrierServiceReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCarrierServiceCommand, CarrierServiceDto>
{
    /// <inheritdoc/>
    public Task<CarrierServiceDto> Handle(CreateCarrierServiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CarrierServiceDto> HandleCoreAsync(CreateCarrierServiceCommand command, CancellationToken cancellationToken)
    {
        var service = new CarrierService(command.ShippingCarrierId.Value!.Value, CarrierServiceTermsReader.ForCreate(command));
        service.AssignTenant(tenants.TenantId);
        await services.AddAsync(service, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([service], cancellationToken).ConfigureAwait(false))[0];
    }
}
