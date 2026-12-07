// <copyright file="UsTaxCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The sales tax of a sale (Laravel "UsTaxController@calculate"): the tax of each jurisdiction and the totals.
/// </summary>
/// <param name="State">The state code.</param>
/// <param name="Date">The day of the sale.</param>
/// <param name="TaxableAmount">The amount of the goods.</param>
/// <param name="ShippingAmount">The shipping charge.</param>
/// <param name="CombinedRatePercent">The sum of the rates that are charged, with four decimals.</param>
/// <param name="TaxAmount">The total tax.</param>
/// <param name="TotalAmount">The goods, the shipping and the tax.</param>
/// <param name="Exempt">Whether every jurisdiction is exempted by a certificate.</param>
/// <param name="Nexus">Whether the tenant has a nexus in the state on the day.</param>
/// <param name="Breakdown">The tax of each jurisdiction.</param>
public sealed record UsTaxCalculationDto(
    string State,
    string Date,
    string TaxableAmount,
    string ShippingAmount,
    string CombinedRatePercent,
    string TaxAmount,
    string TotalAmount,
    bool Exempt,
    bool Nexus,
    IReadOnlyList<UsTaxCalculationLineDto> Breakdown);
