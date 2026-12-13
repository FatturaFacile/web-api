// <copyright file="ScanEventInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Workflows;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// One event a terminal submits.
/// </summary>
public sealed record ScanEventInput
{
    /// <summary>Gets the identifier the terminal gave the event; it makes replays harmless.</summary>
    public string? ClientEventUuid { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the position in the queue of the device.</summary>
    public long? SequenceNumber { get; init; }

    /// <summary>Gets when the code was scanned.</summary>
    public DateTime? ScannedAt { get; init; }

    /// <summary>Gets the flow.</summary>
    public string? Workflow { get; init; }

    /// <summary>Gets the operation; only "commit".</summary>
    public string? Operation { get; init; }

    /// <summary>Gets the data of the flow.</summary>
    public ScanFlowData? Payload { get; init; }
}
