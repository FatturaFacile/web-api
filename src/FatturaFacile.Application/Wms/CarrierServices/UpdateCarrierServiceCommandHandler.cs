// <copyright file="UpdateCarrierServiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Handles <see cref="UpdateCarrierServiceCommand"/> (Laravel "CarrierServiceController::update").
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="reader">The service presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCarrierServiceCommandHandler(IRepository<CarrierService> services, CarrierServiceReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCarrierServiceCommand, CarrierServiceDto>
{
    /// <inheritdoc/>
    public Task<CarrierServiceDto> Handle(UpdateCarrierServiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CarrierServiceDto> HandleCoreAsync(UpdateCarrierServiceCommand command, CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(command.CarrierServiceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CarrierServiceNotFound();
        service.Change(CarrierServiceTermsReader.ForUpdate(service, command));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([service], cancellationToken).ConfigureAwait(false))[0];
    }
}
