// <copyright file="UpdatePushTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="UpdatePushTokenCommand"/> (Laravel "RegisterMobileDevicePushTokenAction").
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="devices">The devices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePushTokenCommandHandler(CurrentDeviceResolver resolver, IRepository<MobileDeviceSession> devices, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePushTokenCommand, MobileDeviceDto>
{
    /// <inheritdoc/>
    public Task<MobileDeviceDto> Handle(UpdatePushTokenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileDeviceDto> HandleCoreAsync(UpdatePushTokenCommand request, CancellationToken cancellationToken)
    {
        var device = await resolver.RequireAsync("Register the device first (POST /mobile/devices).", cancellationToken).ConfigureAwait(false);
        device.PushToken = request.PushToken;
        device.PushProvider = request.PushProvider ?? PushProviders.DefaultFor(device.Platform);
        device.AppVersion = request.AppVersion ?? device.AppVersion;
        device.LastActiveAt = clock.UtcNow;
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MobileDeviceDto.From(device);
    }
}
