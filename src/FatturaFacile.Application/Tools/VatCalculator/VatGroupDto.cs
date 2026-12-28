// <copyright file="VatGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The total of one rate, computed on the sum of the amounts and not on the rounded rows.</summary>
/// <param name="Rate">The VAT rate in percent.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Vat">The VAT.</param>
public sealed record VatGroupDto(decimal Rate, decimal Taxable, decimal Vat);
