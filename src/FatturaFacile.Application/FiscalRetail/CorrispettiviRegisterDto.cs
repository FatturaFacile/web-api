// <copyright file="CorrispettiviRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The register of a month.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="Timezone">The time zone of the company.</param>
/// <param name="Rows">One row per day and VAT rate.</param>
/// <param name="Totals">The totals.</param>
public sealed record CorrispettiviRegisterDto(int Year, int Month, string Timezone, IReadOnlyList<CorrispettiviRowDto> Rows, CorrispettiviTotalsDto Totals);
