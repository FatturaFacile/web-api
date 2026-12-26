// <copyright file="SnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A snapshot. The figures are only present when one snapshot is read or taken.</summary>
public sealed record SnapshotDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the source type.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the source.</summary>
    public Guid SourceId { get; init; }

    /// <summary>Gets who took it.</summary>
    public Guid? TakenBy { get; init; }

    /// <summary>Gets the day of the figures.</summary>
    public DateOnly TakenOn { get; init; }

    /// <summary>Gets what took it.</summary>
    public string Trigger { get; init; } = string.Empty;

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why it failed.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the number of rows.</summary>
    public int RowCount { get; init; }

    /// <summary>Gets the figures.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Payload { get; init; }

    /// <summary>Gets when it was taken.</summary>
    public DateTime? CreatedAt { get; init; }
}
