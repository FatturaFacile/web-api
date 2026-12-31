// <copyright file="SupplierMasterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The codes and rules of the supplier master (Laravel "config/supplier_master.php").</summary>
public static class SupplierMasterRules
{
    /// <summary>The audit module code.</summary>
    public const string AuditModule = "SUPPLIER_MASTER";

    /// <summary>The days a certificate counts as expiring soon.</summary>
    public const int ExpiringSoonDays = 30;

    /// <summary>The minimum length of an override justification.</summary>
    public const int MinReasonLength = 10;

    /// <summary>Gets the order creation stage.</summary>
    public const string CreateStage = "create";

    /// <summary>Gets the order approval stage.</summary>
    public const string ApproveStage = "approve";

    /// <summary>Gets the order issue stage.</summary>
    public const string IssueStage = "issue";

    /// <summary>Gets the payment stage.</summary>
    public const string PaymentStage = "payment";

    /// <summary>Gets the stages an override may cover.</summary>
    public static IReadOnlyList<string> Stages { get; } = [CreateStage, ApproveStage, IssueStage, PaymentStage];

    /// <summary>Gets the block modes.</summary>
    public static IReadOnlyList<string> BlockModes { get; } = ["off", "warn", "block"];

    /// <summary>Gets the countries of the master data.</summary>
    public static IReadOnlyList<string> Countries { get; } = ["CH", "IT"];

    /// <summary>Gets the supplier types.</summary>
    public static IReadOnlyList<string> SupplierTypes { get; } = ["goods", "services", "professional_withholding", "transporter"];

    /// <summary>Gets the supplier types that need no country certificate.</summary>
    public static IReadOnlyList<string> ExemptSupplierTypes { get; } = ["professional_withholding"];

    /// <summary>Gets the address types.</summary>
    public static IReadOnlyList<string> AddressTypes { get; } = ["headquarters", "operational", "logistics", "billing"];

    /// <summary>Gets the contact types.</summary>
    public static IReadOnlyList<string> ContactTypes { get; } = ["commercial", "administrative", "accounting", "logistics", "quality"];

    /// <summary>Gets the verification statuses of a certificate.</summary>
    public static IReadOnlyList<string> VerificationStatuses { get; } = ["verified", "rejected", "pending"];

    /// <summary>Gets the Italian tax regimes.</summary>
    public static IReadOnlyList<string> RegimiFiscali { get; } = ["RF01", "RF02", "RF04", "RF05", "RF06", "RF07", "RF08", "RF09", "RF10", "RF11", "RF12", "RF13", "RF14", "RF15", "RF16", "RF17", "RF18", "RF19"];

    /// <summary>Gets the Italian withholding reason codes.</summary>
    public static IReadOnlyList<string> WithholdingReasonCodes { get; } = ["A", "B", "C", "D", "E", "G", "H", "I", "L", "L1", "M", "M1", "M2", "N", "O", "O1", "P", "Q", "R", "S", "T", "U", "V", "V1", "V2", "W", "X", "Y", "ZO"];

    /// <summary>Gets the Italian pension fund types.</summary>
    public static IReadOnlyList<string> PensionFundTypes { get; } = [.. Enumerable.Range(1, 22).Select(i => "TC" + i.ToString("00", System.Globalization.CultureInfo.InvariantCulture))];

    /// <summary>Gets the AVS statuses.</summary>
    public static IReadOnlyList<string> AvsStatuses { get; } = ["registered", "not_registered", "exempt"];

    /// <summary>Gets the SUVA statuses.</summary>
    public static IReadOnlyList<string> SuvaStatuses { get; } = ["insured", "not_insured", "exempt"];

    /// <summary>Gets the Swiss VAT rates.</summary>
    public static IReadOnlyList<decimal> SwissVatRates { get; } = [8.1m, 2.6m, 3.8m, 0m];

    /// <summary>Gets the certificate types each country requires and tracks.</summary>
    public static IReadOnlyDictionary<string, CertificationTypeSet> DocumentTypes { get; } = new Dictionary<string, CertificationTypeSet>(StringComparer.Ordinal)
    {
        ["IT"] = new(["durc", "rc_insurance"], ["visura_camerale", "duvri"]),
        ["CH"] = new(["suva_attestation", "rc_insurance", "betreibungsauszug"], ["avs_attestation", "commercial_register_extract"]),
        ["international"] = new([], ["iso_9001", "iso_14001", "iso_45001", "custom"]),
    };

    /// <summary>Gets the certificate types a country requires.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The types.</returns>
    public static IReadOnlyList<string> RequiredTypes(string country) => DocumentTypes.TryGetValue(country, out var set) ? set.Required : [];

    /// <summary>Gets the months a certificate stays valid when no expiry day was entered.</summary>
    /// <param name="documentType">The type.</param>
    /// <returns>The months, or <see langword="null"/>.</returns>
    public static int? DefaultValidityMonths(string documentType) => string.Equals(documentType, "betreibungsauszug", StringComparison.Ordinal) ? 3 : null;
}
