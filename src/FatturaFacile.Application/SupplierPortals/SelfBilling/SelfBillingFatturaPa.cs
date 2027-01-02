// <copyright file="SelfBillingFatturaPa.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Application.Strategies.Italian;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// FatturaPA (FPR12) of an Italian self-billed document: the supplier is the CedentePrestatore, the company the
/// CessionarioCommittente and the issuer (SoggettoEmittente CC), TD01 or TD20 as the agreement states.
/// </summary>
public static partial class SelfBillingFatturaPa
{
    private const string Format = "FPR12";
    private const string NoRecipient = "0000000";
    private const string ForeignPostalCode = "00000";
    private const string PaymentMode = "MP05";
    private const string DefaultSupplierRegime = "RF01";
    private static readonly Dictionary<string, string> LegalReferences = new(StringComparer.Ordinal)
    {
        ["N2.2"] = "Art. 1, commi 54-89, L. 190/2014",
        ["N3.5"] = "Art. 8, c. 1, lett. c), D.P.R. 633/1972",
    };

    [GeneratedRegex("^N[1-7](\\.[1-9])?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NaturePattern { get; }

    [GeneratedRegex("^[A-Z]{2}(?=[0-9])", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPrefix { get; }

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanPattern { get; }

    /// <summary>Whether a text is a VAT nature code.</summary>
    /// <param name="nature">The code.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsNature(string? nature) => nature is not null && NaturePattern.IsMatch(nature);

    /// <summary>Builds and validates the file.</summary>
    /// <param name="run">The numbered run.</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="company">The company.</param>
    /// <param name="statement">The statement of the procedure, in Italian.</param>
    /// <returns>The XML text.</returns>
    /// <exception cref="Exceptions.RequestValidationException">Master data is missing or the file is not valid.</exception>
    public static string Build(SelfBillingRun run, SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines, SelfBillingParty supplier, SelfBillingParty company, string statement)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(company);
        var supplierVat = VatCode(supplier);
        var companyVat = VatCode(company);
        var ns = FatturaPaXmlBuilder.FatturaPaNamespace;
        var header = new XElement(
            "FatturaElettronicaHeader",
            Transmission(run, company, companyVat),
            PartyBlock("CedentePrestatore", supplier, supplierVat, agreement.SupplierFiscalRegime ?? DefaultSupplierRegime),
            PartyBlock("CessionarioCommittente", company, companyVat, regime: null),
            new XElement("SoggettoEmittente", "CC"));
        var body = new XElement("FatturaElettronicaBody", General(run, agreement, lines, statement), Goods(agreement, lines), Payment(run, supplier));
        var root = new XElement(ns + "FatturaElettronica", new XAttribute(XNamespace.Xmlns + "p", ns.NamespaceName), new XAttribute("versione", Format), header, body);
        var xml = FatturaPaXmlBuilder.Serialize(new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), root));
        var errors = FatturaPaSchemaValidator.Errors(xml);
        return errors.Count == 0
            ? xml
            : throw SelfBillingErrors.Rule("xml_invalid", SelfBillingMessages.XmlInvalid, ("errors", string.Join(" | ", errors.Take(3))));
    }

    private static XElement Text(string name, string value, int max = 200)
    {
        // The schema admits Basic Latin and Latin-1 only.
        var clean = new string([.. value.Select(c => c is (>= ' ' and <= '~') or (>= '\u00a0' and <= '\u00ff') ? c : '?')]).Trim();
        return new XElement(name, clean.Length > max ? clean[..max] : clean);
    }

    private static string VatCode(SelfBillingParty party)
    {
        var code = CountryPrefix.Replace((party.VatNumber ?? string.Empty).Trim().ToUpperInvariant(), string.Empty);
        return code.Length > 0 ? code : throw Missing(party, "vat_number");
    }

    private static Exception Missing(SelfBillingParty party, string field) =>
        SelfBillingErrors.Rule("party_data_missing", SelfBillingMessages.PartyDataMissing, ("party", party.Name), ("field", field));

    private static XElement Transmission(SelfBillingRun run, SelfBillingParty company, string companyVat)
    {
        var code = (company.SdiCode ?? string.Empty).Trim().ToUpperInvariant();
        var hasCode = code.Length == NoRecipient.Length && code.All(char.IsAsciiLetterOrDigit) && !string.Equals(code, NoRecipient, StringComparison.Ordinal);
        return new XElement(
            "DatiTrasmissione",
            new XElement("IdTrasmittente", new XElement("IdPaese", "IT"), Text("IdCodice", companyVat, 28)),
            new XElement("ProgressivoInvio", run.SdiProgressive),
            new XElement("FormatoTrasmissione", Format),
            new XElement("CodiceDestinatario", hasCode ? code : NoRecipient),
            !hasCode && !string.IsNullOrWhiteSpace(company.Pec) ? Text("PECDestinatario", company.Pec, 256) : null);
    }

    private static void RequireSeat(SelfBillingParty party, bool italian)
    {
        if (string.IsNullOrWhiteSpace(party.Street))
        {
            throw Missing(party, "street");
        }

        if (string.IsNullOrWhiteSpace(party.PostalCode))
        {
            throw Missing(party, "postal_code");
        }

        if (string.IsNullOrWhiteSpace(party.City))
        {
            throw Missing(party, "city");
        }

        if (italian && string.IsNullOrWhiteSpace(party.Province))
        {
            throw Missing(party, "province");
        }
    }

    private static XElement PartyBlock(string tag, SelfBillingParty party, string vatCode, string? regime)
    {
        var italian = string.Equals(party.Country, "IT", StringComparison.Ordinal);
        RequireSeat(party, italian);
        var isPerson = !string.IsNullOrWhiteSpace(party.FirstName) && !string.IsNullOrWhiteSpace(party.LastName);
        var postalCode = italian || (party.PostalCode!.Length == ForeignPostalCode.Length && party.PostalCode.All(char.IsAsciiDigit)) ? party.PostalCode! : ForeignPostalCode;
        var registry = isPerson
            ? new XElement("Anagrafica", Text("Nome", party.FirstName!, 60), Text("Cognome", party.LastName!, 60))
            : new XElement("Anagrafica", Text("Denominazione", party.Name, 80));
        return new XElement(
            tag,
            new XElement(
                "DatiAnagrafici",
                new XElement("IdFiscaleIVA", new XElement("IdPaese", party.Country), Text("IdCodice", vatCode, 28)),
                party.FiscalCode is null ? null : Text("CodiceFiscale", party.FiscalCode.ToUpperInvariant(), 16),
                registry,
                regime is null ? null : new XElement("RegimeFiscale", regime)),
            new XElement(
                "Sede",
                Text("Indirizzo", party.Street!, 60),
                Text("CAP", postalCode, 5),
                Text("Comune", party.City!, 60),
                italian ? Text("Provincia", party.Province!.ToUpperInvariant(), 2) : null,
                new XElement("Nazione", party.Country)));
    }

    private static XElement General(SelfBillingRun run, SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines, string statement)
    {
        var signed = agreement.AcceptanceSignedOn ?? (agreement.AcceptedAt is { } at ? DateOnly.FromDateTime(at) : null);
        var document = new XElement(
            "DatiGeneraliDocumento",
            new XElement("TipoDocumento", run.DocumentType),
            new XElement("Divisa", run.Currency),
            new XElement("Data", IsoDate(run.DocumentDate!.Value)),
            Text("Numero", run.DocumentNumber!, 20),
            new XElement("ImportoTotaleDocumento", SelfBillingMath.Text2(run.TotalGross)),
            statement.Chunk(200).Select(part => Text("Causale", new string(part))));
        var linked = string.Equals(run.DocumentType, "TD20", StringComparison.Ordinal) && lines.Count > 0
            ? new XElement("DatiFattureCollegate", Text("IdDocumento", lines[0].SourceReference ?? agreement.AgreementNumber, 20), new XElement("Data", IsoDate(lines[0].PerformanceDate)))
            : null;
        var notes = lines
            .Where(l => string.Equals(l.SourceKind, SelfBillingVocabulary.ReceiptLineKind, StringComparison.Ordinal) && !string.IsNullOrEmpty(l.SourceReference))
            .GroupBy(l => l.SourceReference!, StringComparer.Ordinal)
            .Select(g => new XElement(
                "DatiDDT",
                Text("NumeroDDT", g.Key, 20),
                new XElement("DataDDT", IsoDate(g.First().PerformanceDate)),
                g.Select(l => new XElement("RiferimentoNumeroLinea", l.LineNumber))));
        return new XElement(
            "DatiGenerali",
            document,
            new XElement("DatiContratto", Text("IdDocumento", agreement.AgreementNumber, 20), signed is { } day ? new XElement("Data", IsoDate(day)) : null),
            linked,
            notes);
    }

    private static string? NatureOf(SelfBillingRunLine line) => line.VatRate != 0m ? null : RequireNature(line);

    private static string RequireNature(SelfBillingRunLine line) =>
        IsNature(line.VatNature) ? line.VatNature! : throw SelfBillingErrors.Rule("vat_nature_missing", SelfBillingMessages.VatNatureMissing, ("line", line.LineNumber));

    private static XElement Goods(SelfBillingAgreement agreement, IReadOnlyList<SelfBillingRunLine> lines)
    {
        var details = lines.Select(line =>
        {
            var nature = NatureOf(line);
            return new XElement(
                "DettaglioLinee",
                new XElement("NumeroLinea", line.LineNumber),
                Text("Descrizione", line.Description, 1000),
                new XElement("Quantita", SelfBillingMath.Text4(line.Quantity)),
                string.IsNullOrWhiteSpace(line.Uom) ? null : Text("UnitaMisura", line.Uom, 10),
                new XElement("PrezzoUnitario", SelfBillingMath.Text4(line.UnitPrice)),
                new XElement("PrezzoTotale", SelfBillingMath.Text2(line.NetAmount)),
                new XElement("AliquotaIVA", SelfBillingMath.Text2(line.VatRate)),
                nature is null ? null : new XElement("Natura", nature));
        }).ToList();
        var summaries = SelfBillingMath.Totals(lines.Select(l => (l.VatRate, l.VatNature, l.NetAmount)), agreement.VatLegalReference).Breakdown.Select(row =>
        {
            var reference = row.Nature is null ? null : agreement.VatLegalReference ?? LegalReferences.GetValueOrDefault(row.Nature);
            return new XElement(
                "DatiRiepilogo",
                new XElement("AliquotaIVA", row.Rate),
                row.Nature is null ? null : new XElement("Natura", row.Nature),
                new XElement("ImponibileImporto", row.Taxable),
                new XElement("Imposta", row.Tax),
                row.Nature is null ? new XElement("EsigibilitaIVA", "I") : null,
                reference is null ? null : Text("RiferimentoNormativo", reference, 100));
        });
        return new XElement("DatiBeniServizi", details, summaries);
    }

    private static XElement Payment(SelfBillingRun run, SelfBillingParty supplier)
    {
        var iban = string.Concat((supplier.Iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        return new XElement(
            "DatiPagamento",
            new XElement("CondizioniPagamento", "TP02"),
            new XElement(
                "DettaglioPagamento",
                new XElement("ModalitaPagamento", PaymentMode),
                run.PaymentDueDate is { } due ? new XElement("DataScadenzaPagamento", IsoDate(due)) : null,
                new XElement("ImportoPagamento", SelfBillingMath.Text2(run.TotalGross)),
                IbanPattern.IsMatch(iban) ? new XElement("IBAN", iban) : null));
    }

    private static string IsoDate(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
