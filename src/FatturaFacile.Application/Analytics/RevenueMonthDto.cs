// <copyright file="RevenueMonthDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A month against the same month one year earlier.</summary>
/// <param name="Month">The month, 1 to 12.</param>
/// <param name="Current">The revenue of the year.</param>
/// <param name="Previous">The revenue of the year before.</param>
/// <param name="ChangePercent">The change in percent.</param>
public sealed record RevenueMonthDto(int Month, string Current, string Previous, string? ChangePercent);
