// <copyright file="TaxCreditDrawerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The drawer of the tax credits (cassetto crediti tributari).</summary>
/// <param name="Credits">The usable credits, oldest first.</param>
/// <param name="Totals">The totals.</param>
public sealed record TaxCreditDrawerDto(IReadOnlyList<TaxCreditDto> Credits, TaxCreditTotalsDto Totals);
