// <copyright file="FatturaPaReferenceWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Writes the reference blocks of DatiGenerali: order, contract, convention or receipt (CIG and CUP), linked invoices
/// and delivery notes.
/// </summary>
public static class FatturaPaReferenceWriter
{
    private const int IdentifierMaxLength = 20;

    /// <summary>
    /// The reference blocks in the order of the schema.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The elements.</returns>
    public static IEnumerable<XElement> Blocks(FatturaPaSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var blocks = new List<XElement>(source.IsSelfInvoice ? [] : Traceability(source));

        if (source.Linked is { } linked)
        {
            blocks.Add(Linked("DatiFattureCollegate", linked));
        }

        blocks.AddRange(source.Advances
            .Where(a => !string.Equals(a.Number, source.Linked?.Number, StringComparison.Ordinal))
            .Select(a => Linked("DatiFattureCollegate", a)));
        blocks.AddRange(source.DeliveryNotes.Select(DeliveryNote));
        return blocks;
    }

    private static XElement Linked(string name, LinkedDocumentReference reference) => new(
        name,
        reference.LineNumbers.Order().Select(LineNumber),
        new XElement("IdDocumento", FatturaPaText.Cut(reference.Number, IdentifierMaxLength)),
        new XElement("Data", FatturaPaText.Date(reference.Date)),
        reference.Item is { } item ? new XElement("NumItem", item.ToString(CultureInfo.InvariantCulture)) : null);

    private static XElement DeliveryNote(LinkedDocumentReference reference) => new(
        "DatiDDT",
        new XElement("NumeroDDT", FatturaPaText.Cut(reference.Number, IdentifierMaxLength)),
        new XElement("DataDDT", FatturaPaText.Date(reference.Date)),
        reference.LineNumbers.Order().Select(LineNumber));

    private static XElement LineNumber(int number) => new("RiferimentoNumeroLinea", number.ToString(CultureInfo.InvariantCulture));

    private static string? Code(string? value)
    {
        var code = string.Concat((value ?? string.Empty).Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        return code.Length == 0 ? null : code;
    }

    private static string? Trimmed(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : FatturaPaText.Cut(value.Trim(), IdentifierMaxLength);

    private static string ElementFor(string? block) => block switch
    {
        "order" => "DatiOrdineAcquisto",
        "convention" => "DatiConvenzione",
        "receipt" => "DatiRicezione",
        _ => "DatiContratto",
    };

    /// <summary>
    /// A block names its lines only when the CIG and CUP differ between lines.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The blocks.</returns>
    private static IEnumerable<XElement> Traceability(FatturaPaSource source)
    {
        var invoice = source.Invoice;
        var groups = source.Items
            .Select((item, index) => (Cig: Code(item.PaCig) ?? Code(invoice.PaCig), Cup: Code(item.PaCup) ?? Code(invoice.PaCup), Number: index + 1))
            .GroupBy(line => (line.Cig, line.Cup), line => line.Number)
            .Select(group => (group.Key.Cig, group.Key.Cup, Lines: group.ToList()))
            .ToList();
        var id = Trimmed(invoice.PaReferenceId);

        foreach (var (cig, cup, lines) in groups)
        {
            if (cig is null && cup is null && id is null)
            {
                continue;
            }

            var identifier = id ?? Trimmed(cig ?? cup);
            yield return new XElement(
                ElementFor(invoice.PaReferenceBlock),
                groups.Count > 1 || lines.Count < source.Items.Count ? lines.Select(LineNumber) : null,
                new XElement("IdDocumento", identifier),
                invoice.PaReferenceDate is { } date ? new XElement("Data", FatturaPaText.Date(date)) : null,
                FatturaPaText.Optional("CodiceCUP", cup),
                FatturaPaText.Optional("CodiceCIG", cig));
        }
    }
}
