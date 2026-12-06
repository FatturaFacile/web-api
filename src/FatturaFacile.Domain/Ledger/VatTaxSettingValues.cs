// <copyright file="VatTaxSettingValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The attributes of the VAT settings of a tenant, applied as a whole by <see cref="VatTaxSetting.Apply"/>.
/// </summary>
/// <param name="Periodicity">The settlement periodicity (monthly, quarterly or semiannual), when chosen.</param>
/// <param name="Regime">The VAT regime.</param>
/// <param name="SssRate1">The first flat-rate percentage, when any.</param>
/// <param name="SssRate2">The second flat-rate percentage, when any.</param>
/// <param name="FlatTaxRatesJson">The flat tax rates as a JSON array or object, when any.</param>
/// <param name="FlatRateAdjustmentAccountId">The account of the flat-rate adjustment.</param>
/// <param name="AcquisitionTaxAccountId">The account of the acquisition tax.</param>
/// <param name="OutputVatAccountIds">The output VAT accounts.</param>
/// <param name="InputVatAccountIds">The input VAT accounts.</param>
/// <param name="SettlementAccountId">The VAT settlement account.</param>
/// <param name="InterestExpenseAccountId">The interest expense account.</param>
/// <param name="DeclarantTaxCode">The tax code of the declarant.</param>
/// <param name="DeclarantRoleCode">The role code of the declarant.</param>
/// <param name="CarryOverBelowMinimum">Whether a settlement below the minimum is carried over.</param>
/// <param name="MwstBasis">The Swiss VAT basis (agreed or received).</param>
/// <param name="LipeProrataPercent">The pro-rata percentage of the periodic liquidations.</param>
/// <param name="LipeAdvanceAmount">The advance of the periodic liquidations.</param>
public sealed record VatTaxSettingValues(
    string? Periodicity,
    string Regime,
    decimal? SssRate1,
    decimal? SssRate2,
    string? FlatTaxRatesJson,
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
    decimal LipeProrataPercent,
    decimal LipeAdvanceAmount);
