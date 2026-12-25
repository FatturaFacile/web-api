// <copyright file="EligibilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The dimensional threshold check.</summary>
public record EligibilityDto
{
    /// <summary>Gets the recommended standard.</summary>
    public string RecommendedStandard { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the chosen standard may be used.</summary>
    public bool ChosenAllowed { get; init; }

    /// <summary>Gets the thresholds exceeded.</summary>
    public IReadOnlyList<string> Exceeded { get; init; } = [];

    /// <summary>Gets the thresholds.</summary>
    public EligibilityLimitsDto Limits { get; init; } = new("0", "0", 0);

    /// <summary>Gets the key of the explanation.</summary>
    public string MessageKey { get; init; } = string.Empty;

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<EligibilityWarningDto> Warnings { get; init; } = [];

    /// <summary>Gets the statements the standard requires.</summary>
    public IReadOnlyList<string> RequiredStatements { get; init; } = [];

    /// <summary>Gets the size figures.</summary>
    public EntityMetricsDto Metrics { get; init; } = new("0", "0", "0");
}
