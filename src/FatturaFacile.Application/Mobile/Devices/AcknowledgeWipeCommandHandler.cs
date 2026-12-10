// <copyright file="AcknowledgeWipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="AcknowledgeWipeCommand"/>: an unknown device is a 404.
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="service">The device session service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcknowledgeWipeCommandHandler(CurrentDeviceResolver resolver, DeviceSessionService service, IUnitOfWork unitOfWork)
    : IRequestHandler<AcknowledgeWipeCommand, bool>
{
    /// <summary>The code of the problem of an unknown device.</summary>
    public const string UnknownDeviceCode = "device_unknown";

    /// <inheritdoc/>
    public Task<bool> Handle(AcknowledgeWipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var device = await resolver.FindAsync(cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(UnknownDeviceCode, "Unknown device.", parameters: null);
        await service.AcknowledgeWipeAsync(device, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
