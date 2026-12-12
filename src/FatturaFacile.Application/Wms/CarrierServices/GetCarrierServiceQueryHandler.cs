// <copyright file="GetCarrierServiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Handles <see cref="GetCarrierServiceQuery"/>.
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="reader">The service presenter.</param>
public sealed class GetCarrierServiceQueryHandler(IRepository<CarrierService> services, CarrierServiceReader reader)
    : IRequestHandler<GetCarrierServiceQuery, CarrierServiceDto>
{
    /// <inheritdoc/>
    public Task<CarrierServiceDto> Handle(GetCarrierServiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CarrierServiceDto> HandleCoreAsync(GetCarrierServiceQuery request, CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(request.CarrierServiceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CarrierServiceNotFound();
        return (await reader.PresentAsync([service], cancellationToken).ConfigureAwait(false))[0];
    }
}
