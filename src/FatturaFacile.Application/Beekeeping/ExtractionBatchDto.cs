// <copyright file="ExtractionBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// An extraction batch with its quality figures and, when loaded, its intakes and jarring runs.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="LotCode">The lot code.</param>
/// <param name="ExtractedOn">The extraction date.</param>
/// <param name="BotanicalOrigin">The botanical origin.</param>
/// <param name="ExtractedKg">The extracted honey.</param>
/// <param name="HivesHarvested">The harvested hives.</param>
/// <param name="YieldPerHiveKg">The yield per hive.</param>
/// <param name="TankCode">The maturation tank.</param>
/// <param name="DecantedOn">The decanting date.</param>
/// <param name="MoisturePct">The moisture.</param>
/// <param name="HmfMgKg">The HMF.</param>
/// <param name="MoistureStatus">The moisture status.</param>
/// <param name="HmfStatus">The HMF status.</param>
/// <param name="QualityWarnings">The warning codes.</param>
/// <param name="IsMarketable">Whether the honey may be sold as honey.</param>
/// <param name="OrganolepticNotes">The organoleptic notes.</param>
/// <param name="ProcessNotes">The process notes.</param>
/// <param name="JarredKg">The jarred honey.</param>
public sealed record ExtractionBatchDto(
    Guid Id,
    string LotCode,
    DateOnly ExtractedOn,
    string BotanicalOrigin,
    decimal ExtractedKg,
    int HivesHarvested,
    decimal? YieldPerHiveKg,
    string? TankCode,
    DateOnly? DecantedOn,
    decimal? MoisturePct,
    decimal? HmfMgKg,
    string MoistureStatus,
    string HmfStatus,
    IReadOnlyList<string> QualityWarnings,
    bool IsMarketable,
    string? OrganolepticNotes,
    string? ProcessNotes,
    decimal JarredKg)
{
    /// <summary>Gets or initializes the intakes; omitted on the list.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SuperIntakeDto>? Intakes { get; init; }

    /// <summary>Gets or initializes the jarring runs.</summary>
    public IReadOnlyList<JarringRunDto> JarringRuns { get; init; } = [];
}
