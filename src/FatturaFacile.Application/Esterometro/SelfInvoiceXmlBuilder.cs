// <copyright file="SelfInvoiceXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Builds the FatturaPA file (FPR12) of a self-invoice (Laravel "SelfInvoiceFatturaPaXmlBuilder"): the supplier is the cedente and the
/// company the cessionario for the buyer-issued types, the company is on both sides for the same-party types (TD21, TD27). Missing
/// master data is never invented: it is a business error the user can fix on the supplier or on the company.
/// </summary>
public static partial class SelfInvoiceXmlBuilder
{
    private const string Italy = "IT";
    private const string NoRecipientCode = "0000000";
    private const string ForeignPostalCode = "00000";
    private const string SupplierRegime = "RF18";
    private const int PostalCodeLength = 5;
    private const int FiscalIdMaxLength = 28;
    private static readonly XNamespace FatturaPa = Uri.UriSchemeHttp + Uri.SchemeDelimiter + "ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2";
    private static readonly XNamespace Signature = "http://www.w3.org/2000/09/xmldsig#";
    private static readonly XNamespace Instance = "http://www.w3.org/2001/XMLSchema-instance";

    [GeneratedRegex(@"[^A-Z0-9]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NonAlphanumeric { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Whitespace { get; }

    /// <summary>Builds the file.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The XML.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A datum the file needs is missing.</exception>
    public static string Build(SelfInvoice invoice, IReadOnlyList<SelfInvoiceLine> lines, Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(tenant);
        var tenantVat = CleanVat(tenant.VatNumber ?? tenant.FiscalCode ?? string.Empty);
        if (tenantVat.Length == 0)
        {
            throw EsterometroErrors.MissingTenantFiscalData("vat_number");
        }

        var sameParty = SelfInvoiceDocumentTypes.IsSameParty(invoice.DocumentType);
        var supplierCountry = string.IsNullOrWhiteSpace(invoice.SupplierCountryCode) ? Italy : invoice.SupplierCountryCode.Trim().ToUpperInvariant();
        var supplierId = string.Empty;
        if (!sameParty)
        {
            supplierId = CleanVat(string.IsNullOrWhiteSpace(invoice.SupplierVatNumber) ? invoice.SupplierFiscalCode ?? string.Empty : invoice.SupplierVatNumber);
            if (supplierId.Length == 0)
            {
                throw EsterometroErrors.MissingSupplierData("supplier_vat_number");
            }

            if (string.IsNullOrWhiteSpace(invoice.SupplierName))
            {
                throw EsterometroErrors.MissingSupplierData("supplier_name");
            }
        }

        var profile = SdiTenantProfile.From(tenant);
        var issuer = string.IsNullOrWhiteSpace(invoice.SoggettoEmittente) ? SelfInvoiceDocumentTypes.BuyerIssuer : invoice.SoggettoEmittente;
        var header = new XElement(
            "FatturaElettronicaHeader",
            Transmission(invoice, tenantVat),
            sameParty ? TenantAsCedente(tenant, profile, tenantVat) : Cedente(invoice, supplierCountry, supplierId),
            Cessionario(tenant, profile, tenantVat),
            SelfInvoiceDocumentTypes.WritesSoggettoEmittente(invoice.DocumentType) ? new XElement("SoggettoEmittente", issuer) : null);
        var root = new XElement(
            FatturaPa + "FatturaElettronica",
            new XAttribute(XNamespace.Xmlns + "ds", Signature),
            new XAttribute(XNamespace.Xmlns + "p", FatturaPa),
            new XAttribute(XNamespace.Xmlns + "xsi", Instance),
            new XAttribute("versione", "FPR12"),
            header,
            new XElement("FatturaElettronicaBody", General(invoice), Goods(lines)));
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root + "\n";
    }

    private static string CleanVat(string vat)
    {
        var stripped = NonAlphanumeric.Replace(vat.ToUpperInvariant(), string.Empty);
        return stripped.StartsWith(Italy, StringComparison.Ordinal) && stripped.Length > 2 ? stripped[2..] : stripped;
    }

    private static XElement Text(string name, string value, int maxLength)
    {
        var clean = Whitespace.Replace(value, " ").Trim();
        return new XElement(name, clean.Length <= maxLength ? clean : clean[..maxLength]);
    }

    private static string Money(decimal amount, int decimals = 2) =>
        Math.Round(amount, decimals, MidpointRounding.AwayFromZero).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static string Required(string? value, Func<string, Exception> missing, string field) =>
        string.IsNullOrWhiteSpace(value) ? throw missing(field) : value.Trim();

    private static string PostalCode(string code, string country)
    {
        if (!string.Equals(country, Italy, StringComparison.Ordinal))
        {
            return code.Length == PostalCodeLength && code.All(char.IsAsciiDigit) ? code : ForeignPostalCode;
        }

        var digits = string.Concat(code.Where(char.IsAsciiDigit));
        return (digits.Length > PostalCodeLength ? digits[..PostalCodeLength] : digits).PadLeft(PostalCodeLength, '0');
    }

    private static XElement Identity(string country, string code) =>
        new("IdFiscaleIVA", new XElement("IdPaese", country), new XElement("IdCodice", code));

    private static XElement Transmission(SelfInvoice invoice, string tenantVat)
    {
        var progressive = string.IsNullOrWhiteSpace(invoice.SdiProgressive) ? invoice.SequentialNumber.ToString(CultureInfo.InvariantCulture).PadLeft(5, '0') : invoice.SdiProgressive;
        return new XElement(
            "DatiTrasmissione",
            new XElement("IdTrasmittente", new XElement("IdPaese", Italy), new XElement("IdCodice", tenantVat)),
            new XElement("ProgressivoInvio", progressive.Length <= 10 ? progressive : progressive[..10]),
            new XElement("FormatoTrasmissione", "FPR12"),
            new XElement("CodiceDestinatario", string.IsNullOrWhiteSpace(invoice.RecipientCode) ? NoRecipientCode : invoice.RecipientCode));
    }

    private static XElement Cedente(SelfInvoice invoice, string country, string supplierId)
    {
        var address = SelfInvoiceJson.ReadAddress(invoice.SupplierAddress);
        var fiscalCode = string.Equals(country, Italy, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(invoice.SupplierFiscalCode)
            ? new XElement("CodiceFiscale", invoice.SupplierFiscalCode.Trim().ToUpperInvariant())
            : null;
        var seat = new XElement(
            "Sede",
            Text("Indirizzo", Required(address?.Street, EsterometroErrors.MissingSupplierData, "supplier_address.street"), 60),
            Text("CAP", PostalCode(Required(address?.PostalCode, EsterometroErrors.MissingSupplierData, "supplier_address.postal_code"), country), PostalCodeLength),
            Text("Comune", Required(address?.City, EsterometroErrors.MissingSupplierData, "supplier_address.city"), 60),
            string.IsNullOrWhiteSpace(address?.Province) ? null : Text("Provincia", address.Province.ToUpperInvariant(), 2),
            new XElement("Nazione", country));
        return new XElement(
            "CedentePrestatore",
            new XElement(
                "DatiAnagrafici",
                Identity(country, supplierId.Length <= FiscalIdMaxLength ? supplierId : supplierId[..FiscalIdMaxLength]),
                fiscalCode,
                new XElement("Anagrafica", Text("Denominazione", invoice.SupplierName, 80)),
                new XElement("RegimeFiscale", SupplierRegime)),
            seat);
    }

    private static XElement TenantAsCedente(Tenant tenant, SdiTenantProfile profile, string tenantVat)
    {
        var cf = (tenant.FiscalCode ?? string.Empty).Trim().ToUpperInvariant();
        return new XElement(
            "CedentePrestatore",
            new XElement(
                "DatiAnagrafici",
                Identity(Italy, tenantVat),
                cf.Length == 0 ? null : new XElement("CodiceFiscale", cf[..Math.Min(cf.Length, 16)]),
                new XElement("Anagrafica", Text("Denominazione", TenantName(tenant), 80)),
                new XElement("RegimeFiscale", profile.Regime)),
            TenantSeat(profile));
    }

    private static XElement Cessionario(Tenant tenant, SdiTenantProfile profile, string tenantVat)
    {
        var cf = (string.IsNullOrWhiteSpace(tenant.FiscalCode) ? tenantVat : tenant.FiscalCode).Trim().ToUpperInvariant();
        return new XElement(
            "CessionarioCommittente",
            new XElement(
                "DatiAnagrafici",
                Identity(Italy, tenantVat),
                new XElement("CodiceFiscale", cf.Length <= 16 ? cf : cf[..16]),
                new XElement("Anagrafica", Text("Denominazione", TenantName(tenant), 80))),
            TenantSeat(profile));
    }

    private static string TenantName(Tenant tenant) =>
        Required(string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName, EsterometroErrors.MissingTenantFiscalData, "tenant_name");

    private static XElement TenantSeat(SdiTenantProfile profile) =>
        new(
            "Sede",
            Text("Indirizzo", Required(profile.Street, EsterometroErrors.MissingTenantFiscalData, "tenant_street"), 60),
            Text("CAP", PostalCode(Required(profile.PostalCode, EsterometroErrors.MissingTenantFiscalData, "tenant_postal_code"), Italy), PostalCodeLength),
            Text("Comune", Required(profile.City, EsterometroErrors.MissingTenantFiscalData, "tenant_city"), 60),
            string.IsNullOrWhiteSpace(profile.Province) ? null : Text("Provincia", profile.Province.ToUpperInvariant(), 2),
            new XElement("Nazione", Italy));

    private static XElement General(SelfInvoice invoice)
    {
        var general = new XElement(
            "DatiGenerali",
            new XElement(
                "DatiGeneraliDocumento",
                new XElement("TipoDocumento", invoice.DocumentType),
                new XElement("Divisa", "EUR"),
                new XElement("Data", FatturaPaText.Date(invoice.IntegrationDate)),
                Text("Numero", invoice.DocumentNumber, 20),
                new XElement("ImportoTotaleDocumento", Money(invoice.GrossAmountEur))));
        if (!string.IsNullOrEmpty(invoice.OriginalInvoiceNumber))
        {
            general.Add(new XElement(
                "DatiFattureCollegate",
                Text("IdDocumento", invoice.OriginalInvoiceNumber, 20),
                invoice.OriginalInvoiceDate is { } date ? new XElement("Data", FatturaPaText.Date(date)) : null,
                string.IsNullOrEmpty(invoice.OriginalSdiIdentifier) ? null : Text("IdSDI", invoice.OriginalSdiIdentifier, 20)));
        }

        return general;
    }

    private static XElement Goods(IReadOnlyList<SelfInvoiceLine> lines)
    {
        var goods = new XElement("DatiBeniServizi");
        var ordered = lines.OrderBy(l => l.LineNumber).ThenBy(l => l.Id).ToList();
        for (var index = 0; index < ordered.Count; index++)
        {
            var line = ordered[index];
            goods.Add(new XElement(
                "DettaglioLinee",
                new XElement("NumeroLinea", (line.LineNumber > 0 ? line.LineNumber : index + 1).ToString(CultureInfo.InvariantCulture)),
                Text("Descrizione", line.Description, 1000),
                new XElement("Quantita", Money(line.Quantity)),
                new XElement("PrezzoUnitario", Money(line.UnitPriceEur)),
                new XElement("PrezzoTotale", Money(line.TaxableAmountEur)),
                new XElement("AliquotaIVA", Money(line.VatRate)),
                line.VatRate == 0m && !string.IsNullOrEmpty(line.VatNature) ? new XElement("Natura", line.VatNature) : null));
        }

        foreach (var bucket in ordered.GroupBy(l => (Rate: Math.Round(l.VatRate, 2, MidpointRounding.AwayFromZero), Nature: l.VatNature ?? string.Empty)))
        {
            goods.Add(new XElement(
                "DatiRiepilogo",
                new XElement("AliquotaIVA", Money(bucket.Key.Rate)),
                bucket.Key.Rate == 0m && bucket.Key.Nature.Length > 0 ? new XElement("Natura", bucket.Key.Nature) : null,
                new XElement("ImponibileImporto", Money(bucket.Sum(l => l.TaxableAmountEur))),
                new XElement("Imposta", Money(bucket.Sum(l => l.VatAmountEur))),
                bucket.Key.Rate > 0m ? new XElement("EsigibilitaIVA", "I") : null));
        }

        return goods;
    }
}
