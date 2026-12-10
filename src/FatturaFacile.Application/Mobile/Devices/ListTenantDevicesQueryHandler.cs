// <copyright file="ListTenantDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="ListTenantDevicesQuery"/>.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="users">The user directory.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListTenantDevicesQueryHandler(IRepository<MobileDeviceSession> devices, IUserDirectory users, IGridQuery gridQuery)
    : IRequestHandler<ListTenantDevicesQuery, GridResult<MobileDeviceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MobileDeviceDto>> Handle(ListTenantDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MobileDeviceDto>> HandleCoreAsync(ListTenantDevicesQuery request, CancellationToken cancellationToken)
    {
        var selection = devices.Query();
        if (Guid.TryParse(request.UserId, out var userId))
        {
            selection = selection.Where(d => d.UserId == userId);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderByDescending(d => d.LastActiveAt), MobileDeviceListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        Dictionary<Guid, MobileDeviceUserDto> owners = [];
        foreach (var ownerId in result.Page?.Items.Select(d => d.UserId).Distinct() ?? [])
        {
            if (await users.FindAsync(ownerId, cancellationToken).ConfigureAwait(false) is { } info)
            {
                owners[ownerId] = new MobileDeviceUserDto(info.Id, info.Name, info.Email);
            }
        }

        return result.Map(d => MobileDeviceDto.From(d, owners.GetValueOrDefault(d.UserId)));
    }
}
