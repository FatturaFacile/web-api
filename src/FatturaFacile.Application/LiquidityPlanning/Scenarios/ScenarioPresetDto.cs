// <copyright file="ScenarioPresetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>A built-in what-if preset; the name and the description are translation keys of the seeded dictionary.</summary>
public sealed record ScenarioPresetDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the name.</summary>
    public string NameKey { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the description.</summary>
    public string DescriptionKey { get; init; } = string.Empty;

    /// <summary>Gets the levers.</summary>
    public LeversDto Levers { get; init; } = new();
}
