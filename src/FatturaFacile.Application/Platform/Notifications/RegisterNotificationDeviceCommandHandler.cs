// <copyright file="RegisterNotificationDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="RegisterNotificationDeviceCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="devices">The devices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RegisterNotificationDeviceCommandHandler(NotificationUser user, IRepository<NotificationDevice> devices, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<RegisterNotificationDeviceCommand, NotificationDeviceDto>
{
    /// <inheritdoc/>
    public Task<NotificationDeviceDto> Handle(RegisterNotificationDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationDeviceDto> HandleCoreAsync(RegisterNotificationDeviceCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var token = request.Token!;
        var known = await devices.ListAsync(d => d.Token == token, cancellationToken).ConfigureAwait(false);
        var device = known.Count > 0 ? await devices.GetByIdAsync(known[0].Id, cancellationToken).ConfigureAwait(false) ?? known[0] : null;
        if (device is null)
        {
            device = new NotificationDevice { Token = token };
            await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        }

        device.UserId = userId;
        device.Platform = request.Platform!;
        device.Name = request.Name;
        device.LastSeenAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationDeviceDto>(device);
    }
}
