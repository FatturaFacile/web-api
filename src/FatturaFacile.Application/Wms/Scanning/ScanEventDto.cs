// <copyright file="ScanEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// A logged scan.
/// </summary>
public sealed record ScanEventDto
{
    /// <summary>Gets the event.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the device.</summary>
    public Guid? DeviceId { get; init; }

    /// <summary>Gets the device name.</summary>
    public string? DeviceName { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the flow.</summary>
    public string Workflow { get; init; } = string.Empty;

    /// <summary>Gets the step.</summary>
    public string? Step { get; init; }

    /// <summary>Gets the operation.</summary>
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets the scanned text.</summary>
    public string RawScan { get; init; } = string.Empty;

    /// <summary>Gets the symbology.</summary>
    public string? Symbology { get; init; }

    /// <summary>Gets the kind of code.</summary>
    public string? ScanKind { get; init; }

    /// <summary>Gets the kind of record.</summary>
    public string? ResolvedType { get; init; }

    /// <summary>Gets the decoded attributes.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Parsed { get; init; }

    /// <summary>Gets the signal.</summary>
    public string Signal { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the text.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets the processing time.</summary>
    public int? LatencyMs { get; init; }

    /// <summary>Gets the client event.</summary>
    public string? ClientEventUuid { get; init; }

    /// <summary>Gets when the code was scanned.</summary>
    public DateTime ScannedAt { get; init; }
}
