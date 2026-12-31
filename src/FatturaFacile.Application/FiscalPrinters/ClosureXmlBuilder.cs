// <copyright file="ClosureXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The Z report of a closure as XML: "COR10" for Italy, a daily closure report for Switzerland.</summary>
public static class ClosureXmlBuilder
{
    /// <summary>Writes the report.</summary>
    /// <param name="device">The device.</param>
    /// <param name="date">The closed day.</param>
    /// <param name="totals">The totals.</param>
    /// <returns>The XML document.</returns>
    public static string Build(FiscalPrinterDevice device, DateOnly date, ZReportTotals totals)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(totals);
        var day = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var root = string.Equals(device.CountryCode, "IT", StringComparison.Ordinal) ? Italian(device, day, totals) : Swiss(device, day, totals);
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root;
    }

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static XElement Italian(FiscalPrinterDevice device, string day, ZReportTotals totals) =>
        new(
            "DatiCorrispettivi",
            new XAttribute("versione", "COR10"),
            new XElement("Trasmissione", new XElement("Formato", "COR10")),
            new XElement(
                "DatiRT",
                new XElement("Matricola", device.MatricolaRt ?? string.Empty),
                new XElement("DataOraRilevazione", day + "T23:59:59"),
                new XElement("NumeroZ", totals.ZReportNumber),
                totals.VatBreakdown.Select(r => new XElement(
                    "Riepilogo",
                    new XElement("IVA", new XElement("AliquotaIVA", Money(r.Rate)), r.Nature is null ? null : new XElement("Natura", r.Nature)),
                    new XElement("Ammontare", Money(r.Net)),
                    new XElement("ImportoParziale", Money(r.Gross)),
                    new XElement("Imposta", Money(r.Vat)))),
                new XElement(
                    "Totali",
                    new XElement("NumeroDocCommerciali", totals.ReceiptsCount),
                    new XElement("NumeroDocAnnullati", totals.VoidsCount),
                    new XElement("NumeroDocResi", totals.ReturnsCount),
                    new XElement("PagatoContanti", Money(totals.TotalCash)),
                    new XElement("PagatoElettronico", Money(totals.TotalElectronic)))));

    private static XElement Swiss(FiscalPrinterDevice device, string day, ZReportTotals totals) =>
        new(
            "DailyClosure",
            new XAttribute("country", "CH"),
            new XElement("UidMwst", device.UidMwst ?? string.Empty),
            new XElement("Date", day),
            new XElement("ClosureNumber", totals.ZReportNumber),
            totals.VatBreakdown.Select(r => new XElement(
                "MwstSummary",
                new XAttribute("rate", Money(r.Rate)),
                new XElement("Net", Money(r.Net)),
                new XElement("Mwst", Money(r.Vat)),
                new XElement("Gross", Money(r.Gross)))),
            new XElement("Receipts", totals.ReceiptsCount),
            new XElement("Voids", totals.VoidsCount),
            new XElement("Returns", totals.ReturnsCount),
            new XElement("Cash", Money(totals.TotalCash)),
            new XElement("Electronic", Money(totals.TotalElectronic)),
            new XElement("Total", Money(totals.TotalAmount)));
}
