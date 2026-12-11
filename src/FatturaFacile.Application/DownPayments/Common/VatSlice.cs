// <copyright file="VatSlice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The part of a document at one VAT rate.
/// </summary>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="Net">The net.</param>
/// <param name="Vat">The VAT of the net at the rate, rounded to the cent.</param>
/// <param name="Gross">The net plus the VAT.</param>
public sealed record VatSlice(
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: FixedScaleDecimal(2)] decimal Net,
    [property: FixedScaleDecimal(2)] decimal Vat,
    [property: FixedScaleDecimal(2)] decimal Gross);
