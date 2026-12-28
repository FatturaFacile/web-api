// <copyright file="SavedQueryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A saved query.</summary>
public sealed record SavedQueryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid OwnerId { get; init; }

    /// <summary>Gets the name of the owner.</summary>
    public string? OwnerName { get; init; }

    /// <summary>Gets a value indicating whether the caller owns it.</summary>
    public bool IsOwner { get; init; }

    /// <summary>Gets a value indicating whether the caller can change it.</summary>
    public bool CanEdit { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the dataset key.</summary>
    public string Dataset { get; init; } = string.Empty;

    /// <summary>Gets the specification.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string Spec { get; init; } = "{}";

    /// <summary>Gets the keys of the calculated measures.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string CalculatedMeasures { get; init; } = "[]";

    /// <summary>Gets the pivot layout.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Pivot { get; init; }

    /// <summary>Gets who can see it.</summary>
    public string Visibility { get; init; } = string.Empty;

    /// <summary>Gets how often a snapshot is due.</summary>
    public string? SnapshotFrequency { get; init; }

    /// <summary>Gets the day of the next snapshot.</summary>
    public DateOnly? NextSnapshotOn { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
