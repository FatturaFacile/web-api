// <copyright file="CrossBorderVatRegimeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Resolves the VAT treatment of a cross-border supply from the countries of the seller and of the counterparty
/// (Laravel "CrossBorderVatRegimeResolver").
/// </summary>
public static class CrossBorderVatRegimeResolver
{
    /// <summary>Both parties are in the same country, or the buyer is not a taxable person of the EU.</summary>
    public const string Domestic = "domestic";

    /// <summary>Export from Switzerland.</summary>
    public const string SwissExportExempt = "ch_export_art_23_ltva";

    /// <summary>Import into Switzerland.</summary>
    public const string SwissImportTax = "ch_import_tax_zaz";

    /// <summary>Intra-EU supply.</summary>
    public const string IntraEuSupply = "it_intra_eu_art_41_dl_331_93";

    /// <summary>Intra-EU purchase.</summary>
    public const string IntraEuReverseCharge = "intra_eu_reverse_charge";

    /// <summary>Export from the EU.</summary>
    public const string ItalianExport = "it_export_art_8_dpr_633_72";

    /// <summary>Import with customs VAT.</summary>
    public const string ImportCustomsVat = "import_customs_vat";

    /// <summary>Export from another country.</summary>
    public const string ExportExempt = "export_exempt";

    private const string Switzerland = "CH";

    private static readonly string[] EuropeanUnion =
        ["AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT", "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE"];

    /// <summary>
    /// Resolves the regime.
    /// </summary>
    /// <param name="tenantCountry">The country of the company.</param>
    /// <param name="counterpartyCountry">The country of the counterparty.</param>
    /// <param name="counterpartyIsVatTaxable">Whether the counterparty is a taxable person.</param>
    /// <param name="isPurchase">Whether the company buys.</param>
    /// <returns>The regime.</returns>
    public static CrossBorderVatRegimeDto Resolve(string? tenantCountry, string? counterpartyCountry, bool counterpartyIsVatTaxable = true, bool isPurchase = false)
    {
        var tenant = (tenantCountry ?? string.Empty).ToUpperInvariant();
        var other = (counterpartyCountry ?? string.Empty).ToUpperInvariant();
        if (tenant.Length == 0 || other.Length == 0 || string.Equals(tenant, other, StringComparison.Ordinal))
        {
            return Regime(Domestic);
        }

        var tenantInUnion = IsEuropeanUnion(tenant);
        if (tenantInUnion && IsEuropeanUnion(other))
        {
            return WithinUnion(counterpartyIsVatTaxable, isPurchase);
        }

        var swiss = string.Equals(tenant, Switzerland, StringComparison.Ordinal);
        if (isPurchase)
        {
            return Regime(swiss ? SwissImportTax : ImportCustomsVat, customs: true);
        }

        var export = tenantInUnion ? ItalianExport : ExportExempt;
        return Regime(swiss ? SwissExportExempt : export, exempt: true, customs: true);
    }

    /// <summary>
    /// Tells whether a country belongs to the European Union.
    /// </summary>
    /// <param name="country">The two-letter code.</param>
    /// <returns><see langword="true"/> for a member state.</returns>
    public static bool IsEuropeanUnion(string country) => EuropeanUnion.Contains(country, StringComparer.OrdinalIgnoreCase);

    private static CrossBorderVatRegimeDto WithinUnion(bool counterpartyIsVatTaxable, bool isPurchase)
    {
        var supply = counterpartyIsVatTaxable ? Regime(IntraEuSupply, exempt: true, vies: true, intrastat: true) : Regime(Domestic);
        return isPurchase ? Regime(IntraEuReverseCharge, reverse: true, vies: true, intrastat: true) : supply;
    }

    private static CrossBorderVatRegimeDto Regime(
        string code,
        bool exempt = false,
        bool reverse = false,
        bool vies = false,
        bool intrastat = false,
        bool customs = false) => new(code, exempt, reverse, vies, intrastat, customs);
}
