// <copyright file="RecordInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="RecordInventoryCountCommand"/> (the legacy "InventoryCountController::recordCount").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="recorder">The count recorder.</param>
/// <param name="access">The current user.</param>
public sealed class RecordInventoryCountCommandHandler(InventoryCountLoader loader, InventoryCountRecorder recorder, InventoryManagerAccess access)
    : IRequestHandler<RecordInventoryCountCommand, InventoryCountRecordedDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountRecordedDto> Handle(RecordInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountRecordedDto> HandleCoreAsync(RecordInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        InventoryCountGuard.EnsureCountable(session);
        var record = new CountRecord(command.SessionLineId.Value!.Value, command.CountedQuantity.Value!.Value, command.ClientEntryId.Value, command.Notes.Value, command.DeviceId.Value);
        var line = await recorder.RecordAsync(session, record, access.UserId, cancellationToken).ConfigureAwait(false);
        return new InventoryCountRecordedDto(line.RecountRequired, line.RecountCount);
    }
}
