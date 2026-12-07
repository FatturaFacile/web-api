// <copyright file="VatPeriodSettlementDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Builds the PDF and XML documents of a locked VAT period from its identity and the snapshot of its calculation.
/// </summary>
[SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The object and array enumerators are structs whose Dispose is a no-op; they are enumerated to completion.")]
public static class VatPeriodSettlementDocuments
{
    private const string XmlRoot = "VatSettlementPeriod";
    private const string ArrayItem = "Item";

    /// <summary>
    /// Builds the PDF of a period: its identity and the figures of the snapshot.
    /// </summary>
    /// <param name="period">The period settlement.</param>
    /// <returns>The PDF file.</returns>
    public static LedgerExportFile Pdf(VatSettlementPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        List<string> lines =
        [
            $"Jurisdiction: {period.Jurisdiction}",
            $"Period: {period.PeriodType} {LedgerDateFormat.Day(period.PeriodFrom)} - {LedgerDateFormat.Day(period.PeriodTo)}",
            $"Regime: {period.Regime}",
            $"Status: {period.Status}",
            $"Payable amount: {VatSettlementDto.Two(period.PayableAmount)}",
            string.Empty,
        ];
        using var document = JsonDocument.Parse(period.CalculationJson);
        if (document.RootElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (property.Value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Null))
                {
                    lines.Add($"{property.Name.Replace('_', ' ')}: {property.Value}");
                }
            }
        }

        return new LedgerExportFile(SimplePdfWriter.Write("VAT settlement", lines), "application/pdf", FileName(period, "pdf"));
    }

    /// <summary>
    /// Builds the XML of a period: its identity and the snapshot of the calculation as nested elements.
    /// </summary>
    /// <param name="period">The period settlement.</param>
    /// <returns>The XML file.</returns>
    public static LedgerExportFile Xml(VatSettlementPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        using var document = JsonDocument.Parse(period.CalculationJson);
        var root = new XElement(
            XmlRoot,
            new XElement("Jurisdiction", period.Jurisdiction),
            new XElement("PeriodType", period.PeriodType),
            new XElement("PeriodFrom", LedgerDateFormat.Day(period.PeriodFrom)),
            new XElement("PeriodTo", LedgerDateFormat.Day(period.PeriodTo)),
            new XElement("Regime", period.Regime),
            new XElement("Basis", period.Basis),
            new XElement("Status", period.Status),
            new XElement("PayableAmount", VatSettlementDto.Two(period.PayableAmount)),
            Element("Calculation", document.RootElement));
        var xml = new XDocument(new XDeclaration("1.0", "utf-8", standalone: null), root);
        return new LedgerExportFile(Encoding.UTF8.GetBytes(xml.Declaration + "\n" + xml.Root), "application/xml", FileName(period, "xml"));
    }

    private static XElement Element(string name, JsonElement value)
    {
        var element = new XElement(name);
        if (value.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in value.EnumerateObject())
            {
                element.Add(Element(Pascal(property.Name), property.Value));
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in value.EnumerateArray())
            {
                element.Add(Element(ArrayItem, item));
            }
        }
        else if (value.ValueKind != JsonValueKind.Null)
        {
            element.Value = value.ToString();
        }

        return element;
    }

    private static string Pascal(string snake) =>
        string.Concat(snake.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(part => string.Concat(char.ToUpperInvariant(part[0]).ToString(), part.AsSpan(1))));

    private static string FileName(VatSettlementPeriod period, string extension) =>
        $"vat-settlement-{period.PeriodType}-{LedgerDateFormat.Day(period.PeriodFrom)}.{extension}";
}
