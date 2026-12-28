// <copyright file="HiveInspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// An inspection of a hive.
/// </summary>
public sealed record HiveInspectionDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the hive identifier.</summary>
    public Guid HiveId { get; init; }

    /// <summary>Gets or initializes the apiary identifier.</summary>
    public Guid ApiaryId { get; init; }

    /// <summary>Gets or initializes the instant of the inspection.</summary>
    public DateTime InspectedAt { get; init; }

    /// <summary>Gets or initializes the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets or initializes the weather note.</summary>
    public string? Weather { get; init; }

    /// <summary>Gets or initializes the temperature.</summary>
    public decimal? TemperatureC { get; init; }

    /// <summary>Gets or initializes a value indicating whether the queen was seen.</summary>
    public bool QueenSeen { get; init; }

    /// <summary>Gets or initializes a value indicating whether eggs were present.</summary>
    public bool EggsPresent { get; init; }

    /// <summary>Gets or initializes a value indicating whether larvae were present.</summary>
    public bool LarvaePresent { get; init; }

    /// <summary>Gets or initializes a value indicating whether capped brood was present.</summary>
    public bool CappedBroodPresent { get; init; }

    /// <summary>Gets or initializes the brood frames.</summary>
    public int BroodFrames { get; init; }

    /// <summary>Gets or initializes the store frames.</summary>
    public int StoreFrames { get; init; }

    /// <summary>Gets or initializes the supers placed.</summary>
    public int SupersAdded { get; init; }

    /// <summary>Gets or initializes the supers removed.</summary>
    public int SupersRemoved { get; init; }

    /// <summary>Gets or initializes the swarm cells found.</summary>
    public int SwarmCellsFound { get; init; }

    /// <summary>Gets or initializes the swarm cells destroyed.</summary>
    public int SwarmCellsDestroyed { get; init; }

    /// <summary>Gets or initializes the feeding type.</summary>
    public string? FeedingType { get; init; }

    /// <summary>Gets or initializes the feeding weight.</summary>
    public decimal? FeedingKg { get; init; }

    /// <summary>Gets or initializes the strength score.</summary>
    public int? StrengthScore { get; init; }

    /// <summary>Gets or initializes the observations.</summary>
    public string? Observations { get; init; }

    /// <summary>Gets or initializes the alerts raised.</summary>
    public IReadOnlyList<string> Alerts { get; init; } = [];
}
