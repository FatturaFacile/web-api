// <copyright file="MigrationFatturaPaReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Reads FatturaPA documents into customers, suppliers, products and invoices. DTDs and external entities are refused.</summary>
public static class MigrationFatturaPaReader
{
    private const long MaxCharacters = 10_000_000;

    private const int MaxDepth = 32;

    /// <summary>Reads the documents.</summary>
    /// <param name="documents">The named documents.</param>
    /// <param name="targets">The requested entities.</param>
    /// <param name="ownTaxIds">The normalized identifiers of the migrating business.</param>
    /// <returns>The rows; unreadable documents are listed as skipped.</returns>
    /// <exception cref="MigrationFileException">A document is refused.</exception>
    public static MigrationParsedFile Read(IReadOnlyList<(string Name, byte[] Content)> documents, IReadOnlyList<string> targets, IReadOnlyCollection<string> ownTaxIds)
    {
        ArgumentNullException.ThrowIfNull(documents);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(ownTaxIds);
        string[] kinds = [MigrationEntities.Customers, MigrationEntities.Vendors, MigrationEntities.Products, MigrationEntities.HistoricalInvoices];
        var found = kinds.ToDictionary(k => k, _ => new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal), StringComparer.Ordinal);
        var skipped = new List<string>();
        foreach (var (name, content) in documents)
        {
            var root = Load(content);
            var header = Child(root, "FatturaElettronicaHeader");
            var supplier = Child(header, "CedentePrestatore");
            var customer = Child(header, "CessionarioCommittente");
            if (root is null || !string.Equals(root.Name.LocalName, "FatturaElettronica", StringComparison.Ordinal) || supplier is null || customer is null)
            {
                skipped.Add(name);
                continue;
            }

            var seller = Party(supplier);
            var active = ownTaxIds.Contains(TaxKey(seller["vat_number"]), StringComparer.Ordinal) || ownTaxIds.Contains(TaxKey(seller["fiscal_code"]), StringComparer.Ordinal);
            var counterparty = active ? Party(customer) : seller;
            var key = new[] { counterparty["vat_number"], counterparty["fiscal_code"], counterparty["company_name"] }.Select(TaxKey).FirstOrDefault(k => k.Length > 0);
            if (key is not null)
            {
                _ = found[active ? MigrationEntities.Customers : MigrationEntities.Vendors].TryAdd(key, counterparty);
            }

            foreach (var body in root.Elements().Where(e => string.Equals(e.Name.LocalName, "FatturaElettronicaBody", StringComparison.Ordinal)))
            {
                AddBody(found, body, counterparty, active);
                if (found.Values.Sum(v => v.Count) > MigrationFileReader.MaxRows)
                {
                    throw new MigrationFileException("too_many_rows");
                }
            }
        }

        var rows = new List<MigrationSourceRow>();
        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var (entity, items) in found)
        {
            if (items.Count == 0 || (targets.Count > 0 && !targets.Contains(entity, StringComparer.Ordinal)))
            {
                continue;
            }

            headers[entity] = [.. items.First().Value.Keys];
            rows.AddRange(items.Select(i => new MigrationSourceRow(entity, i.Key.Length > 200 ? i.Key[..200] : i.Key, i.Value)));
        }

        return new MigrationParsedFile(headers, rows, skipped);
    }

    private static void AddBody(
        Dictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>> found,
        XElement body,
        Dictionary<string, string> counterparty,
        bool active)
    {
        var general = Child(Child(body, "DatiGenerali"), "DatiGeneraliDocumento");
        var number = Text(general, "Numero");
        var date = Text(general, "Data");
        if (number.Length == 0 || date.Length == 0)
        {
            return;
        }

        var goods = Child(body, "DatiBeniServizi");
        var summaries = Children(goods, "DatiRiepilogo").ToList();
        var net = summaries.Sum(s => Number(s, "ImponibileImporto"));
        var tax = summaries.Sum(s => Number(s, "Imposta"));
        var gross = Text(general, "ImportoTotaleDocumento").Length > 0 ? Number(general, "ImportoTotaleDocumento") : net + tax;
        var firstLine = string.Empty;
        foreach (var line in Children(goods, "DettaglioLinee"))
        {
            var description = Clip(Text(line, "Descrizione"), 1000);
            firstLine = firstLine.Length == 0 ? description : firstLine;
            var sku = Text(Child(line, "CodiceArticolo"), "CodiceValore");
            if (sku.Length == 0)
            {
                sku = "FPA-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(description.ToUpperInvariant())))[..10];
            }

            var price = Amount(Number(line, "PrezzoUnitario"));
            var unit = Text(line, "UnitaMisura");
            _ = found[MigrationEntities.Products].TryAdd(sku, Values(
                ("sku", Clip(sku, 50)),
                ("name", Clip(description, 200)),
                ("description", description),
                ("unit_measure", unit.Length == 0 ? "PZ" : Clip(unit, 20)),
                ("sale_price", active ? price : "0.00"),
                ("cost_price", active ? "0.00" : price),
                ("tax_rate", Amount(Number(line, "AliquotaIVA")))));
        }

        var currency = Text(general, "Divisa");
        _ = found[MigrationEntities.HistoricalInvoices].TryAdd($"{(active ? "A" : "P")}|{counterparty["vat_number"]}|{number}|{date}", Values(
            ("direction", active ? "active" : "passive"),
            ("invoice_number", Clip(number, 100)),
            ("date", date),
            ("due_date", Text(Child(Child(body, "DatiPagamento"), "DettaglioPagamento"), "DataScadenzaPagamento")),
            ("counterparty_name", counterparty["company_name"]),
            ("counterparty_vat", counterparty["vat_number"]),
            ("counterparty_country", counterparty["country"]),
            ("currency", currency.Length == 0 ? "EUR" : currency),
            ("total_net", Amount(net)),
            ("total_tax", Amount(tax)),
            ("total_gross", Amount(gross)),
            ("line_description", firstLine.Length == 0 ? Clip("FatturaPA " + number, 1000) : firstLine)));
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static XElement? Child(XElement? parent, string name) => Children(parent, name).FirstOrDefault();

    private static IEnumerable<XElement> Children(XElement? parent, string name) =>
        parent?.Elements().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal)) ?? [];

    private static string Clip(string value, int length) => value.Length > length ? value[..length] : value;

    private static XElement? Load(byte[] content)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxCharacters, CloseInput = false };
        try
        {
            // A first pass bounds the nesting before a tree is built.
            using (var probe = new MemoryStream(content, writable: false))
            using (var reader = XmlReader.Create(probe, settings))
            {
                while (reader.Read())
                {
                    if (reader.Depth > MaxDepth)
                    {
                        throw new MigrationFileException("unreadable_file");
                    }
                }
            }

            using var stream = new MemoryStream(content, writable: false);
            using var tree = XmlReader.Create(stream, settings);
            return XDocument.Load(tree).Root;
        }
        catch (XmlException exception)
        {
            throw new MigrationFileException("unreadable_file", exception);
        }
    }

    private static decimal Number(XElement? parent, string name) =>
        decimal.TryParse(Text(parent, name), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && Math.Abs(value) <= MigrationValues.MaxAmount ? value : 0m;

    private static Dictionary<string, string> Party(XElement element)
    {
        var registry = Child(element, "DatiAnagrafici");
        var name = Child(registry, "Anagrafica");
        var vat = Child(registry, "IdFiscaleIVA");
        var seat = Child(element, "Sede");
        var contacts = Child(element, "Contatti");
        var company = Text(name, "Denominazione");
        if (company.Length == 0)
        {
            company = $"{Text(name, "Nome")} {Text(name, "Cognome")}".Trim();
        }

        var country = Text(vat, "IdPaese");
        country = country.Length == 0 ? Text(seat, "Nazione") : country;
        return Values(
            ("company_name", Clip(company.Length == 0 ? Text(vat, "IdCodice") : company, 255)),
            ("country", country.Length == 0 ? "IT" : country.ToUpperInvariant()),
            ("vat_number", Text(vat, "IdCodice")),
            ("fiscal_code", Text(registry, "CodiceFiscale")),
            ("street", Text(seat, "Indirizzo")),
            ("postal_code", Text(seat, "CAP")),
            ("city", Text(seat, "Comune")),
            ("email", Text(contacts, "Email")),
            ("phone", Text(contacts, "Telefono")));
    }

    private static string TaxKey(string value)
    {
        var clean = Contact.NormalizeIdentifier(value) ?? string.Empty;
        return clean.StartsWith("IT", StringComparison.Ordinal) && clean.Length == 13 ? clean[2..] : clean;
    }

    private static string Text(XElement? parent, string name)
    {
        var value = Child(parent, name)?.Value.Trim() ?? string.Empty;
        return Clip(value, MigrationFileReader.MaxCellLength);
    }

    private static Dictionary<string, string> Values(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
}
