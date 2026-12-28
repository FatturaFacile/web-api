// <copyright file="ListAccessDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="ListAccessDevicesQuery"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListAccessDevicesQueryHandler(
    IRepository<AssociationAccessDevice> devices,
    IGridQuery gridQuery)
    : IRequestHandler<ListAccessDevicesQuery, GridResult<AccessDeviceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AccessDeviceDto>> Handle(ListAccessDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<GridResult<AccessDeviceDto>> HandleCoreAsync(ListAccessDevicesQuery request, CancellationToken cancellationToken)
    {
        return gridQuery.ExecuteAsync(
            devices.Query().OrderBy(d => d.Name).ThenBy(d => d.Id),
            AccessDeviceListing.Columns,
            request.Grid,
            page => page.Select(d => new AccessDeviceDto(d.Id, d.AreaId, d.Name, d.DeviceKey, d.Direction, d.IsActive, d.LastSeenAt)),
            cancellationToken);
    }
}
