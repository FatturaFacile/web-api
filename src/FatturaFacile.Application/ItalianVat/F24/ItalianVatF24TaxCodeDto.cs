// <copyright file="ItalianVatF24TaxCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Due and paid of one tax code.
/// </summary>
/// <param name="TaxCode">The codice tributo.</param>
/// <param name="Due">The amount due.</param>
/// <param name="Paid">The amount paid.</param>
/// <param name="Difference">Due less paid.</param>
public sealed record ItalianVatF24TaxCodeDto(
    string TaxCode,
    [property: FixedScaleDecimal(2)] decimal Due,
    [property: FixedScaleDecimal(2)] decimal Paid,
    [property: FixedScaleDecimal(2)] decimal Difference);
