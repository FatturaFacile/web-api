// <copyright file="RatioReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The definition of a financial ratio (reference data).</summary>
/// <param name="Code">The code.</param>
/// <param name="Family">IT, CH or ALL.</param>
/// <param name="Unit">percent, ratio or amount.</param>
/// <param name="Direction">Whether the threshold is a minimum or a maximum.</param>
/// <param name="WarningThreshold">The warning threshold.</param>
/// <param name="CriticalThreshold">The critical threshold.</param>
/// <param name="IsCrisisIndicator">Whether it is a crisis indicator.</param>
/// <param name="SortOrder">The position.</param>
public sealed record RatioReference(
    string Code,
    string Family,
    string Unit,
    string? Direction,
    System.Text.Json.JsonElement? WarningThreshold,
    System.Text.Json.JsonElement? CriticalThreshold,
    bool IsCrisisIndicator,
    int SortOrder);
