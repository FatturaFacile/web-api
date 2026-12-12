// <copyright file="DeleteDockDoorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="DeleteDockDoorCommand"/> (Laravel "DockDoorController::destroy").
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDockDoorCommandHandler(IRepository<DockDoor> doors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDockDoorCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteDockDoorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteDockDoorCommand command, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(command.DockDoorId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockDoorNotFound();
        doors.Remove(door);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
