// <copyright file="TaxTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The totals of the line.</summary>
/// <param name="NetAmount">Net.</param>
/// <param name="VatAmount">VAT.</param>
/// <param name="GrossAmount">Gross.</param>
/// <param name="Currency">The currency.</param>
public sealed record TaxTotalsDto(
    decimal NetAmount,
    decimal VatAmount,
    decimal GrossAmount,
    string Currency);
