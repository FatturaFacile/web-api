// <copyright file="ListMyDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="ListMyDevicesQuery"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="user">The signed-in user.</param>
public sealed class ListMyDevicesQueryHandler(IRepository<MobileDeviceSession> devices, ICurrentUserService user)
    : IRequestHandler<ListMyDevicesQuery, IReadOnlyList<MobileDeviceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MobileDeviceDto>> Handle(ListMyDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<MobileDeviceDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var own = await devices.ListAsync(d => d.UserId == userId, cancellationToken).ConfigureAwait(false);
        return [.. own.OrderByDescending(d => d.LastActiveAt).ThenBy(d => d.Id).Select(d => MobileDeviceDto.From(d))];
    }
}
