// <copyright file="VatTaxSettingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Builds the API representation of the VAT settings.
/// </summary>
public static class VatTaxSettingPresenter
{
    /// <summary>
    /// The flat tax rates of a setting that has none.
    /// </summary>
    public const string NoFlatRates = "[]";

    /// <summary>
    /// Builds the representation of a stored setting.
    /// </summary>
    /// <param name="setting">The setting, or <see langword="null"/> when the tenant never saved one (the defaults apply).</param>
    /// <returns>The representation.</returns>
    public static VatTaxSettingDto ToDto(VatTaxSetting? setting)
    {
        var values = (setting ?? new VatTaxSetting()).ToValues();
        return new VatTaxSettingDto(
            values.Periodicity,
            values.Regime,
            Format(values.SssRate1),
            Format(values.SssRate2),
            string.IsNullOrWhiteSpace(values.FlatTaxRatesJson) ? NoFlatRates : values.FlatTaxRatesJson,
            values.FlatRateAdjustmentAccountId,
            values.AcquisitionTaxAccountId,
            values.OutputVatAccountIds,
            values.InputVatAccountIds,
            values.SettlementAccountId,
            values.InterestExpenseAccountId,
            values.DeclarantTaxCode,
            values.DeclarantRoleCode,
            values.CarryOverBelowMinimum,
            values.MwstBasis,
            values.LipeProrataPercent.ToString("F2", CultureInfo.InvariantCulture),
            values.LipeAdvanceAmount.ToString("F2", CultureInfo.InvariantCulture));
    }

    private static string? Format(decimal? value) => value?.ToString("F2", CultureInfo.InvariantCulture);
}
