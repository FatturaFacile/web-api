// <copyright file="ArubaSimulatedInvoiceXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Builds the small FatturaPA document of an invoice the simulator receives: one line of consulting with 22% VAT.</summary>
public static class ArubaSimulatedInvoiceXml
{
    /// <summary>The VAT number of the simulated supplier.</summary>
    public const string SupplierVatCode = "09876543210";

    /// <summary>The name of the simulated supplier.</summary>
    public const string SupplierName = "Simulated Supplier";

    /// <summary>The net amount of the line.</summary>
    public const decimal Net = 100m;

    /// <summary>The rate of the VAT of the line, in percent.</summary>
    public const decimal TaxRate = 22m;

    /// <summary>Gets the total of the simulated invoice, VAT included.</summary>
    public static decimal Total { get; } = Net + Tax(Net);

    /// <summary>Builds the document.</summary>
    /// <param name="receiverCountry">The country of the receiver.</param>
    /// <param name="receiverVatCode">The VAT number of the receiver, or <see langword="null"/> when it has none.</param>
    /// <param name="receiverFiscalCode">The fiscal code of the receiver, or <see langword="null"/> when it has none.</param>
    /// <param name="number">The number of the invoice.</param>
    /// <param name="date">The date of the invoice.</param>
    /// <returns>The document, as UTF-8 text.</returns>
    public static string Build(string receiverCountry, string? receiverVatCode, string? receiverFiscalCode, string number, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(receiverCountry);
        ArgumentNullException.ThrowIfNull(number);
        var tax = Tax(Net);
        var recipient = new XElement("DatiAnagrafici");
        if (receiverVatCode is not null)
        {
            recipient.Add(new XElement("IdFiscaleIVA", new XElement("IdPaese", receiverCountry), new XElement("IdCodice", receiverVatCode)));
        }

        if (receiverFiscalCode is not null)
        {
            recipient.Add(new XElement("CodiceFiscale", receiverFiscalCode));
        }

        var document = new XElement(
            "FatturaElettronica",
            new XAttribute("versione", "FPR12"),
            new XElement(
                "FatturaElettronicaHeader",
                new XElement(
                    "CedentePrestatore",
                    new XElement(
                        "DatiAnagrafici",
                        new XElement("IdFiscaleIVA", new XElement("IdPaese", "IT"), new XElement("IdCodice", SupplierVatCode)),
                        new XElement("Anagrafica", new XElement("Denominazione", SupplierName)))),
                new XElement("CessionarioCommittente", recipient)),
            new XElement(
                "FatturaElettronicaBody",
                new XElement(
                    "DatiGenerali",
                    new XElement(
                        "DatiGeneraliDocumento",
                        new XElement("TipoDocumento", "TD01"),
                        new XElement("Divisa", "EUR"),
                        new XElement("Data", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                        new XElement("Numero", number),
                        new XElement("ImportoTotaleDocumento", Format(Total)))),
                new XElement(
                    "DatiBeniServizi",
                    new XElement(
                        "DettaglioLinee",
                        new XElement("NumeroLinea", 1),
                        new XElement("Descrizione", "Consulting"),
                        new XElement("Quantita", Format(1m)),
                        new XElement("UnitaMisura", "h"),
                        new XElement("PrezzoUnitario", Format(Net)),
                        new XElement("PrezzoTotale", Format(Net)),
                        new XElement("AliquotaIVA", Format(TaxRate))),
                    new XElement("DatiRiepilogo", new XElement("ImponibileImporto", Format(Net)), new XElement("Imposta", Format(tax)))),
                new XElement(
                    "DatiPagamento",
                    new XElement("DettaglioPagamento", new XElement("DataScadenzaPagamento", date.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))))));
        return new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), document).Declaration + Environment.NewLine + document;
    }

    private static decimal Tax(decimal net) => Math.Round(net * TaxRate / 100m, 2, MidpointRounding.AwayFromZero);

    private static string Format(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
