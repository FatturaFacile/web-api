// <copyright file="FatturaPaPartyWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Writes the transmission data and the two parties of the header.
/// </summary>
public static class FatturaPaPartyWriter
{
    private const string Italy = "IT";
    private const string ForeignRecipientCode = "XXXXXXX";
    private const string NoRecipientCode = "0000000";
    private const string ForeignPostalCode = "00000";
    private const string SelfInvoiceSupplierRegime = "RF18";
    private const int PostalCodeLength = 5;
    private const int HouseNumberMaxLength = 8;

    /// <summary>
    /// Writes FatturaElettronicaHeader.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="progressive">The ProgressivoInvio.</param>
    /// <returns>The element.</returns>
    public static XElement Header(FatturaPaSource source, string? progressive)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new XElement(
            "FatturaElettronicaHeader",
            Transmission(source, progressive),
            source.SwapsParties ? CounterpartyAsSupplier(source) : TenantParty(source, "CedentePrestatore", withRegime: true),
            source.IsSelfInvoice ? TenantParty(source, "CessionarioCommittente", withRegime: false) : CounterpartyAsCustomer(source),
            source.SwapsParties ? new XElement("SoggettoEmittente", "CC") : null);
    }

    private static string ProgressiveOrNumber(FatturaPaSource source, string? progressive)
    {
        if (progressive is not null)
        {
            return progressive;
        }

        var clean = string.Concat(source.Invoice.InvoiceNumber.Where(char.IsAsciiLetterOrDigit));
        return clean.Length == 0 ? "INV" : FatturaPaText.Cut(clean, 10);
    }

    private static XElement Transmission(FatturaPaSource source, string? progressive)
    {
        var self = source.IsSelfInvoice;
        var code = self ? source.Tenant.SdiCode : source.Contact.SdiCode;
        var pec = self ? source.Tenant.PecEmail : source.Contact.Pec;
        var foreign = !self && !string.Equals(source.Contact.Country, Italy, StringComparison.OrdinalIgnoreCase);
        var recipient = string.IsNullOrWhiteSpace(code) ? NoRecipientCode : code.ToUpperInvariant();
        if (foreign)
        {
            recipient = ForeignRecipientCode;
        }

        return new XElement(
            "DatiTrasmissione",
            new XElement("IdTrasmittente", new XElement("IdPaese", Italy), new XElement("IdCodice", TenantVat(source))),
            new XElement("ProgressivoInvio", ProgressiveOrNumber(source, progressive)),
            new XElement("FormatoTrasmissione", source.TransmissionFormat),
            new XElement("CodiceDestinatario", recipient),
            string.Equals(recipient, NoRecipientCode, StringComparison.Ordinal) ? FatturaPaText.Optional("PECDestinatario", pec) : null);
    }

    private static string TenantVat(FatturaPaSource source) =>
        FatturaPaText.Required(FatturaPaText.FiscalId(source.Tenant.VatNumber), "tenant vat_number");

    private static XElement Identity(string country, string code) =>
        new("IdFiscaleIVA", new XElement("IdPaese", country), new XElement("IdCodice", code));

    private static XElement TenantParty(FatturaPaSource source, string name, bool withRegime)
    {
        var tenant = source.Tenant;
        var profile = source.Profile;
        return new XElement(
            name,
            new XElement(
                "DatiAnagrafici",
                Identity(tenant.Country, TenantVat(source)),
                FatturaPaText.Optional("CodiceFiscale", tenant.FiscalCode),
                new XElement("Anagrafica", new XElement("Denominazione", tenant.LegalName)),
                withRegime ? new XElement("RegimeFiscale", profile.Regime) : null),
            Seat(
                FatturaPaText.Required(profile.Street, "tenant street"),
                houseNumber: null,
                FatturaPaText.Required(profile.PostalCode, "tenant postal_code"),
                FatturaPaText.Required(profile.City, "tenant city"),
                profile.Province,
                tenant.Country));
    }

    private static XElement CounterpartyAsSupplier(FatturaPaSource source)
    {
        var contact = source.Contact;
        return new XElement(
            "CedentePrestatore",
            new XElement(
                "DatiAnagrafici",
                Identity(contact.Country, FatturaPaText.Required(FatturaPaText.FiscalId(contact.VatNumber), "supplier vat_number")),
                FatturaPaText.Optional("CodiceFiscale", contact.FiscalCode),
                Registry(source),
                new XElement("RegimeFiscale", SelfInvoiceSupplierRegime)),
            CounterpartySeat(source));
    }

    private static XElement CounterpartyAsCustomer(FatturaPaSource source)
    {
        var contact = source.Contact;
        return new XElement(
            "CessionarioCommittente",
            new XElement(
                "DatiAnagrafici",
                string.IsNullOrWhiteSpace(contact.VatNumber) ? null : Identity(contact.Country, FatturaPaText.FiscalId(contact.VatNumber)),
                FatturaPaText.Optional("CodiceFiscale", contact.FiscalCode),
                Registry(source)),
            CounterpartySeat(source));
    }

    private static XElement Registry(FatturaPaSource source)
    {
        var contact = source.Contact;
        return string.IsNullOrWhiteSpace(contact.CompanyName)
            ? new XElement("Anagrafica", new XElement("Nome", contact.FirstName ?? string.Empty), new XElement("Cognome", contact.LastName ?? string.Empty))
            : new XElement("Anagrafica", new XElement("Denominazione", contact.CompanyName));
    }

    private static XElement CounterpartySeat(FatturaPaSource source)
    {
        var address = source.Address;
        return Seat(
            FatturaPaText.Required(address?.Street, "contact billing street"),
            address?.HouseNumber,
            FatturaPaText.Required(address?.PostalCode, "contact billing postal_code"),
            FatturaPaText.Required(address?.City, "contact billing city"),
            address?.StateCanton,
            source.Contact.Country);
    }

    private static XElement Seat(string street, string? houseNumber, string postalCode, string city, string? province, string country)
    {
        var italian = string.Equals(country, Italy, StringComparison.Ordinal);
        var fits = houseNumber is { Length: <= HouseNumberMaxLength };
        var line = houseNumber is null || fits ? street : $"{street} {houseNumber}";
        var fiveDigits = postalCode.Length == PostalCodeLength && postalCode.All(char.IsAsciiDigit);
        return new XElement(
            "Sede",
            new XElement("Indirizzo", line),
            fits ? FatturaPaText.Optional("NumeroCivico", houseNumber) : null,
            new XElement("CAP", italian || fiveDigits ? postalCode : ForeignPostalCode),
            new XElement("Comune", city),
            italian && !string.IsNullOrWhiteSpace(province) ? new XElement("Provincia", FatturaPaText.Cut(province.Trim(), 2).ToUpperInvariant()) : null,
            new XElement("Nazione", country));
    }
}
