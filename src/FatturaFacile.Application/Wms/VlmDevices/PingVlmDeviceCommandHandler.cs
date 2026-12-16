// <copyright file="PingVlmDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="PingVlmDeviceCommand"/>.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="requests">The requests.</param>
/// <param name="service">The request service.</param>
/// <param name="gateway">The transport to the gateways.</param>
/// <param name="reader">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PingVlmDeviceCommandHandler(
    IRepository<VlmDevice> devices,
    IRepository<VlmRequest> requests,
    VlmRequestService service,
    IVlmGateway gateway,
    VlmDeviceReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PingVlmDeviceCommand, VlmDeviceDto>
{
    /// <inheritdoc />
    public Task<VlmDeviceDto> Handle(PingVlmDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmDeviceDto> HandleCoreAsync(PingVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await service.DeviceAsync(command.DeviceId, cancellationToken).ConfigureAwait(false);
        bool alive;
        string? error;
        try
        {
            alive = await gateway.PingAsync(service.TargetOf(device), cancellationToken).ConfigureAwait(false);
            error = alive ? null : WmsVlmErrors.GatewaySilentText;
        }
        catch (VlmGatewayException exception)
        {
            alive = false;
            error = exception.Message;
        }

        var deviceId = device.Id;
        var open = WmsVlmRequestStatuses.Open.ToArray();
        var hasOpen = await requests.AnyAsync(r => r.VlmDeviceId == deviceId && open.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        device.RecordPing(alive, hasOpen, error, clock.UtcNow);
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([device], cancellationToken).ConfigureAwait(false))[0];
    }
}
