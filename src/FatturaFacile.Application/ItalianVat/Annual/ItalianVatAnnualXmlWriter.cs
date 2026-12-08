// <copyright file="ItalianVatAnnualXmlWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Writes the XML file of the annual summary.
/// </summary>
public static class ItalianVatAnnualXmlWriter
{
    private const string Declaration = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n";

    /// <summary>Writes the document.</summary>
    /// <param name="summary">The summary.</param>
    /// <returns>The document.</returns>
    public static string Write(ItalianVatAnnualSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        var result = summary.Result;
        var root = new XElement(
            "RiepilogoDichiarazioneIvaAnnuale",
            new XAttribute("versione", "1"),
            new XAttribute("anno", summary.Year.ToString(CultureInfo.InvariantCulture)),
            new XElement(
                "Contribuente",
                new XElement("Denominazione", summary.Taxpayer.Name),
                new XElement("PartitaIVA", summary.Taxpayer.VatNumber),
                new XElement("CodiceFiscale", summary.Taxpayer.FiscalCode)),
            new XElement("Stato", summary.Status),
            new XElement("Riconciliata", summary.IsReconciled ? "true" : "false"),
            Register("RegistroVendite", summary.Registers.Sales),
            Register("RegistroAcquisti", summary.Registers.Purchases),
            Register("RegistroCorrispettivi", summary.Registers.Receipts),
            new XElement("LiquidazioniPeriodiche", summary.Settlements.Select(Period)),
            new XElement(
                "Risultato",
                new XElement("TotaleImpostaDovuta", result.TotalOutputVat),
                new XElement("TotaleImpostaDetratta", result.TotalInputVat),
                new XElement("PercentualeProRata", result.ProRataPercentage),
                new XElement("RettificaProRata", result.ProRataAdjustment),
                new XElement("CreditoAnnoPrecedente", result.PriorYearCredit),
                new XElement("Interessi", result.InterestTotal),
                new XElement("VersamentiEffettuati", result.PaidTotal),
                new XElement("DebitoAnnuale", result.AnnualDebit),
                new XElement("CreditoAnnuale", result.AnnualCredit)));

        var text = new StringBuilder(Declaration);
        var settings = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true, NewLineChars = "\n" };
        using (var writer = XmlWriter.Create(text, settings))
        {
            root.Save(writer);
        }

        return text.Append('\n').ToString();
    }

    private static XElement Register(string name, ItalianVatSummaryRegister content) => new(
        name,
        content.Rows.Select(row => new XElement(
            "Riepilogo",
            new XElement("AliquotaIVA", row.Rate),
            row.Nature is null ? null : new XElement("Natura", row.Nature),
            new XElement("ImponibileImporto", row.Taxable),
            new XElement("Imposta", row.Vat),
            new XElement("ImpostaDetraibile", row.DeductibleVat))),
        new XElement(
            "Totali",
            new XElement("Imponibile", content.Totals.Taxable),
            new XElement("Imposta", content.Totals.Vat),
            new XElement("ImpostaDetraibile", content.Totals.DeductibleVat)));

    /// <summary>
    /// The element names and the boolean text ("1" or empty) are those of the Laravel export.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The result.</returns>
    private static XElement Period(ItalianVatAnnualPeriod row) => new(
        "Periodo",
        new XElement("Settlementid", row.SettlementId.ToString()),
        new XElement("Periodfrom", row.PeriodFrom),
        new XElement("Periodto", row.PeriodTo),
        new XElement("Outputvat", row.OutputVat),
        new XElement("Inputvat", row.InputVat),
        new XElement("Interest", row.Interest),
        new XElement("Payable", row.Payable),
        new XElement("Ispaid", row.IsPaid ? "1" : string.Empty));
}
