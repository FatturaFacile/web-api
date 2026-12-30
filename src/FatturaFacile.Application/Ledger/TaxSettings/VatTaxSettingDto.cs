// <copyright file="VatTaxSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// The VAT settings of the tenant (Laravel "VatTaxSettingResource"); a tenant that never saved them gets the defaults.
/// </summary>
/// <param name="Periodicity">The settlement periodicity, when chosen.</param>
/// <param name="Regime">The VAT regime.</param>
/// <param name="SssRate1">The first flat-rate percentage with two decimals, when any.</param>
/// <param name="SssRate2">The second flat-rate percentage with two decimals, when any.</param>
/// <param name="FlatTaxRates">The flat tax rates, a JSON array or object.</param>
/// <param name="FlatRateAdjustmentAccountId">The account of the flat-rate adjustment.</param>
/// <param name="AcquisitionTaxAccountId">The account of the acquisition tax.</param>
/// <param name="OutputVatAccountIds">The output VAT accounts.</param>
/// <param name="InputVatAccountIds">The input VAT accounts.</param>
/// <param name="SettlementAccountId">The VAT settlement account.</param>
/// <param name="InterestExpenseAccountId">The interest expense account.</param>
/// <param name="DeclarantTaxCode">The tax code of the declarant.</param>
/// <param name="DeclarantRoleCode">The role code of the declarant.</param>
/// <param name="CarryOverBelowMinimum">Whether a settlement below the minimum is carried over.</param>
/// <param name="MwstBasis">The Swiss VAT basis.</param>
/// <param name="LipeProrataPercent">The pro-rata percentage with two decimals.</param>
/// <param name="LipeAdvanceAmount">The advance with two decimals.</param>
public sealed record VatTaxSettingDto(
    string? Periodicity,
    string Regime,
    [property: JsonPropertyName("sss_rate_1")] string? SssRate1,
    [property: JsonPropertyName("sss_rate_2")] string? SssRate2,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string FlatTaxRates,
    Guid? FlatRateAdjustmentAccountId,
    Guid? AcquisitionTaxAccountId,
    IReadOnlyList<string> OutputVatAccountIds,
    IReadOnlyList<string> InputVatAccountIds,
    Guid? SettlementAccountId,
    Guid? InterestExpenseAccountId,
    string? DeclarantTaxCode,
    string? DeclarantRoleCode,
    bool CarryOverBelowMinimum,
    string MwstBasis,
    string LipeProrataPercent,
    string LipeAdvanceAmount);
