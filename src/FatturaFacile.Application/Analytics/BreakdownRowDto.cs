// <copyright file="BreakdownRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>One group of a breakdown.</summary>
/// <param name="Key">The key; <see langword="null"/> without one.</param>
/// <param name="Label">The name.</param>
/// <param name="Current">The amount of the year.</param>
/// <param name="Previous">The amount of the year before.</param>
/// <param name="ChangePercent">The change in percent.</param>
public sealed record BreakdownRowDto(string? Key, string? Label, string Current, string Previous, string? ChangePercent);
