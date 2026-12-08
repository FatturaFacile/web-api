// <copyright file="ItalianVatPlafondMonitorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The erosion of the plafond of the declarations received in a year.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="AsOf">The date of the statuses.</param>
/// <param name="Declarations">The declarations by start of validity.</param>
/// <param name="Totals">The totals.</param>
public sealed record ItalianVatPlafondMonitorDto(int Year, DateOnly AsOf, IReadOnlyList<ItalianVatPlafondMonitorRowDto> Declarations, ItalianVatPlafondTotalsDto Totals);
