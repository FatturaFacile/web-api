// <copyright file="VatRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The figures of one amount.</summary>
/// <param name="Rate">The VAT rate in percent.</param>
/// <param name="Net">The net amount.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">The amount including VAT; always net plus VAT.</param>
public sealed record VatRowDto(decimal Rate, decimal Net, decimal Vat, decimal Gross);
