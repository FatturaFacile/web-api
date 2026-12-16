// <copyright file="ScanBurstBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// A burst of count scans: barcodes, GS1 codes or RFID tags, each adding one unit (or the count of its code) to the count line
/// of the bin, or, in "set" mode, replacing the count with a typed quantity.
/// </summary>
public sealed record ScanBurstBody
{
    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the idempotency key of the burst.</summary>
    public string? ClientEventUuid { get; init; }

    /// <summary>Gets the sequence number of the event on the device.</summary>
    public long? SequenceNumber { get; init; }

    /// <summary>Gets when the burst was scanned.</summary>
    public DateTime? ScannedAt { get; init; }

    /// <summary>Gets the code of the bin the scans start in.</summary>
    public string? BinCode { get; init; }

    /// <summary>Gets the mode: "add" (default) or "set".</summary>
    public string? Mode { get; init; }

    /// <summary>Gets a value indicating whether the system quantity stays hidden.</summary>
    public bool? Blind { get; init; }

    /// <summary>Gets the scans.</summary>
    public IReadOnlyList<ScanBurstEntry>? Scans { get; init; }

    /// <summary>Builds the event of the ledger.</summary>
    /// <param name="sessionId">The count session.</param>
    /// <returns>The event.</returns>
    public ScanEventInput ToEvent(Guid sessionId) => new()
    {
        ClientEventUuid = ClientEventUuid,
        DeviceUid = DeviceUid,
        SequenceNumber = SequenceNumber,
        ScannedAt = ScannedAt,
        Workflow = WmsScanWorkflows.InventoryCount,
        Operation = "burst",
        Payload = new ScanFlowData
        {
            SessionId = sessionId,
            DeviceUid = DeviceUid,
            BinCode = BinCode,
            Mode = Mode,
            Blind = Blind,
            Scans = Scans ?? [],
        },
    };
}
