// <copyright file="GetScannerDeviceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="GetScannerDeviceQuery"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetScannerDeviceQueryHandler(IRepository<ScannerDevice> devices, ScannerDeviceReader reader)
    : IRequestHandler<GetScannerDeviceQuery, ScannerDeviceDto>
{
    /// <inheritdoc />
    public Task<ScannerDeviceDto> Handle(GetScannerDeviceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerDeviceDto> HandleCoreAsync(GetScannerDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.ScannerDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerDeviceNotFound();
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
