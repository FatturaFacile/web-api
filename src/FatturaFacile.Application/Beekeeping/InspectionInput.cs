// <copyright file="InspectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The observations of an inspection; absent values keep the figures of the hive.
/// </summary>
public sealed record InspectionInput
{
    /// <summary>Gets or initializes the instant of the inspection; now when absent.</summary>
    public Optional<DateTime?> InspectedAt { get; init; }

    /// <summary>Gets or initializes the weather note.</summary>
    public Optional<string?> Weather { get; init; }

    /// <summary>Gets or initializes the temperature.</summary>
    public Optional<decimal?> TemperatureC { get; init; }

    /// <summary>Gets or initializes whether the queen was seen.</summary>
    public Optional<bool?> QueenSeen { get; init; }

    /// <summary>Gets or initializes whether eggs were present.</summary>
    public Optional<bool?> EggsPresent { get; init; }

    /// <summary>Gets or initializes whether larvae were present.</summary>
    public Optional<bool?> LarvaePresent { get; init; }

    /// <summary>Gets or initializes whether capped brood was present.</summary>
    public Optional<bool?> CappedBroodPresent { get; init; }

    /// <summary>Gets or initializes the brood frames.</summary>
    public Optional<int?> BroodFrames { get; init; }

    /// <summary>Gets or initializes the store frames.</summary>
    public Optional<int?> StoreFrames { get; init; }

    /// <summary>Gets or initializes the supers placed.</summary>
    public Optional<int?> SupersAdded { get; init; }

    /// <summary>Gets or initializes the supers removed.</summary>
    public Optional<int?> SupersRemoved { get; init; }

    /// <summary>Gets or initializes the swarm cells found.</summary>
    public Optional<int?> SwarmCellsFound { get; init; }

    /// <summary>Gets or initializes the swarm cells destroyed.</summary>
    public Optional<int?> SwarmCellsDestroyed { get; init; }

    /// <summary>Gets or initializes the feeding type.</summary>
    public Optional<string?> FeedingType { get; init; }

    /// <summary>Gets or initializes the feeding weight.</summary>
    public Optional<decimal?> FeedingKg { get; init; }

    /// <summary>Gets or initializes the strength score.</summary>
    public Optional<int?> StrengthScore { get; init; }

    /// <summary>Gets or initializes the observations.</summary>
    public Optional<string?> Observations { get; init; }
}
