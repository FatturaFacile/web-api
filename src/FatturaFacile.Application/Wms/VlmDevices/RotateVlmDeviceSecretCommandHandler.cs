// <copyright file="RotateVlmDeviceSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Handles <see cref="RotateVlmDeviceSecretCommand"/>: the new secret is stored protected and returned once.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="vault">The secrets.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateVlmDeviceSecretCommandHandler(IRepository<VlmDevice> devices, VlmSecretVault vault, IUnitOfWork unitOfWork)
    : IRequestHandler<RotateVlmDeviceSecretCommand, VlmDeviceSecretDto>
{
    /// <inheritdoc />
    public Task<VlmDeviceSecretDto> Handle(RotateVlmDeviceSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmDeviceSecretDto> HandleCoreAsync(RotateVlmDeviceSecretCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.DeviceNotFound();
        var secret = VlmSecretVault.NewSecret();
        device.RotateSecret(vault.Seal(secret));
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new VlmDeviceSecretDto(secret, VlmCallbackRoute.PathOf(device.Id));
    }
}
