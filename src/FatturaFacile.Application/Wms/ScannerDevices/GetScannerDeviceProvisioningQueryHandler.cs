// <copyright file="GetScannerDeviceProvisioningQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="GetScannerDeviceProvisioningQuery"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="clock">The clock.</param>
public sealed class GetScannerDeviceProvisioningQueryHandler(IRepository<ScannerDevice> devices, IRepository<ScannerProfile> profiles, IDateTimeProvider clock)
    : IRequestHandler<GetScannerDeviceProvisioningQuery, ScannerProvisioningDto>
{
    /// <inheritdoc />
    public Task<ScannerProvisioningDto> Handle(GetScannerDeviceProvisioningQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerProvisioningDto> HandleCoreAsync(GetScannerDeviceProvisioningQuery request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.ScannerDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerDeviceNotFound();
        var profile = device.ProfileId is { } id ? await profiles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return ScannerProvisioningBuilder.Build(device, profile, clock.UtcNow);
    }
}
