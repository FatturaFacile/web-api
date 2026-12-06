// <copyright file="PriceCheckInvoiceLineReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// Reads the lines ("DettaglioLinee") of the FatturaPA XML of a supplier invoice for a price check (Laravel
/// "PurchasePriceCheckService::linesOf").
/// </summary>
public static class PriceCheckInvoiceLineReader
{
    private const string LineElement = "DettaglioLinee";

    /// <summary>
    /// Reads the lines of an invoice.
    /// </summary>
    /// <param name="xml">The XML of the invoice.</param>
    /// <returns>The lines, in document order.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The invoice has no XML, the XML cannot be read or it has no lines (a validation error, 422).</exception>
    public static IReadOnlyList<PriceCheckLineInput> Read(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            throw ProcurementErrors.RuleViolation(ProcurementErrors.GeneralField, "Give the invoice lines: this supplier invoice has no XML to read them from.");
        }

        var document = Load(xml);
        var lines = document.Descendants().Where(e => string.Equals(e.Name.LocalName, LineElement, StringComparison.Ordinal)).Select(Map).ToList();
        return lines.Count > 0
            ? lines
            : throw ProcurementErrors.RuleViolation(ProcurementErrors.GeneralField, "This supplier invoice has no lines in its XML.");
    }

    private static XDocument Load(string xml)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersFromEntities = 0 };
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw ProcurementErrors.RuleViolation(ProcurementErrors.GeneralField, "The XML of this supplier invoice cannot be read.");
        }
    }

    private static PriceCheckLineInput Map(XElement line)
    {
        var quantity = Text(line, "Quantita");
        return new PriceCheckLineInput
        {
            Code = Text(line.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, "CodiceArticolo", StringComparison.Ordinal)), "CodiceValore"),
            Description = Text(line, "Descrizione"),
            Quantity = quantity is null ? null : Number(quantity),
            UnitPrice = Number(Text(line, "PrezzoUnitario")) ?? 0m,
        };
    }

    private static decimal? Number(string? value) =>
        decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static string? Text(XElement? parent, string name)
    {
        var value = parent?.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal))?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
