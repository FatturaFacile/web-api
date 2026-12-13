// <copyright file="ScanWorkflowBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Workflows;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The body of a verify or commit request: the scan itself and the context of the flow.
/// </summary>
public sealed record ScanWorkflowBody
{
    /// <summary>Gets the scanned text.</summary>
    public string? Scan { get; init; }

    /// <summary>Gets the step.</summary>
    public string? Step { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the typed quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the client event of a commit.</summary>
    public string? ClientEventUuid { get; init; }

    /// <summary>Gets the position in the queue of the device.</summary>
    public long? SequenceNumber { get; init; }

    /// <summary>Gets when the code was scanned.</summary>
    public DateTime? ScannedAt { get; init; }

    /// <summary>Gets the context of the flow.</summary>
    public ScanFlowData? Context { get; init; }

    /// <summary>Merges the context with the values of the request, which win when sent.</summary>
    /// <returns>The data of the flow.</returns>
    public ScanFlowData ToData()
    {
        var context = Context ?? new ScanFlowData();
        return context with
        {
            Scan = Scan ?? context.Scan,
            Step = Step ?? context.Step,
            DeviceUid = DeviceUid ?? context.DeviceUid,
            WarehouseId = WarehouseId ?? context.WarehouseId,
            Quantity = Quantity ?? context.Quantity,
        };
    }
}
