// <copyright file="GetVlmDeviceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="GetVlmDeviceQuery"/>.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetVlmDeviceQueryHandler(IRepository<VlmDevice> devices, VlmDeviceReader reader) : IRequestHandler<GetVlmDeviceQuery, VlmDeviceDto>
{
    /// <inheritdoc />
    public Task<VlmDeviceDto> Handle(GetVlmDeviceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmDeviceDto> HandleCoreAsync(GetVlmDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.DeviceId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.DeviceNotFound();
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
