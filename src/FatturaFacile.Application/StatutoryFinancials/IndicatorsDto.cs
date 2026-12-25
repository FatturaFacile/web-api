// <copyright file="IndicatorsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The ratios and crisis indicators of a dossier.</summary>
public sealed record IndicatorsDto
{
    /// <summary>Gets the ratios.</summary>
    public IReadOnlyList<IndicatorDto> Indicators { get; init; } = [];

    /// <summary>Gets the worst status of the crisis indicators.</summary>
    public string AlertLevel { get; init; } = "ok";

    /// <summary>Gets the alerts.</summary>
    public IReadOnlyList<IndicatorAlertDto> Alerts { get; init; } = [];

    /// <summary>Gets the debt service coverage.</summary>
    public DscrDto Dscr { get; init; } = new();

    /// <summary>Gets the simulation parameters used.</summary>
    public IReadOnlyDictionary<string, string> WhatIf { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the figures behind the ratios.</summary>
    public IReadOnlyDictionary<string, string> Inputs { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
