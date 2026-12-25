// <copyright file="YearEndInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The input of a year-end adjustment.</summary>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Indicator">The indicator to bring to the median.</param>
/// <param name="Notes">The notes of the run.</param>
public sealed record YearEndInput(int? FiscalYear, string? Indicator, string? Notes);
