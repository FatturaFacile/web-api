// <copyright file="Lex398MonitorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>The commercial income of a year against its ceiling.</summary>
/// <param name="Enabled">Whether the company keeps the register.</param>
/// <param name="Year">The year.</param>
/// <param name="CommercialIncome">The income of the year.</param>
/// <param name="Ceiling">The ceiling, when configured.</param>
/// <param name="WarningPercent">The warning share, when configured.</param>
/// <param name="UsedPercent">The share of the ceiling used.</param>
/// <param name="Remaining">What is left below the ceiling.</param>
/// <param name="Status">not_configured, within_ceiling, warning or exceeded.</param>
/// <param name="Source">The legal source of the ceiling.</param>
public sealed record Lex398MonitorDto(
    bool Enabled,
    int Year,
    decimal CommercialIncome,
    decimal? Ceiling,
    decimal? WarningPercent,
    decimal? UsedPercent,
    decimal? Remaining,
    string Status,
    string? Source);
