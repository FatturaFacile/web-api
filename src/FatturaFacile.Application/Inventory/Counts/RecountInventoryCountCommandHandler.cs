// <copyright file="RecountInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="RecountInventoryCountCommand"/> (the legacy "InventoryCountController::recount").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="recorder">The count recorder.</param>
/// <param name="access">The current user.</param>
public sealed class RecountInventoryCountCommandHandler(InventoryCountLoader loader, InventoryCountRecorder recorder, InventoryManagerAccess access)
    : IRequestHandler<RecountInventoryCountCommand, InventoryCountRecountDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountRecountDto> Handle(RecountInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountRecountDto> HandleCoreAsync(RecountInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        InventoryCountGuard.EnsureCountable(session);
        var ids = command.LineIds.Value!.Select(id => Guid.ParseExact(id, "D")).ToArray();
        var sent = await recorder.RequestRecountAsync(session, ids, access.UserId, cancellationToken).ConfigureAwait(false);
        return new InventoryCountRecountDto(sent);
    }
}
