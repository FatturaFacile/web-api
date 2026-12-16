// <copyright file="ScanWmsCountBurstCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Wms.Scanning.Sync;
using MediatR;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>Handles <see cref="ScanWmsCountBurstCommand"/>.</summary>
/// <param name="loader">The count loader.</param>
/// <param name="engine">The sync engine.</param>
public sealed class ScanWmsCountBurstCommandHandler(InventoryCountLoader loader, ScanSyncEngine engine) : IRequestHandler<ScanWmsCountBurstCommand, ScanSubmitResultDto>
{
    /// <inheritdoc />
    public Task<ScanSubmitResultDto> Handle(ScanWmsCountBurstCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanSubmitResultDto> HandleCoreAsync(ScanWmsCountBurstCommand command, CancellationToken cancellationToken)
    {
        _ = await loader.SessionAsync(command.SessionId, cancellationToken).ConfigureAwait(false);
        return await engine.SubmitAsync(command.Body.ToEvent(command.SessionId), offline: false, cancellationToken).ConfigureAwait(false);
    }
}
