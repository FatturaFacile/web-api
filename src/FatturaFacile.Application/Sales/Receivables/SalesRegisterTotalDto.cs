// <copyright file="SalesRegisterTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The totals of the sales register in one currency.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="Documents">The number of documents.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The tax total.</param>
/// <param name="TotalGross">The gross total.</param>
public sealed record SalesRegisterTotalDto(
    string Currency,
    int Documents,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross);
