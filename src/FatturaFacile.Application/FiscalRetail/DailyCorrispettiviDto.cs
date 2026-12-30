// <copyright file="DailyCorrispettiviDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The takings of one day.</summary>
/// <param name="BusinessDate">The day.</param>
/// <param name="Timezone">The time zone of the company.</param>
/// <param name="Closed">Whether the totals are frozen.</param>
/// <param name="Rows">The totals by VAT rate.</param>
public sealed record DailyCorrispettiviDto(DateOnly BusinessDate, string Timezone, bool Closed, IReadOnlyList<CorrispettiviRowDto> Rows);
