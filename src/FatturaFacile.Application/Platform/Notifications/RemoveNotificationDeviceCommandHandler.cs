// <copyright file="RemoveNotificationDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="RemoveNotificationDeviceCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveNotificationDeviceCommandHandler(NotificationUser user, IRepository<NotificationDevice> devices, IUnitOfWork unitOfWork) : IRequestHandler<RemoveNotificationDeviceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveNotificationDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveNotificationDeviceCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (device is null || device.UserId != userId)
        {
            throw EntityNotFoundException.For("Device", request.Id.ToString());
        }

        devices.Remove(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
