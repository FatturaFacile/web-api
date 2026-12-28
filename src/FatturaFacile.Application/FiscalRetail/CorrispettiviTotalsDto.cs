// <copyright file="CorrispettiviTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The totals of a month.</summary>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
public sealed record CorrispettiviTotalsDto(decimal TotalNet, decimal TotalTax, decimal TotalGross);
