// <copyright file="VatTaxSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The VAT settings of a tenant (table "vat_tax_settings", Laravel "VatTaxSetting"): periodicity, regime, the accounts the
/// settlement uses and the data of the declarant. One row per tenant, created by the first update.
/// </summary>
public sealed class VatTaxSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the periodicity, the regime and the VAT basis.
    /// </summary>
    public const int CodeMaxLength = 30;

    /// <summary>
    /// The maximum length of the tax code of the declarant.
    /// </summary>
    public const int DeclarantTaxCodeMaxLength = 16;

    /// <summary>
    /// The maximum length of the role code of the declarant.
    /// </summary>
    public const int DeclarantRoleCodeMaxLength = 2;

    /// <summary>
    /// The highest flat-rate percentage.
    /// </summary>
    public const decimal MaxFlatRate = 20m;

    /// <summary>
    /// The pro-rata percentage of a setting that is not configured.
    /// </summary>
    public const decimal DefaultProrata = 100m;

    private readonly List<string> _outputVatAccountIds = [];
    private readonly List<string> _inputVatAccountIds = [];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the settlement periodicity, when chosen.
    /// </summary>
    public string? Periodicity { get; private set; }

    /// <summary>
    /// Gets the VAT regime.
    /// </summary>
    public string Regime { get; private set; } = VatPeriodicities.RegimeEffective;

    /// <summary>
    /// Gets the first flat-rate percentage.
    /// </summary>
    public decimal? SssRate1 { get; private set; }

    /// <summary>
    /// Gets the second flat-rate percentage.
    /// </summary>
    public decimal? SssRate2 { get; private set; }

    /// <summary>
    /// Gets the flat tax rates as a stored JSON array or object.
    /// </summary>
    public string? FlatTaxRatesJson { get; private set; }

    /// <summary>
    /// Gets the account of the flat-rate adjustment.
    /// </summary>
    public Guid? FlatRateAdjustmentAccountId { get; private set; }

    /// <summary>
    /// Gets the account of the acquisition tax.
    /// </summary>
    public Guid? AcquisitionTaxAccountId { get; private set; }

    /// <summary>
    /// Gets the output VAT accounts.
    /// </summary>
    public IReadOnlyList<string> OutputVatAccountIds => _outputVatAccountIds.AsReadOnly();

    /// <summary>
    /// Gets the input VAT accounts.
    /// </summary>
    public IReadOnlyList<string> InputVatAccountIds => _inputVatAccountIds.AsReadOnly();

    /// <summary>
    /// Gets the VAT settlement account.
    /// </summary>
    public Guid? SettlementAccountId { get; private set; }

    /// <summary>
    /// Gets the interest expense account.
    /// </summary>
    public Guid? InterestExpenseAccountId { get; private set; }

    /// <summary>
    /// Gets the tax code of the declarant.
    /// </summary>
    public string? DeclarantTaxCode { get; private set; }

    /// <summary>
    /// Gets the role code of the declarant.
    /// </summary>
    public string? DeclarantRoleCode { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a settlement below the minimum is carried over.
    /// </summary>
    public bool CarryOverBelowMinimum { get; private set; } = true;

    /// <summary>
    /// Gets the Swiss VAT basis.
    /// </summary>
    public string MwstBasis { get; private set; } = VatPeriodicities.BasisAgreed;

    /// <summary>
    /// Gets the pro-rata percentage of the periodic liquidations.
    /// </summary>
    public decimal LipeProrataPercent { get; private set; } = DefaultProrata;

    /// <summary>
    /// Gets the advance of the periodic liquidations.
    /// </summary>
    public decimal LipeAdvanceAmount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Gets the current attributes, to change some of them and apply the result.
    /// </summary>
    /// <returns>The attributes.</returns>
    public VatTaxSettingValues ToValues() => new(
        Periodicity,
        Regime,
        SssRate1,
        SssRate2,
        FlatTaxRatesJson,
        FlatRateAdjustmentAccountId,
        AcquisitionTaxAccountId,
        OutputVatAccountIds,
        InputVatAccountIds,
        SettlementAccountId,
        InterestExpenseAccountId,
        DeclarantTaxCode,
        DeclarantRoleCode,
        CarryOverBelowMinimum,
        MwstBasis,
        LipeProrataPercent,
        LipeAdvanceAmount);

    /// <summary>
    /// Replaces every attribute of the setting.
    /// </summary>
    /// <param name="values">The attributes.</param>
    /// <exception cref="ArgumentException">A value is outside the accepted vocabulary or range.</exception>
    public void Apply(VatTaxSettingValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        EnsureAccepted(values.Periodicity, VatPeriodicities.All, allowNull: true, nameof(values));
        EnsureAccepted(values.Regime, VatPeriodicities.Regimes, allowNull: false, nameof(values));
        EnsureAccepted(values.MwstBasis, VatPeriodicities.Bases, allowNull: false, nameof(values));
        EnsureRate(values.SssRate1);
        EnsureRate(values.SssRate2);
        EnsurePercent(values.LipeProrataPercent);
        if (values.LipeAdvanceAmount < 0)
        {
            throw new ArgumentException("The advance cannot be negative.", nameof(values));
        }

        Periodicity = values.Periodicity;
        Regime = values.Regime;
        SssRate1 = Round(values.SssRate1);
        SssRate2 = Round(values.SssRate2);
        FlatTaxRatesJson = string.IsNullOrWhiteSpace(values.FlatTaxRatesJson) ? null : values.FlatTaxRatesJson;
        FlatRateAdjustmentAccountId = values.FlatRateAdjustmentAccountId;
        AcquisitionTaxAccountId = values.AcquisitionTaxAccountId;
        // Copied first: the values of "ToValues" are views of these very lists.
        string[] outputs = [.. values.OutputVatAccountIds];
        string[] inputs = [.. values.InputVatAccountIds];
        _outputVatAccountIds.Clear();
        _outputVatAccountIds.AddRange(outputs);
        _inputVatAccountIds.Clear();
        _inputVatAccountIds.AddRange(inputs);
        SettlementAccountId = values.SettlementAccountId;
        InterestExpenseAccountId = values.InterestExpenseAccountId;
        DeclarantTaxCode = CatalogText.Optional(values.DeclarantTaxCode, DeclarantTaxCodeMaxLength, nameof(values));
        DeclarantRoleCode = CatalogText.Optional(values.DeclarantRoleCode, DeclarantRoleCodeMaxLength, nameof(values));
        CarryOverBelowMinimum = values.CarryOverBelowMinimum;
        MwstBasis = values.MwstBasis;
        LipeProrataPercent = Round(values.LipeProrataPercent);
        LipeAdvanceAmount = Round(values.LipeAdvanceAmount);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal? Round(decimal? value) => value is null ? null : Round(value.Value);

    private static void EnsureAccepted(string? value, IReadOnlyList<string> allowed, bool allowNull, string parameterName)
    {
        if (value is null ? !allowNull : !allowed.Contains(value, StringComparer.Ordinal))
        {
            throw new ArgumentException("The value is not accepted.", parameterName);
        }
    }

    private static void EnsureRate(decimal? rate)
    {
        if (rate is < 0 or > MaxFlatRate)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), rate, "A flat rate is between 0 and 20.");
        }
    }

    private static void EnsurePercent(decimal percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "A percentage is between 0 and 100.");
        }
    }
}
