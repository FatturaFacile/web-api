// <copyright file="SwissVatConfigValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The settings of the Swiss VAT configuration of a tenant, as one value so that a partial update can be merged onto the stored
/// ones (or onto <see cref="Defaults"/> when nothing was stored yet).
/// </summary>
/// <param name="UidMwst">The VAT number (UID MWST), or <see langword="null"/>.</param>
/// <param name="AccountingMethod">The accounting method ("effective" or "saldosteuersatz").</param>
/// <param name="ConsiderationBasis">The consideration basis ("agreed" or "received").</param>
/// <param name="ReportingFrequency">The reporting frequency ("quarterly", "semiannual" or "monthly").</param>
/// <param name="SssRatePrimary">The primary flat rate in percent, or <see langword="null"/>.</param>
/// <param name="SssRateSecondary">The secondary flat rate in percent, or <see langword="null"/>.</param>
/// <param name="SssSectorPrimary">The sector of the primary flat rate, or <see langword="null"/>.</param>
/// <param name="SssSectorSecondary">The sector of the secondary flat rate, or <see langword="null"/>.</param>
/// <param name="RoundingMode">The rounding mode ("chf_005" or "standard_001").</param>
/// <param name="AutoDetectBezugsteuer">Whether purchases abroad are checked for the acquisition tax.</param>
/// <param name="BezugsteuerThresholdChf">The threshold (CHF) of that check.</param>
/// <param name="DefaultCurrency">The default currency (three letters).</param>
/// <param name="Canton">The canton, or <see langword="null"/>.</param>
/// <param name="GlAccountsJson">The JSON of the general ledger account mapping, or <see langword="null"/>.</param>
public sealed record SwissVatConfigValues(
    string? UidMwst,
    string AccountingMethod,
    string ConsiderationBasis,
    string ReportingFrequency,
    decimal? SssRatePrimary,
    decimal? SssRateSecondary,
    string? SssSectorPrimary,
    string? SssSectorSecondary,
    string RoundingMode,
    bool AutoDetectBezugsteuer,
    decimal BezugsteuerThresholdChf,
    string DefaultCurrency,
    string? Canton,
    string? GlAccountsJson)
{
    /// <summary>
    /// Gets the values of a tenant that never saved its configuration (Laravel "getOrDefault").
    /// </summary>
    public static SwissVatConfigValues Defaults { get; } = new(
        UidMwst: null,
        SwissVatVocabulary.AccountingEffective,
        SwissVatVocabulary.ConsiderationAgreed,
        SwissVatVocabulary.FrequencyQuarterly,
        SssRatePrimary: null,
        SssRateSecondary: null,
        SssSectorPrimary: null,
        SssSectorSecondary: null,
        SwissVatVocabulary.RoundingChf005,
        AutoDetectBezugsteuer: true,
        SwissVatVocabulary.DefaultBezugsteuerThreshold,
        SwissVatVocabulary.DefaultCurrency,
        Canton: null,
        GlAccountsJson: null);
}
