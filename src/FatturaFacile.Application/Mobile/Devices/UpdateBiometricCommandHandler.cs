// <copyright file="UpdateBiometricCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="UpdateBiometricCommand"/>: a request that does not come from a registered device is a 428.
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateBiometricCommandHandler(CurrentDeviceResolver resolver, IRepository<MobileDeviceSession> devices, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBiometricCommand, MobileDeviceDto>
{
    /// <inheritdoc/>
    public Task<MobileDeviceDto> Handle(UpdateBiometricCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MobileDeviceDto> HandleCoreAsync(UpdateBiometricCommand request, CancellationToken cancellationToken)
    {
        var device = await resolver.RequireAsync("Register the device first (POST /mobile/devices).", cancellationToken).ConfigureAwait(false);
        device.BiometricEnrolled = request.BiometricEnrolled!.Value;
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MobileDeviceDto.From(device);
    }
}
