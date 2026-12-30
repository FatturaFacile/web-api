// <copyright file="RotateAccessDeviceSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="RotateAccessDeviceSecretCommand"/>.</summary>
/// <param name="devices">The readers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateAccessDeviceSecretCommandHandler(
    IRepository<AssociationAccessDevice> devices,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RotateAccessDeviceSecretCommand, RotatedDeviceSecretDto>
{
    private const string SecretAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <inheritdoc/>
    public Task<RotatedDeviceSecretDto> Handle(RotateAccessDeviceSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RotatedDeviceSecretDto> HandleCoreAsync(RotateAccessDeviceSecretCommand request, CancellationToken cancellationToken)
    {

        var device = await devices.GetByIdAsync(request.DeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Device not found.");
        var secret = RandomNumberGenerator.GetString(SecretAlphabet, 48);
        device.SecretHash = AssociationAccessDeviceAuthenticator.HashSecret(secret);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RotatedDeviceSecretDto(secret);
    }
}
