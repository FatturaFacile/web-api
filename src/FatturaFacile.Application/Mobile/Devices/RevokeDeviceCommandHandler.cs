// <copyright file="RevokeDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="RevokeDeviceCommand"/>: a device of another user needs the device administration access (403), an unknown
/// device or one of another company is a 404.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="service">The device session service.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="tenant">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeDeviceCommandHandler(
    IRepository<MobileDeviceSession> devices,
    DeviceSessionService service,
    IModuleAccessGate gate,
    ICurrentUserService user,
    ITenantProvider tenant,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeDeviceCommand, MobileDeviceDto>
{
    /// <inheritdoc/>
    public Task<MobileDeviceDto> Handle(RevokeDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileDeviceDto> HandleCoreAsync(RevokeDeviceCommand request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("mobile_device", request.Id);
        var own = device.UserId == userId;
        if (!own && !await gate.AllowsAsync(userId, tenant.TenantId, MobileModule.DevicesAdmin, ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException("This action requires administrator rights.");
        }

        await service.RevokeAsync(device, own ? DeviceSessionService.LostOrStolen : DeviceSessionService.AdminRevoked, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MobileDeviceDto.From(device);
    }
}
