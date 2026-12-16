// <copyright file="ReconcileWmsCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Counts;
using MediatR;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>Handles <see cref="ReconcileWmsCountCommand"/> through the reconciliation of the inventory module.</summary>
/// <param name="sender">The mediator.</param>
public sealed class ReconcileWmsCountCommandHandler(ISender sender) : IRequestHandler<ReconcileWmsCountCommand, WmsCountReconciledDto>
{
    /// <inheritdoc />
    public Task<WmsCountReconciledDto> Handle(ReconcileWmsCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WmsCountReconciledDto> HandleCoreAsync(ReconcileWmsCountCommand command, CancellationToken cancellationToken)
    {
        var adjustment = await sender.Send(new ReconcileInventoryCountCommand(command.Id), cancellationToken).ConfigureAwait(false);
        return new WmsCountReconciledDto(adjustment.Id, command.Id);
    }
}
