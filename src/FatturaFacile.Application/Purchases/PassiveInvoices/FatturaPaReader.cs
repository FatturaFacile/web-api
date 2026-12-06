// <copyright file="FatturaPaReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Reads incoming FatturaPA (v1.2.x) documents into plain values: the seller, the addressee and one entry per
/// "FatturaElettronicaBody" (a file may carry several documents). Namespaces and prefixes are ignored, so every provider
/// flavour reads the same way; DTDs and external entities are refused (Laravel "FatturaPaParser").
/// </summary>
public static class FatturaPaReader
{
    /// <summary>
    /// The code of the error raised for a file that is not a FatturaPA document.
    /// </summary>
    public const string InvalidFileCode = "invalid_fatturapa";

    /// <summary>
    /// The message of the error raised for a file that is not a FatturaPA document.
    /// </summary>
    public const string InvalidFileMessage = "The file is not a valid FatturaPA document.";

    private const int CurrencyLength = 3;
    private const int Cents = 2;
    private const int DateLength = 10;

    /// <summary>
    /// Reads a FatturaPA file.
    /// </summary>
    /// <param name="xml">The file content.</param>
    /// <returns>The seller, the addressee and the documents.</returns>
    /// <exception cref="BusinessRuleViolationException">The content is not a FatturaPA document (code "invalid_fatturapa").</exception>
    public static FatturaPaFile Parse(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var root = Load(xml);
        var supplier = Find(root, "FatturaElettronicaHeader", "CedentePrestatore", "DatiAnagrafici") ?? throw Invalid();
        var recipient = Find(root, "FatturaElettronicaHeader", "CessionarioCommittente", "DatiAnagrafici");
        var bodies = Bodies(root);

        return new FatturaPaFile(
            ReadSupplier(supplier),
            recipient is null ? null : Value(recipient, "IdFiscaleIVA", "IdCodice"),
            recipient is null ? null : Value(recipient, "CodiceFiscale"),
            [.. bodies.Select(ReadDocument)]);
    }

    private static List<XElement> Bodies(XElement root)
    {
        var bodies = root.Elements().Where(e => IsNamed(e, "FatturaElettronicaBody")).ToList();
        return bodies.Count > 0 ? bodies : throw Invalid();
    }

    private static BusinessRuleViolationException Invalid() => new(InvalidFileCode, InvalidFileMessage);

    private static XElement Load(string xml)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersFromEntities = 0 };
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            var root = XDocument.Load(reader).Root;
            return root is not null && IsNamed(root, "FatturaElettronica") ? root : throw Invalid();
        }
        catch (XmlException exception)
        {
            throw new BusinessRuleViolationException(InvalidFileCode, InvalidFileMessage, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = exception.Message });
        }
    }

    private static FatturaPaParty ReadSupplier(XElement supplier)
    {
        var country = (Value(supplier, "IdFiscaleIVA", "IdPaese") ?? "IT").ToUpperInvariant();
        var vat = Value(supplier, "IdFiscaleIVA", "IdCodice");
        var fiscalCode = Value(supplier, "CodiceFiscale");
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper) || IsTooLong(vat) || IsTooLong(fiscalCode))
        {
            throw Invalid();
        }

        var name = Value(supplier, "Anagrafica", "Denominazione")
            ?? string.Join(' ', new[] { Value(supplier, "Anagrafica", "Nome"), Value(supplier, "Anagrafica", "Cognome") }.Where(part => part is not null));
        return new FatturaPaParty(country, vat, fiscalCode, name);
    }

    private static bool IsTooLong(string? value) => value?.Length > Contact.IdentifierMaxLength;

    private static FatturaPaDocument ReadDocument(XElement body)
    {
        var (net, tax, splitTax) = Summaries(body);
        var number = Value(body, "DatiGenerali", "DatiGeneraliDocumento", "Numero");
        var date = ParseDate(Value(body, "DatiGenerali", "DatiGeneraliDocumento", "Data"));
        var currency = Value(body, "DatiGenerali", "DatiGeneraliDocumento", "Divisa") ?? "EUR";
        var documentType = Value(body, "DatiGenerali", "DatiGeneraliDocumento", "TipoDocumento") ?? PassiveInvoiceStatuses.InvoiceDocumentType;
        var tooLong = number?.Length > PassiveInvoice.ShortTextMaxLength || documentType.Length > 10;
        if (number is null || date is null || tooLong || currency.Length != CurrencyLength)
        {
            throw Invalid();
        }

        var total = Value(body, "DatiGenerali", "DatiGeneraliDocumento", "ImportoTotaleDocumento");
        return new FatturaPaDocument(
            documentType,
            currency.ToUpperInvariant(),
            date.Value,
            number,
            Round(total is null ? net + tax : Amount(total)),
            Round(net),
            Round(tax),
            Round(splitTax),
            ParseDate(Value(body, "DatiPagamento", "DettaglioPagamento", "DataScadenzaPagamento")),
            ReadWithholdings(body),
            Round(Amount(Value(body, "DatiGenerali", "DatiGeneraliDocumento", "DatiBollo", "ImportoBollo"))),
            ReadLines(body));
    }

    private static (decimal Net, decimal Tax, decimal SplitTax) Summaries(XElement body)
    {
        var net = 0m;
        var tax = 0m;
        var splitTax = 0m;
        foreach (var summary in All(body, "DatiBeniServizi", "DatiRiepilogo"))
        {
            net += Amount(Value(summary, "ImponibileImporto"));
            var vat = Amount(Value(summary, "Imposta"));
            tax += vat;

            // EsigibilitaIVA S: the VAT of this summary line is paid by the buyer to the tax authority (split payment).
            if (string.Equals(Value(summary, "EsigibilitaIVA"), "S", StringComparison.OrdinalIgnoreCase))
            {
                splitTax += vat;
            }
        }

        return (net, tax, splitTax);
    }

    private static List<FatturaPaLine> ReadLines(XElement body)
    {
        var lines = new List<FatturaPaLine>();
        var index = 0;
        foreach (var line in All(body, "DatiBeniServizi", "DettaglioLinee"))
        {
            index++;
            var quantity = Value(line, "Quantita");
            var (start, end) = Competence(ParseDate(Value(line, "DataInizioPeriodo")), ParseDate(Value(line, "DataFinePeriodo")));
            lines.Add(new FatturaPaLine(
                int.TryParse(Value(line, "NumeroLinea"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : index,
                Value(line, "Descrizione") ?? string.Empty,
                quantity is null ? null : Amount(quantity),
                Truncate(Value(line, "UnitaMisura"), 50),
                Amount(Value(line, "PrezzoUnitario")),
                Amount(Value(line, "PrezzoTotale")),
                Amount(Value(line, "AliquotaIVA")),
                Truncate(Value(line, "Natura"), 10),
                start,
                end));
        }

        return lines;
    }

    private static (DateOnly? Start, DateOnly? End) Competence(DateOnly? start, DateOnly? end) =>
        start is { } from && end is { } to && to >= from ? (from, to) : (null, null);

    private static List<FatturaPaWithholding> ReadWithholdings(XElement body)
    {
        var flaggedBase = 0m;
        foreach (var line in All(body, "DatiBeniServizi", "DettaglioLinee").Where(IsWithholdingFlagged))
        {
            flaggedBase += Amount(Value(line, "PrezzoTotale"));
        }

        foreach (var fund in All(body, "DatiGenerali", "DatiGeneraliDocumento", "DatiCassaPrevidenziale").Where(IsWithholdingFlagged))
        {
            flaggedBase += Amount(Value(fund, "ImportoContributoCassa"));
        }

        return [.. All(body, "DatiGenerali", "DatiGeneraliDocumento", "DatiRitenuta").Select(block => ReadWithholding(block, Round(flaggedBase)))];
    }

    private static bool IsWithholdingFlagged(XElement node) => string.Equals(Value(node, "Ritenuta"), "SI", StringComparison.OrdinalIgnoreCase);

    private static FatturaPaWithholding ReadWithholding(XElement block, decimal flaggedBase)
    {
        var amount = Round(Amount(Value(block, "ImportoRitenuta")));
        var rate = Round(Amount(Value(block, "AliquotaRitenuta")));

        // The taxable amount is what the withheld amount is the rate of; without a rate, the flagged lines and funds.
        var taxable = rate > 0 ? Round(amount * 100m / rate) : flaggedBase;
        return new FatturaPaWithholding((Value(block, "TipoRitenuta") ?? PassiveInvoiceWithholding.DefaultType).ToUpperInvariant(), amount, rate, Value(block, "CausalePagamento"), taxable);
    }

    private static decimal Round(decimal amount) => Math.Round(amount, Cents, MidpointRounding.AwayFromZero);

    private static decimal Amount(string? value) =>
        decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0m;

    private static DateOnly? ParseDate(string? value)
    {
        var text = value is { Length: > DateLength } ? value[..DateLength] : value;
        return DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
    }

    private static string? Truncate(string? value, int max) => value is { } text && text.Length > max ? text[..max] : value;

    private static bool IsNamed(XElement element, string name) => string.Equals(element.Name.LocalName, name, StringComparison.Ordinal);

    private static XElement? Find(XElement node, params string[] path) => All(node, path).FirstOrDefault();

    private static IEnumerable<XElement> All(XElement node, params string[] path)
    {
        IEnumerable<XElement> current = [node];
        foreach (var name in path)
        {
            current = current.SelectMany(parent => parent.Elements().Where(child => IsNamed(child, name)));
        }

        return current;
    }

    private static string? Value(XElement node, params string[] path)
    {
        var text = Find(node, path)?.Value.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
