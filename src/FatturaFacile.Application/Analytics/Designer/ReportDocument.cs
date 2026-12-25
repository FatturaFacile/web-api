// <copyright file="ReportDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>The definition of a report as received or stored, before it is checked.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="Spec">The specification.</param>
/// <param name="Pivot">The pivot layout.</param>
/// <param name="CalculatedFields">The calculated measures.</param>
/// <param name="ConditionalFormatting">The formatting rules.</param>
/// <param name="ChartConfig">The chart.</param>
public sealed record ReportDocument(
    string? Dataset,
    JsonElement? Spec,
    JsonElement? Pivot = null,
    JsonElement? CalculatedFields = null,
    JsonElement? ConditionalFormatting = null,
    JsonElement? ChartConfig = null);
