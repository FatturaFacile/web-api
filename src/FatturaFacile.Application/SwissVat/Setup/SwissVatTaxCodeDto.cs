// <copyright file="SwissVatTaxCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// A Swiss VAT tax code (Laravel "SwissVatTaxCodeResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="IsGlobal">Whether the code is shared by all tenants (and read-only).</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="RateType">The rate type.</param>
/// <param name="ExemptionType">The exemption type.</param>
/// <param name="RatePercent">The rate in percent, with two decimals.</param>
/// <param name="AfcBox">The box of the VAT form.</param>
/// <param name="IsBezugsteuer">Whether the code is an acquisition tax code.</param>
/// <param name="IsInputTaxDeductible">Whether the input tax of the code is deductible.</param>
/// <param name="SssSectorCode">The flat rate sector.</param>
/// <param name="EffectiveFrom">The first day the code applies.</param>
/// <param name="EffectiveTo">The last day the code applies.</param>
/// <param name="IsActive">Whether the code can be used.</param>
public sealed record SwissVatTaxCodeDto(
    Guid Id,
    bool IsGlobal,
    string Code,
    string Name,
    string? Description,
    string RateType,
    string ExemptionType,
    string RatePercent,
    string AfcBox,
    bool IsBezugsteuer,
    bool IsInputTaxDeductible,
    string? SssSectorCode,
    string EffectiveFrom,
    string? EffectiveTo,
    bool IsActive)
{
    /// <summary>
    /// Builds the response of a tax code.
    /// </summary>
    /// <param name="code">The tax code.</param>
    /// <returns>The response.</returns>
    public static SwissVatTaxCodeDto From(SwissVatTaxCode code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return new SwissVatTaxCodeDto(
            code.Id,
            code.TenantId is null,
            code.Code,
            code.Name,
            code.Description,
            code.RateType,
            code.ExemptionType,
            VatSettlementDto.Two(code.RatePercent),
            code.AfcBox,
            code.IsBezugsteuer,
            code.IsInputTaxDeductible,
            code.SssSectorCode,
            LedgerDateFormat.Day(code.EffectiveFrom),
            code.EffectiveTo is { } end ? LedgerDateFormat.Day(end) : null,
            code.IsActive);
    }
}
