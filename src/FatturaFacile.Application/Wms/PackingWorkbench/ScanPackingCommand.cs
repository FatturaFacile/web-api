// <copyright file="ScanPackingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The universal workbench scan: resolves a cart compartment, a tote, a wave number or a sales order number to an order and
/// opens (or resumes) its packing session at the station ("POST /api/v1/wms/packing/scan").
/// </summary>
public sealed record ScanPackingCommand : ICommand<PackingSessionDto>, ITransactionalRequest
{
    /// <summary>Gets the packing station.</summary>
    public Optional<Guid?> StationId { get; init; }

    /// <summary>Gets the scanned text.</summary>
    public Optional<string?> Barcode { get; init; }
}
