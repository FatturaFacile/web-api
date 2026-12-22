// <copyright file="GelatoLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Pasteurization and churning lot DTO matching Laravel's "GelatoLotResource".
/// </summary>
public sealed record GelatoLotDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the lot code.</summary>
    [JsonPropertyName("lot_code")]
    public string LotCode { get; init; } = string.Empty;

    /// <summary>Gets or initializes the lot kind ("base", "flavor").</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets or initializes the method ("direct", "two_stage").</summary>
    [JsonPropertyName("method")]
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets or initializes the optional recipe identifier.</summary>
    [JsonPropertyName("recipe_id")]
    public Guid? RecipeId { get; init; }

    /// <summary>Gets or initializes the optional parent base lot identifier.</summary>
    [JsonPropertyName("parent_lot_id")]
    public Guid? ParentLotId { get; init; }

    /// <summary>Gets or initializes the status ("in_progress", "completed").</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes the operator user identifier.</summary>
    [JsonPropertyName("operator_id")]
    public Guid? OperatorId { get; init; }

    /// <summary>Gets or initializes the equipment name/code.</summary>
    [JsonPropertyName("equipment")]
    public string? Equipment { get; init; }

    /// <summary>Gets or initializes the mix weight in grams.</summary>
    [JsonPropertyName("mix_weight_grams")]
    public decimal MixWeightGrams { get; init; }

    /// <summary>Gets or initializes the mix volume in liters.</summary>
    [JsonPropertyName("mix_volume_liters")]
    public decimal MixVolumeLiters { get; init; }

    /// <summary>Gets or initializes the finished gelato volume in liters.</summary>
    [JsonPropertyName("gelato_volume_liters")]
    public decimal? GelatoVolumeLiters { get; init; }

    /// <summary>Gets or initializes the calculated overrun percentage.</summary>
    [JsonPropertyName("overrun_percent")]
    public decimal? OverrunPercent { get; init; }

    /// <summary>Gets or initializes the finished yield in grams.</summary>
    [JsonPropertyName("yield_grams")]
    public decimal? YieldGrams { get; init; }

    /// <summary>Gets or initializes the finished yield in tubs.</summary>
    [JsonPropertyName("yield_tubs")]
    public int? YieldTubs { get; init; }

    /// <summary>Gets or initializes when aging started.</summary>
    [JsonPropertyName("aged_since")]
    public DateTime? AgedSince { get; init; }

    /// <summary>Gets or initializes the aging duration in minutes.</summary>
    [JsonPropertyName("aging_minutes")]
    public int? AgingMinutes { get; init; }

    /// <summary>Gets or initializes the recorded HACCP thermal readings.</summary>
    [JsonPropertyName("haccp_readings")]
    public IReadOnlyList<GelatoHaccpReadingDto>? HaccpReadings { get; init; }

    /// <summary>Gets or initializes whether the HACCP curve passed.</summary>
    [JsonPropertyName("haccp_passed")]
    public bool? HaccpPassed { get; init; }

    /// <summary>Gets or initializes the HACCP finding codes.</summary>
    [JsonPropertyName("haccp_findings")]
    public IReadOnlyList<string>? HaccpFindings { get; init; }

    /// <summary>Gets or initializes when the lot started.</summary>
    [JsonPropertyName("started_at")]
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets or initializes when the lot completed.</summary>
    [JsonPropertyName("completed_at")]
    public DateTime? CompletedAt { get; init; }
}
