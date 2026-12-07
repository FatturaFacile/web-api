// <copyright file="SwissSettlementDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The Swiss documents of a settlement (Laravel "TaxSettlementExportService::swissStatementCsv", "swissStatementPdf" and
/// "swissEstvXml"): the statement of the ESTV boxes as CSV or PDF and the ESTV XML. They are made from the boxes the calculation
/// stored, so a settlement of another country has none and is refused.
/// </summary>
public static class SwissSettlementDocuments
{
    private static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["200"] = "Total consideration",
        ["299"] = "Taxable turnover",
        ["399"] = "Total tax due",
        ["400"] = "Input tax",
        ["479"] = "Total deductions",
        ["500"] = "Amount payable",
        ["510"] = "Credit in favour of the taxable person",
    };

    /// <summary>
    /// Reads the boxes of a settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The boxes: code, label and amount.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The settlement has no Swiss boxes.</exception>
    public static IReadOnlyList<SwissBox> Boxes(VatSettlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        var stored = string.IsNullOrWhiteSpace(settlement.EstvBoxesJson)
            ? []
            : JsonSerializer.Deserialize<List<Dictionary<string, string>>>(settlement.EstvBoxesJson) ?? [];
        List<SwissBox> boxes = [];
        foreach (var entry in stored)
        {
            var code = entry.GetValueOrDefault("code", string.Empty);
            var amount = decimal.Parse(entry.GetValueOrDefault("amount", "0"), CultureInfo.InvariantCulture);
            boxes.Add(new SwissBox(code, Labels.GetValueOrDefault(code, "Box"), amount));
        }

        return boxes.Count == 0
            ? throw TaxSettlementErrors.Refuse("country", "Only the settlements of a Swiss company have ESTV boxes.")
            : boxes;
    }

    /// <summary>
    /// Builds the statement as a CSV file.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Csv(VatSettlement settlement)
    {
        var boxes = Boxes(settlement);
        StringBuilder text = new();
        _ = text.Append("box,description,amount\r\n");
        foreach (var box in boxes)
        {
            _ = text.Append(box.Code).Append(',').Append('"').Append(box.Label).Append('"').Append(',').Append(Amount(box.Amount)).Append("\r\n");
        }

        return new LedgerExportFile(Encoding.UTF8.GetBytes(text.ToString()), "text/csv", FileName(settlement, "csv"));
    }

    /// <summary>
    /// Builds the statement as a PDF file.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Pdf(VatSettlement settlement)
    {
        var boxes = Boxes(settlement);
        List<string> lines =
        [
            $"Period: {settlement.SettlementPeriod} ({LedgerDateFormat.Day(settlement.PeriodFrom)} to {LedgerDateFormat.Day(settlement.PeriodTo)})",
            $"Currency: {settlement.Currency}",
            $"Status: {settlement.Status}",
            string.Empty,
            .. boxes.Select(b => $"{b.Code}  {b.Label}: {Amount(b.Amount)}"),
        ];
        return new LedgerExportFile(SimplePdfWriter.Write("Swiss VAT statement", lines), "application/pdf", FileName(settlement, "pdf"));
    }

    /// <summary>
    /// Builds the ESTV XML of the settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="uid">The UID (MWST number) of the company.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile EstvXml(VatSettlement settlement, string? uid)
    {
        var boxes = Boxes(settlement);
        XElement root = new(
            "EstvVatReturn",
            new XAttribute("period", settlement.SettlementPeriod),
            new XAttribute("from", LedgerDateFormat.Day(settlement.PeriodFrom)),
            new XAttribute("to", LedgerDateFormat.Day(settlement.PeriodTo)),
            new XAttribute("currency", settlement.Currency),
            new XElement("Uid", uid ?? string.Empty),
            new XElement("Method", settlement.Regime),
            new XElement("Boxes", boxes.Select(b => new XElement("Box", new XAttribute("code", b.Code), new XAttribute("amount", Amount(b.Amount))))));
        var document = new XDocument(new XDeclaration("1.0", "utf-8", standalone: null), root);
        return new LedgerExportFile(Encoding.UTF8.GetBytes(document.Declaration + "\n" + document.Root), "application/xml", FileName(settlement, "xml"));
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string FileName(VatSettlement settlement, string extension) =>
        $"swiss-vat-{settlement.SettlementPeriod}.{extension}";
}
