// <copyright file="StatutoryLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The choices and texts of the screens in one language.</summary>
public sealed record StatutoryLookupsDto
{
    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the accounting standards.</summary>
    public IReadOnlyList<StandardLookupDto> Standards { get; init; } = [];

    /// <summary>Gets the rounding modes.</summary>
    public IReadOnlyList<RoundingModeDto> RoundingModes { get; init; } = [];

    /// <summary>Gets the statuses.</summary>
    public IReadOnlyList<string> Statuses { get; init; } = [];

    /// <summary>Gets the fiscal years, newest first.</summary>
    public IReadOnlyList<FiscalYearRefDto> FiscalYears { get; init; } = [];

    /// <summary>Gets the report labels and messages.</summary>
    public IReadOnlyDictionary<string, WordingDto> Labels { get; init; } = new Dictionary<string, WordingDto>(StringComparer.Ordinal);

    /// <summary>Gets the narrative texts.</summary>
    public IReadOnlyList<NarrativeTemplateDto> NarrativeTemplates { get; init; } = [];

    /// <summary>Gets the ratios.</summary>
    public IReadOnlyList<RatioDefinitionDto> Ratios { get; init; } = [];

    /// <summary>Gets the parameters of the what-if simulation.</summary>
    public IReadOnlyList<string> WhatIfParameters { get; init; } = [];
}
