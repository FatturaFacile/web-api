// <copyright file="RoundingModeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A rounding mode.</summary>
/// <param name="Value">The value.</param>
/// <param name="Scale">The decimals.</param>
public sealed record RoundingModeDto(string Value, int Scale);
