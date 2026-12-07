// <copyright file="UsTaxCalculationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The tax of a sale in one jurisdiction.
/// </summary>
/// <param name="JurisdictionId">The jurisdiction.</param>
/// <param name="Code">The code of the jurisdiction.</param>
/// <param name="Name">The name of the jurisdiction.</param>
/// <param name="Level">The level of the jurisdiction.</param>
/// <param name="RatePercent">The rate in percent, with four decimals.</param>
/// <param name="AppliesToShipping">Whether the rate applies to the shipping charge.</param>
/// <param name="Exempt">Whether an exemption certificate of the customer removes the tax of the jurisdiction.</param>
/// <param name="ExemptionCertificateId">The certificate that exempts the sale.</param>
/// <param name="TaxOnGoods">The tax on the goods.</param>
/// <param name="TaxOnShipping">The tax on the shipping charge.</param>
/// <param name="TaxAmount">The tax of the jurisdiction.</param>
public sealed record UsTaxCalculationLineDto(
    Guid JurisdictionId,
    string Code,
    string Name,
    string Level,
    string RatePercent,
    bool AppliesToShipping,
    bool Exempt,
    Guid? ExemptionCertificateId,
    string TaxOnGoods,
    string TaxOnShipping,
    string TaxAmount);
