// <copyright file="ScanSyncLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>An event of the offline queue of a terminal with its outcome.</summary>
public sealed record ScanSyncLogDto
{
    /// <summary>Gets the log row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the device.</summary>
    public Guid? DeviceId { get; init; }

    /// <summary>Gets the device identifier.</summary>
    public string DeviceUid { get; init; } = string.Empty;

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the client event.</summary>
    public string ClientEventUuid { get; init; } = string.Empty;

    /// <summary>Gets the sequence number.</summary>
    public long SequenceNumber { get; init; }

    /// <summary>Gets the flow.</summary>
    public string Workflow { get; init; } = string.Empty;

    /// <summary>Gets the operation.</summary>
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets the payload.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Payload { get; init; }

    /// <summary>Gets the outcome.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Result { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the conflict code.</summary>
    public string? ConflictCode { get; init; }

    /// <summary>Gets the conflict text.</summary>
    public string? ConflictMessage { get; init; }

    /// <summary>Gets when it was scanned.</summary>
    public DateTime ScannedAt { get; init; }

    /// <summary>Gets when it was applied.</summary>
    public DateTime? ProcessedAt { get; init; }

    /// <summary>Gets the supervisor.</summary>
    public Guid? ResolvedBy { get; init; }

    /// <summary>Gets when it was resolved.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets the decision.</summary>
    public string? Resolution { get; init; }

    /// <summary>Gets the note.</summary>
    public string? ResolutionNote { get; init; }

    /// <summary>Gets the policy that closed it by itself.</summary>
    public string? AutoResolutionPolicy { get; init; }
}
