// <copyright file="ItalianFiscalCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The Italian fiscal reference data used by the calculator and the reports (Laravel "config/italian_tax.php"). The
/// figures must be checked with a tax advisor every year.
/// </summary>
public static class ItalianFiscalCatalog
{
    /// <summary>The flat-rate regime.</summary>
    public const string FlatRateRegime = "RF19";

    /// <summary>The natura of every line of the flat-rate regime.</summary>
    public const string FlatRateNature = "N2.2";

    /// <summary>The natura of a reverse charge line without its own one.</summary>
    public const string ReverseChargeNature = "N6.9";

    /// <summary>The default regime.</summary>
    public const string DefaultRegime = "RF01";

    /// <summary>The default fund type.</summary>
    public const string DefaultFundType = "TC22";

    /// <summary>The default withholding type.</summary>
    public const string DefaultWithholdingType = "RT01";

    /// <summary>The default withholding reason.</summary>
    public const string DefaultWithholdingReason = "A";

    /// <summary>The default ENASARCO reason.</summary>
    public const string DefaultEnasarcoReason = "R";

    /// <summary>The virtual stamp duty is due strictly above this amount without VAT.</summary>
    public const decimal StampDutyThreshold = 77.47m;

    /// <summary>The virtual stamp duty.</summary>
    public const decimal StampDutyAmount = 2.00m;

    /// <summary>Below this total the first two quarters may be paid later.</summary>
    public const decimal StampDutyDeferralThreshold = 5000.00m;

    /// <summary>Gets the natura codes.</summary>
    public static IReadOnlyList<string> NatureCodes { get; } =
        ["N1", "N2.1", "N2.2", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5", "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7"];

    /// <summary>Gets the natura codes whose amounts count towards the stamp duty threshold.</summary>
    public static IReadOnlyList<string> StampDutyNatureCodes { get; } =
        ["N1", "N2", "N2.1", "N2.2", "N3", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4"];

    /// <summary>Gets the withholding types.</summary>
    public static IReadOnlyList<string> WithholdingTypes { get; } = ["RT01", "RT02", "RT03", "RT04", "RT05", "RT06"];

    /// <summary>Gets the withholding reasons.</summary>
    public static IReadOnlyList<string> WithholdingReasons { get; } =
        ["A", "B", "C", "D", "E", "G", "H", "I", "J", "K", "L", "L1", "M", "M1", "M2", "N", "O", "O1", "P", "Q", "R", "S", "T", "U", "V", "V1", "V2", "W", "X", "Y", "ZO"];

    /// <summary>Gets the social security fund types.</summary>
    public static IReadOnlyList<string> FundTypes { get; } =
        ["TC01", "TC02", "TC03", "TC04", "TC05", "TC06", "TC07", "TC08", "TC09", "TC10", "TC11", "TC12", "TC13", "TC14", "TC15", "TC16", "TC17", "TC18", "TC19", "TC20", "TC21", "TC22"];

    /// <summary>Gets the legal notices of the flat-rate regime.</summary>
    public static IReadOnlyList<string> FlatRateLegalNotices { get; } =
    [
        "Operazione effettuata ai sensi dell'art. 1, commi da 54 a 89, della Legge n. 190/2014 - Regime forfettario.",
        "Compenso non soggetto a ritenuta d'acconto ai sensi dell'art. 1, comma 67, della Legge n. 190/2014.",
    ];
}
