// <copyright file="FiscalRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.FiscalRates;

/// <summary>An official fiscal depreciation rate; the rates are decimal strings (Laravel "FiscalDepreciationRateResource").</summary>
public sealed record FiscalRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the regime code.</summary>
    public string RegimeCode { get; init; } = string.Empty;

    /// <summary>Gets the sector code.</summary>
    public string SectorCode { get; init; } = string.Empty;

    /// <summary>Gets the sector name.</summary>
    public string SectorName { get; init; } = string.Empty;

    /// <summary>Gets the category code.</summary>
    public string CategoryCode { get; init; } = string.Empty;

    /// <summary>Gets the category name.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Gets the category name in the requested locale.</summary>
    public string LocalizedCategoryName { get; init; } = string.Empty;

    /// <summary>Gets the declining balance rate in percent.</summary>
    public string? DecliningRatePercent { get; init; }

    /// <summary>Gets the straight line rate in percent.</summary>
    public string? LinearRatePercent { get; init; }

    /// <summary>Gets a value indicating whether the first year takes half the rate.</summary>
    public bool FirstYearHalfRate { get; init; }

    /// <summary>Gets a value indicating whether the asset can be expensed at once.</summary>
    public bool ImmediateExpensingAllowed { get; init; }

    /// <summary>Gets the threshold of the immediate expensing.</summary>
    public string? ImmediateExpensingThreshold { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; init; }

    /// <summary>Gets the translations of the category name.</summary>
    public JsonElement? Translations { get; init; }
}
