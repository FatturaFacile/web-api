// <copyright file="CreateDockDoorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="CreateDockDoorCommand"/> (Laravel "DockDoorController::store").
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="reader">The door presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateDockDoorCommandHandler(IRepository<DockDoor> doors, DockDoorReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDockDoorCommand, DockDoorDto>
{
    /// <inheritdoc/>
    public Task<DockDoorDto> Handle(CreateDockDoorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockDoorDto> HandleCoreAsync(CreateDockDoorCommand command, CancellationToken cancellationToken)
    {
        var door = new DockDoor(
            command.WarehouseId.Value!.Value,
            command.Code.Value!,
            command.Name.Value,
            command.Direction.Value ?? WmsDockDirections.Both,
            command.IsActive.Value ?? true,
            command.Notes.Value);
        door.AssignTenant(tenants.TenantId);
        await doors.AddAsync(door, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([door], cancellationToken).ConfigureAwait(false))[0];
    }
}
