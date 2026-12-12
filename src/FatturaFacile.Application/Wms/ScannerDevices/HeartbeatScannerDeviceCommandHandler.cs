// <copyright file="HeartbeatScannerDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Handles <see cref="HeartbeatScannerDeviceCommand"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="reader">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HeartbeatScannerDeviceCommandHandler(IRepository<ScannerDevice> devices, ScannerDeviceReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<HeartbeatScannerDeviceCommand, ScannerDeviceDto>
{
    /// <inheritdoc />
    public Task<ScannerDeviceDto> Handle(HeartbeatScannerDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerDeviceDto> HandleCoreAsync(HeartbeatScannerDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.ScannerDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerDeviceNotFound();
        var heartbeat = new ScannerHeartbeat(
            command.BatteryLevel.Value,
            command.IsCharging.HasValue ? command.IsCharging.Value ?? false : null,
            command.Connectivity.Value,
            command.AppVersion.Value,
            WmsJsonText.FromObject(command.Telemetry.Value));
        device.RecordHeartbeat(heartbeat, clock.UtcNow, command.ClientIp);
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
