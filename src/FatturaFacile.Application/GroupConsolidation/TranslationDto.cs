// <copyright file="TranslationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The translation of an entity.</summary>
public sealed record TranslationDto
{
    /// <summary>Gets the entity.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the entity name.</summary>
    public string NodeName { get; init; } = string.Empty;

    /// <summary>Gets the local currency.</summary>
    public string LocalCurrency { get; init; } = string.Empty;

    /// <summary>Gets the presentation currency.</summary>
    public string PresentationCurrency { get; init; } = string.Empty;

    /// <summary>Gets the closing rate.</summary>
    public string ClosingRate { get; init; } = string.Empty;

    /// <summary>Gets the average rate.</summary>
    public string AverageRate { get; init; } = string.Empty;

    /// <summary>Gets the historical rate.</summary>
    public string HistoricalRate { get; init; } = string.Empty;

    /// <summary>Gets the opening rate.</summary>
    public string? OpeningRate { get; init; }

    /// <summary>Gets the assets.</summary>
    public string AssetsTranslated { get; init; } = string.Empty;

    /// <summary>Gets the liabilities.</summary>
    public string LiabilitiesTranslated { get; init; } = string.Empty;

    /// <summary>Gets the equity.</summary>
    public string EquityTranslated { get; init; } = string.Empty;

    /// <summary>Gets the result.</summary>
    public string NetIncomeTranslated { get; init; } = string.Empty;

    /// <summary>Gets the net assets.</summary>
    public string NetAssetsClosing { get; init; } = string.Empty;

    /// <summary>Gets the translation difference.</summary>
    public string Cta { get; init; } = string.Empty;

    /// <summary>Gets the rows, when asked for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TranslationLineDto>? Lines { get; init; }
}
