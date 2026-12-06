// <copyright file="SalesRegisterVatDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The VAT of a sales register row for one rate.
/// </summary>
/// <param name="Rate">The VAT rate.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Tax">The tax amount.</param>
public sealed record SalesRegisterVatDto(
    [property: FixedScaleDecimal(2)] decimal Rate,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Tax);
