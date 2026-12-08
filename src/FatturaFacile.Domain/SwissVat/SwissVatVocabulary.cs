// <copyright file="SwissVatVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The vocabulary of the Swiss VAT module (Laravel module "SwissVat"): the accounting methods, the rate and exemption types of
/// the tax codes and the input tax adjustment types with the box of the Federal Tax Administration form and the legal basis each
/// of them is reported under.
/// </summary>
public static class SwissVatVocabulary
{
    /// <summary>
    /// The effective method: the VAT is settled on the real input and output tax.
    /// </summary>
    public const string AccountingEffective = "effective";

    /// <summary>
    /// The flat rate (Saldosteuersatz) method.
    /// </summary>
    public const string AccountingSaldosteuersatz = "saldosteuersatz";

    /// <summary>
    /// The agreed consideration basis (accrual).
    /// </summary>
    public const string ConsiderationAgreed = "agreed";

    /// <summary>
    /// The received consideration basis (cash).
    /// </summary>
    public const string ConsiderationReceived = "received";

    /// <summary>
    /// The quarterly reporting frequency.
    /// </summary>
    public const string FrequencyQuarterly = "quarterly";

    /// <summary>
    /// The CHF rounding to five centimes.
    /// </summary>
    public const string RoundingChf005 = "chf_005";

    /// <summary>
    /// The standard rounding to one centime.
    /// </summary>
    public const string RoundingStandard = "standard_001";

    /// <summary>
    /// The default currency of the module.
    /// </summary>
    public const string DefaultCurrency = "CHF";

    /// <summary>
    /// The default threshold (CHF) above which a purchase abroad is checked for the acquisition tax.
    /// </summary>
    public const decimal DefaultBezugsteuerThreshold = 10000m;

    /// <summary>
    /// The adjustment type of the private use of a business asset (Art. 31 MWSTG).
    /// </summary>
    public const string AdjustmentAutoconsumo = "autoconsumo";

    /// <summary>
    /// The adjustment type of the subsequent input tax deduction (Art. 32 MWSTG).
    /// </summary>
    public const string AdjustmentDegrassazione = "degrassazione";

    /// <summary>
    /// The adjustment type of the mixed use reduction (Art. 30 MWSTG).
    /// </summary>
    public const string AdjustmentMixedUse = "mixed_use_reduction";

    /// <summary>
    /// The adjustment type of the reduction for subsidies and donations (Art. 33 MWSTG).
    /// </summary>
    public const string AdjustmentSubsidy = "subsidy_reduction";

    /// <summary>
    /// The status of an adjustment that is still being prepared.
    /// </summary>
    public const string StatusDraft = "draft";

    /// <summary>
    /// The status of an approved adjustment, which can no longer be changed.
    /// </summary>
    public const string StatusApproved = "approved";

    /// <summary>
    /// The status of an adjustment that a finalized return applied.
    /// </summary>
    public const string StatusApplied = "applied";

    /// <summary>
    /// The asset category of real estate.
    /// </summary>
    public const string AssetRealEstate = "real_estate";

    /// <summary>
    /// The status of a return that was created and not calculated yet.
    /// </summary>
    public const string ReturnDraft = "draft";

    /// <summary>
    /// The status of a return whose boxes were calculated.
    /// </summary>
    public const string ReturnCalculated = "calculated";

    /// <summary>
    /// The status of a return whose XML passed the validation.
    /// </summary>
    public const string ReturnValidated = "validated";

    /// <summary>
    /// The status of a return that is frozen: it is ready to be filed.
    /// </summary>
    public const string ReturnFinalized = "finalized";

    /// <summary>
    /// The status of a return that was submitted to the Federal Tax Administration.
    /// </summary>
    public const string ReturnSubmitted = "submitted";

    /// <summary>
    /// The status of a reverse-charge (Bezugsteuer) entry that was detected and awaits a decision.
    /// </summary>
    public const string BezugsteuerDetected = "detected";

    /// <summary>
    /// The status of a reverse-charge entry that was confirmed and counts in the return.
    /// </summary>
    public const string BezugsteuerConfirmed = "confirmed";

    /// <summary>
    /// The status of a reverse-charge entry that was excluded from the return.
    /// </summary>
    public const string BezugsteuerExcluded = "excluded";

    /// <summary>
    /// The status of a reverse-charge entry that was declared in a finalized return.
    /// </summary>
    public const string BezugsteuerDeclared = "declared";

    /// <summary>
    /// The detection source of an entry typed in by a user.
    /// </summary>
    public const string SourceManual = "manual";

    /// <summary>
    /// The detection source of an entry found by the detection of the supplier invoices.
    /// </summary>
    public const string SourceAuto = "auto_detected";

    /// <summary>
    /// The service category an entry gets when none was given.
    /// </summary>
    public const string ServiceOther = "other_cross_border_service";

    /// <summary>
    /// Gets the accounting methods.
    /// </summary>
    public static IReadOnlyList<string> AccountingMethods { get; } = [AccountingEffective, AccountingSaldosteuersatz];

    /// <summary>
    /// Gets the consideration bases.
    /// </summary>
    public static IReadOnlyList<string> ConsiderationBases { get; } = [ConsiderationAgreed, ConsiderationReceived];

    /// <summary>
    /// Gets the reporting frequencies.
    /// </summary>
    public static IReadOnlyList<string> ReportingFrequencies { get; } = [FrequencyQuarterly, "semiannual", "monthly"];

    /// <summary>
    /// Gets the rounding modes.
    /// </summary>
    public static IReadOnlyList<string> RoundingModes { get; } = [RoundingChf005, RoundingStandard];

    /// <summary>
    /// Gets the rate types of a tax code.
    /// </summary>
    public static IReadOnlyList<string> RateTypes { get; } = ["standard", "reduced", "accommodation", "zero_exempt", "saldosteuersatz", "bezugsteuer"];

    /// <summary>
    /// Gets the exemption types of a tax code.
    /// </summary>
    public static IReadOnlyList<string> ExemptionTypes { get; } = ["none", "exempt_with_deduction", "exempt_without_deduction", "out_of_scope"];

    /// <summary>
    /// Gets the input tax adjustment types.
    /// </summary>
    public static IReadOnlyList<string> AdjustmentTypes { get; } = [AdjustmentAutoconsumo, AdjustmentDegrassazione, AdjustmentMixedUse, AdjustmentSubsidy];

    /// <summary>
    /// Gets the asset categories of an adjustment.
    /// </summary>
    public static IReadOnlyList<string> AssetCategories { get; } = ["movable", AssetRealEstate, "service", "general"];

    /// <summary>
    /// Gets the service categories of the reverse-charge entries.
    /// </summary>
    public static IReadOnlyList<string> ServiceCategories { get; } = ["software_cloud", "consulting", "it_services", "telecom", "royalties", "marketing", ServiceOther, "import_service"];

    /// <summary>
    /// Gets the statuses of a reverse-charge entry.
    /// </summary>
    public static IReadOnlyList<string> BezugsteuerStatuses { get; } = [BezugsteuerDetected, BezugsteuerConfirmed, BezugsteuerExcluded, BezugsteuerDeclared];

    /// <summary>
    /// Tells whether a text is an accounting method.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsAccountingMethod(string? value) => Has(AccountingMethods, value);

    /// <summary>
    /// Tells whether a text is a consideration basis.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsConsiderationBasis(string? value) => Has(ConsiderationBases, value);

    /// <summary>
    /// Tells whether a text is a reporting frequency.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsReportingFrequency(string? value) => Has(ReportingFrequencies, value);

    /// <summary>
    /// Tells whether a text is a rounding mode.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsRoundingMode(string? value) => Has(RoundingModes, value);

    /// <summary>
    /// Tells whether a text is a tax code rate type.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsRateType(string? value) => Has(RateTypes, value);

    /// <summary>
    /// Tells whether a text is a tax code exemption type.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsExemptionType(string? value) => Has(ExemptionTypes, value);

    /// <summary>
    /// Tells whether a text is an adjustment type.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsAdjustmentType(string? value) => Has(AdjustmentTypes, value);

    /// <summary>
    /// Tells whether a text is an asset category.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsAssetCategory(string? value) => Has(AssetCategories, value);

    /// <summary>
    /// Tells whether a value is a service category of the reverse-charge entries.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>True for a known category.</returns>
    public static bool IsServiceCategory(string? value) => Has(ServiceCategories, value);

    /// <summary>
    /// Tells whether a country is domestic for the Swiss VAT (Switzerland and Liechtenstein form one VAT territory).
    /// </summary>
    /// <param name="country">The ISO 3166 alpha-2 code.</param>
    /// <returns>True for "CH" and "LI".</returns>
    public static bool IsDomesticCountry(string? country) =>
        country is not null && (string.Equals(country.Trim(), "CH", StringComparison.OrdinalIgnoreCase) || string.Equals(country.Trim(), "LI", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Gets the box of the VAT form an adjustment type is reported in: the corrections of the input tax for private and mixed use
    /// (Art. 30 and 31) in box 415, the subsequent deduction (Art. 32) in box 410 and the reduction for subsidies (Art. 33) in
    /// box 420.
    /// </summary>
    /// <param name="adjustmentType">The adjustment type.</param>
    /// <returns>The box.</returns>
    public static string AfcBoxOf(string adjustmentType) => adjustmentType switch
    {
        AdjustmentDegrassazione => "410",
        AdjustmentSubsidy => "420",
        _ => "415",
    };

    /// <summary>
    /// Gets the article of the VAT act an adjustment type rests on.
    /// </summary>
    /// <param name="adjustmentType">The adjustment type.</param>
    /// <returns>The legal basis.</returns>
    public static string LegalBasisOf(string adjustmentType) => adjustmentType switch
    {
        AdjustmentAutoconsumo => "Art. 31 MWSTG",
        AdjustmentDegrassazione => "Art. 32 MWSTG",
        AdjustmentSubsidy => "Art. 33 MWSTG",
        _ => "Art. 30 MWSTG",
    };

    private static bool Has(IReadOnlyList<string> values, string? value) =>
        value is not null && values.Contains(value, StringComparer.Ordinal);
}
