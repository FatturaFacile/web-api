// <copyright file="DeleteVlmDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="DeleteVlmDeviceCommand"/>.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="requests">The requests.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteVlmDeviceCommandHandler(IRepository<VlmDevice> devices, IRepository<VlmRequest> requests, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteVlmDeviceCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteVlmDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.DeviceNotFound();
        var deviceId = device.Id;
        var open = WmsVlmRequestStatuses.Open.ToArray();
        if (await requests.AnyAsync(r => r.VlmDeviceId == deviceId && open.Contains(r.Status), cancellationToken).ConfigureAwait(false))
        {
            throw WmsVlmErrors.DeviceInUse();
        }

        devices.Remove(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
