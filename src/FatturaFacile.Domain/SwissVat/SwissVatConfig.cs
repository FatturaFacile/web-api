// <copyright file="SwissVatConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The Swiss VAT configuration of a tenant (Laravel "SwissVatConfig", table "swiss_vat_configs"): at most one row per tenant.
/// </summary>
public sealed class SwissVatConfig : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the VAT number.
    /// </summary>
    public const int UidMaxLength = 32;

    /// <summary>
    /// The maximum length of a flat rate sector.
    /// </summary>
    public const int SectorMaxLength = 120;

    /// <summary>
    /// The maximum length of the canton.
    /// </summary>
    public const int CantonMaxLength = 4;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The smallest flat rate, in percent.
    /// </summary>
    public const decimal MinSssRate = 0.1m;

    /// <summary>
    /// The largest flat rate, in percent.
    /// </summary>
    public const decimal MaxSssRate = 10m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatConfig"/> class with settings.
    /// </summary>
    /// <param name="values">The settings.</param>
    public SwissVatConfig(SwissVatConfigValues values)
    {
        Revise(values);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatConfig"/> class for the persistence layer.
    /// </summary>
    private SwissVatConfig()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the VAT number (UID MWST).
    /// </summary>
    public string? UidMwst { get; private set; }

    /// <summary>
    /// Gets the accounting method.
    /// </summary>
    public string AccountingMethod { get; private set; } = SwissVatVocabulary.AccountingEffective;

    /// <summary>
    /// Gets the consideration basis.
    /// </summary>
    public string ConsiderationBasis { get; private set; } = SwissVatVocabulary.ConsiderationAgreed;

    /// <summary>
    /// Gets the reporting frequency.
    /// </summary>
    public string ReportingFrequency { get; private set; } = SwissVatVocabulary.FrequencyQuarterly;

    /// <summary>
    /// Gets the primary flat rate in percent.
    /// </summary>
    public decimal? SssRatePrimary { get; private set; }

    /// <summary>
    /// Gets the secondary flat rate in percent.
    /// </summary>
    public decimal? SssRateSecondary { get; private set; }

    /// <summary>
    /// Gets the sector of the primary flat rate.
    /// </summary>
    public string? SssSectorPrimary { get; private set; }

    /// <summary>
    /// Gets the sector of the secondary flat rate.
    /// </summary>
    public string? SssSectorSecondary { get; private set; }

    /// <summary>
    /// Gets the rounding mode.
    /// </summary>
    public string RoundingMode { get; private set; } = SwissVatVocabulary.RoundingChf005;

    /// <summary>
    /// Gets a value indicating whether purchases abroad are checked for the acquisition tax.
    /// </summary>
    public bool AutoDetectBezugsteuer { get; private set; } = true;

    /// <summary>
    /// Gets the threshold (CHF) of the acquisition tax check.
    /// </summary>
    public decimal BezugsteuerThresholdChf { get; private set; } = SwissVatVocabulary.DefaultBezugsteuerThreshold;

    /// <summary>
    /// Gets the default currency.
    /// </summary>
    public string DefaultCurrency { get; private set; } = SwissVatVocabulary.DefaultCurrency;

    /// <summary>
    /// Gets the canton.
    /// </summary>
    public string? Canton { get; private set; }

    /// <summary>
    /// Gets the JSON of the general ledger account mapping.
    /// </summary>
    public string? GlAccountsJson { get; private set; }

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Reads the settings as one value.
    /// </summary>
    /// <returns>The settings.</returns>
    public SwissVatConfigValues ToValues() => new(
        UidMwst,
        AccountingMethod,
        ConsiderationBasis,
        ReportingFrequency,
        SssRatePrimary,
        SssRateSecondary,
        SssSectorPrimary,
        SssSectorSecondary,
        RoundingMode,
        AutoDetectBezugsteuer,
        BezugsteuerThresholdChf,
        DefaultCurrency,
        Canton,
        GlAccountsJson);

    /// <summary>
    /// Replaces the settings.
    /// </summary>
    /// <param name="values">The settings.</param>
    /// <exception cref="ArgumentException">A value is not in its vocabulary or a flat rate is out of range.</exception>
    public void Revise(SwissVatConfigValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Check(SwissVatVocabulary.IsAccountingMethod(values.AccountingMethod), nameof(values.AccountingMethod));
        Check(SwissVatVocabulary.IsConsiderationBasis(values.ConsiderationBasis), nameof(values.ConsiderationBasis));
        Check(SwissVatVocabulary.IsReportingFrequency(values.ReportingFrequency), nameof(values.ReportingFrequency));
        Check(SwissVatVocabulary.IsRoundingMode(values.RoundingMode), nameof(values.RoundingMode));
        Check(IsRate(values.SssRatePrimary), nameof(values.SssRatePrimary));
        Check(IsRate(values.SssRateSecondary), nameof(values.SssRateSecondary));
        Check(values.BezugsteuerThresholdChf >= 0m, nameof(values.BezugsteuerThresholdChf));
        Check(values.DefaultCurrency?.Trim().Length == CurrencyLength, nameof(values.DefaultCurrency));
        UidMwst = CatalogText.Optional(values.UidMwst, UidMaxLength, nameof(values.UidMwst));
        AccountingMethod = values.AccountingMethod;
        ConsiderationBasis = values.ConsiderationBasis;
        ReportingFrequency = values.ReportingFrequency;
        SssRatePrimary = Round(values.SssRatePrimary);
        SssRateSecondary = Round(values.SssRateSecondary);
        SssSectorPrimary = CatalogText.Optional(values.SssSectorPrimary, SectorMaxLength, nameof(values.SssSectorPrimary));
        SssSectorSecondary = CatalogText.Optional(values.SssSectorSecondary, SectorMaxLength, nameof(values.SssSectorSecondary));
        RoundingMode = values.RoundingMode;
        AutoDetectBezugsteuer = values.AutoDetectBezugsteuer;
        BezugsteuerThresholdChf = Math.Round(values.BezugsteuerThresholdChf, 2, MidpointRounding.AwayFromZero);
        DefaultCurrency = CatalogText.Required(values.DefaultCurrency, CurrencyLength, nameof(values.DefaultCurrency)).ToUpperInvariant();
        Canton = CatalogText.Optional(values.Canton, CantonMaxLength, nameof(values.Canton));
        GlAccountsJson = string.IsNullOrWhiteSpace(values.GlAccountsJson) ? null : values.GlAccountsJson;
    }

    private static bool IsRate(decimal? rate) => rate is null or (>= MinSssRate and <= MaxSssRate);

    private static decimal? Round(decimal? rate) => rate is null ? null : Math.Round(rate.Value, 2, MidpointRounding.AwayFromZero);

    private static void Check(bool valid, string name)
    {
        if (!valid)
        {
            throw new ArgumentException("The value is not valid.", name);
        }
    }
}
