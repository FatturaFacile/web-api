// <copyright file="SupplierDocumentCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The standard compliance documents of Italian and Swiss suppliers.</summary>
public static class SupplierDocumentCatalogue
{
    /// <summary>A document whose absence stops orders and payments.</summary>
    public const string Blocking = "BLOCKING";

    /// <summary>A document whose absence is only reported.</summary>
    public const string Warning = "WARNING";

    private static readonly int[] Monthly = [30, 15, 7];
    private static readonly int[] Early = [45, 30, 15, 7];
    private static readonly int[] Short = [15, 7];
    private static readonly int[] Certification = [60, 30, 15, 7];

    /// <summary>Gets every template.</summary>
    public static IReadOnlyList<ComplianceTemplate> All { get; } =
    [
        new("DURC", "DURC (certificate of regular social security contributions)", "IT", IsMandatory: true, RequiresExpiry: true, 120, Monthly, Blocking, "D.M. 30 January 2015; D.Lgs. 36/2023 art. 94-96", "INPS / INAIL / Casse Edili"),
        new("VISURA_CAMERALE", "Visura camerale (chamber of commerce extract)", "IT", IsMandatory: true, RequiresExpiry: true, 180, Monthly, Blocking, "Art. 2188 Codice civile; L. 580/1993", "Camera di Commercio (CCIAA)"),
        new("ANTIMAFIA", "Certificato antimafia (anti-mafia certificate)", "IT", IsMandatory: false, RequiresExpiry: true, 365, Early, Warning, "D.Lgs. 159/2011", "Prefettura (BDNA)"),
        new("DVR_POS", "DVR and POS (risk assessment and operational safety plan)", "IT", IsMandatory: false, RequiresExpiry: false, ValidityDays: null, Monthly, Warning, "D.Lgs. 81/2008 art. 17, 26 and 96, All. XV", "Datore di lavoro / RSPP"),
        new("SOA", "SOA attestation (qualification for public works)", "IT", IsMandatory: false, RequiresExpiry: true, 1825, [90, 60, 30, 15, 7], Warning, "D.P.R. 207/2010; D.Lgs. 36/2023 All. II.12", "Organismo di attestazione SOA"),
        new("F24_RITENUTE_APPALTI", "F24 withholding tax payments for contract work", "IT", IsMandatory: false, RequiresExpiry: true, 40, Short, Warning, "Art. 29 D.Lgs. 276/2003; art. 17-bis D.Lgs. 241/1997", "Agenzia delle Entrate"),
        new("POLIZZA_RCT_RCO", "RCT/RCO insurance policy (third party and employer liability)", "IT", IsMandatory: false, RequiresExpiry: true, ValidityDays: null, Monthly, Warning, "Art. 1882 Codice civile; D.Lgs. 38/2000", "Compagnia di assicurazione"),
        new("UID_EXTRACT", "Swiss UID register extract", "CH", IsMandatory: true, RequiresExpiry: true, 180, Monthly, Warning, "UIDG (SR 431.03)", "Bundesamt fuer Statistik (UID)"),
        new("HANDELSREGISTER_EXTRACT", "Handelsregister extract (Swiss commercial register)", "CH", IsMandatory: true, RequiresExpiry: true, 180, Monthly, Blocking, "Art. 930 OR; HRegV (SR 221.411)", "Handelsregisteramt des Kantons"),
        new("SOCIAL_INSURANCE_CH", "Swiss social insurance compliance (AHV/SUVA)", "CH", IsMandatory: false, RequiresExpiry: true, 365, Early, Warning, "AHVG (SR 831.10); UVG (SR 832.20)", "Ausgleichskasse / SUVA"),
        new("BETREIBUNGSAUSZUG", "Debt enforcement and bankruptcy register extract (Betreibungsauszug)", "CH", IsMandatory: true, RequiresExpiry: true, 90, Monthly, Blocking, "Art. 8a SchKG (SR 281.1)", "Betreibungs- und Konkursamt"),
        new("AVS_AI_IPG", "AVS/AI/IPG contribution certificate (AHV/IV/EO)", "CH", IsMandatory: true, RequiresExpiry: true, 365, Monthly, Blocking, "AHVG (SR 831.10); IVG (SR 831.20); EOG (SR 834.1)", "Ausgleichskasse"),
        new("SUVA_LAINF", "SUVA / LAINF accident insurance certificate (UVG)", "CH", IsMandatory: false, RequiresExpiry: true, 365, Monthly, Warning, "UVG (SR 832.20)", "SUVA / Unfallversicherer"),
        new("LPP_PENSION", "LPP occupational pension fund certificate (BVG)", "CH", IsMandatory: false, RequiresExpiry: true, 365, Monthly, Warning, "BVG (SR 831.40) art. 11", "Vorsorgeeinrichtung"),
        new("POSTING_DECLARATION", "Posted workers declaration (LDist / EntsG)", "CH", IsMandatory: false, RequiresExpiry: true, 90, Short, Warning, "EntsG (SR 823.20); EntsV (SR 823.201)", "Kantonale Arbeitsmarktbehoerde"),
        new("PROFESSIONAL_LIABILITY_CH", "Professional liability insurance (RC professionale)", "CH", IsMandatory: false, RequiresExpiry: true, ValidityDays: null, Monthly, Warning, "Art. 97 OR (SR 220)", "Versicherungsgesellschaft"),
        new("INSURANCE_RC", "Liability insurance certificate", Country: null, IsMandatory: true, RequiresExpiry: true, ValidityDays: null, Monthly, Blocking, "Art. 1882 Codice civile; Art. 97 OR", "Insurance company"),
        new("ISO_9001", "ISO 9001 quality management certificate", Country: null, IsMandatory: false, RequiresExpiry: true, ValidityDays: null, Certification, Warning, "ISO 9001:2015", "Accredited certification body"),
        new("ISO_14001", "ISO 14001 environmental management certificate", Country: null, IsMandatory: false, RequiresExpiry: true, ValidityDays: null, Certification, Warning, "ISO 14001:2015", "Accredited certification body"),
        new("ISO_45001", "ISO 45001 occupational health and safety certificate", Country: null, IsMandatory: false, RequiresExpiry: true, ValidityDays: null, Certification, Warning, "ISO 45001:2018", "Accredited certification body"),
    ];

    /// <summary>Finds the template of a code.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The template, or null.</returns>
    public static ComplianceTemplate? Find(string code) => All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.Ordinal));

    /// <summary>Tells whether a requirement of this criticality stops orders and payments.</summary>
    /// <param name="criticality">low, medium, high or critical.</param>
    /// <returns>True for high and critical.</returns>
    public static bool IsBlocking(string criticality) => SupplierPortalVocabulary.IsOneOf(criticality, "high", "critical");

    /// <summary>Gets how the dossier names a criticality.</summary>
    /// <param name="criticality">low, medium, high or critical.</param>
    /// <returns>BLOCKING or WARNING.</returns>
    public static string Level(string criticality) => IsBlocking(criticality) ? Blocking : Warning;

    /// <summary>Gets the dictionary key of a text of a standard document.</summary>
    /// <param name="code">The code.</param>
    /// <param name="part">NAME or DESCRIPTION.</param>
    /// <returns>The key, or null for a document of the buyer's own.</returns>
    public static string? TextKey(string code, string part) => Find(code) is null ? null : $"SUPPLIER_QUALIFICATION.DOC.{code}.{part}";

    /// <summary>Gets the days before the expiry at which a reminder is due, ending with the day of the expiry.</summary>
    /// <param name="code">The code.</param>
    /// <param name="alertDays">The warning period of the requirement.</param>
    /// <returns>The steps, longest first.</returns>
    public static IReadOnlyList<int> AlertSteps(string code, int alertDays)
    {
        var steps = Find(code)?.AlertThresholds ?? [.. Monthly, alertDays];
        return [.. steps.Where(s => s > 0).Distinct().OrderDescending(), 0];
    }
}
