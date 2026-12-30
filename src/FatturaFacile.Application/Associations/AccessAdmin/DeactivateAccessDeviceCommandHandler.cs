// <copyright file="DeactivateAccessDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="DeactivateAccessDeviceCommand"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeactivateAccessDeviceCommandHandler(
    IRepository<AssociationAccessDevice> devices,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateAccessDeviceCommand, AccessDeviceDto>
{
    /// <inheritdoc/>
    public Task<AccessDeviceDto> Handle(DeactivateAccessDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccessDeviceDto> HandleCoreAsync(DeactivateAccessDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.DeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Device not found.");
        device.IsActive = false;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AccessDeviceDto(device.Id, device.AreaId, device.Name, device.DeviceKey, device.Direction, device.IsActive, device.LastSeenAt);
    }
}
