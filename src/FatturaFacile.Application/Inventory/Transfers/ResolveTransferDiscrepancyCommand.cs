// <copyright file="ResolveTransferDiscrepancyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Signs off a shortage or damage of a transfer order (the legacy "ResolveTransferDiscrepancyAction"): the manager decides to write the
/// stock off, to claim it from the carrier or to send it back to the source warehouse, and only then do the corrective movements
/// happen. The order is closed with the last discrepancy that is resolved.
/// </summary>
/// <param name="DiscrepancyId">The discrepancy.</param>
/// <param name="TransferOrderId">The order the discrepancy must belong to, when the route names one.</param>
public sealed record ResolveTransferDiscrepancyCommand(Guid DiscrepancyId, Guid? TransferOrderId) : ICommand<TransferDiscrepancyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the resolution: "approved_write_off", "carrier_claim" or "returned_to_origin".
    /// </summary>
    public Optional<string?> Resolution { get; init; }
}
