// <copyright file="ListNotificationDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationDevicesQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="devices">The devices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNotificationDevicesQueryHandler(NotificationUser user, IRepository<NotificationDevice> devices, IMapper mapper) : IRequestHandler<ListNotificationDevicesQuery, IReadOnlyList<NotificationDeviceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NotificationDeviceDto>> Handle(ListNotificationDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<NotificationDeviceDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var rows = await devices.ListAsync(d => d.UserId == userId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.LastSeenAt).Select(mapper.Map<NotificationDeviceDto>)];
    }
}
