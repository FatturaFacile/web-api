// <copyright file="RegisterDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="RegisterDeviceCommand"/>: the device is bound to the session of the access token the request carries.
/// </summary>
/// <param name="service">The device session service.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="current">What the request says about the device.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterDeviceCommandHandler(DeviceSessionService service, ICurrentUserService user, ICurrentDevice current, IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterDeviceCommand, MobileDeviceDto>
{
    /// <inheritdoc/>
    public Task<MobileDeviceDto> Handle(RegisterDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileDeviceDto> HandleCoreAsync(RegisterDeviceCommand request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var device = await service.RegisterAsync(userId, request, current.UserSessionId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MobileDeviceDto.From(device);
    }
}
