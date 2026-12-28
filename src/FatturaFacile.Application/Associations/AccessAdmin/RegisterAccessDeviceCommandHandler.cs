// <copyright file="RegisterAccessDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="RegisterAccessDeviceCommand"/>.</summary>
/// <param name="areas">The areas.</param>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterAccessDeviceCommandHandler(
    IRepository<AssociationAccessArea> areas,
    IRepository<AssociationAccessDevice> devices,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterAccessDeviceCommand, RegisteredAccessDeviceDto>
{
    private const string KeyAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    private const string SecretAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    /// <inheritdoc/>
    public Task<RegisteredAccessDeviceDto> Handle(RegisterAccessDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisteredAccessDeviceDto> HandleCoreAsync(RegisterAccessDeviceCommand request, CancellationToken cancellationToken)
    {
        if (!await areas.AnyAsync(a => a.Id == request.AreaId, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("area_id", "The selected area does not exist.")]);
        }

        var secret = RandomNumberGenerator.GetString(SecretAlphabet, 48);
        var device = new AssociationAccessDevice
        {
            AreaId = request.AreaId,
            Name = request.Name,
            Direction = request.Direction ?? "in",
            DeviceKey = RandomNumberGenerator.GetString(KeyAlphabet, 32),
            SecretHash = AssociationAccessDeviceAuthenticator.HashSecret(secret),
        };
        await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RegisteredAccessDeviceDto(device.Id, device.AreaId, device.Name, device.DeviceKey, device.Direction, device.IsActive, secret);
    }
}
