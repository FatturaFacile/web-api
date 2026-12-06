// <copyright file="FatturaPaTestXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builds small FatturaPA documents for the received invoice tests.
/// </summary>
public static class FatturaPaTestXml
{
    public const string SupplierVat = "09876543210";

    public static string Build(FatturaPaSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);
        var (recipientVat, number, date, documentType, net, taxRate) = (spec.RecipientVat, spec.Number, spec.Date, spec.DocumentType, spec.Net, spec.TaxRate);
        var (supplierVat, supplierName, withholding, competence, recipientFiscalCode) = (spec.SupplierVat, spec.SupplierName, spec.Withholding, spec.Competence, spec.RecipientFiscalCode);
        var tax = Math.Round(net * taxRate / 100m, 2, MidpointRounding.AwayFromZero);
        var total = net + tax;
        var line = new XElement(
            "DettaglioLinee",
            new XElement("NumeroLinea", 1),
            new XElement("Descrizione", "Consulting"),
            new XElement("Quantita", Format(1m)),
            new XElement("UnitaMisura", "h"),
            new XElement("PrezzoUnitario", Format(net)),
            new XElement("PrezzoTotale", Format(net)),
            new XElement("AliquotaIVA", Format(taxRate)));
        if (competence)
        {
            line.Add(new XElement("DataInizioPeriodo", "2026-01-01"), new XElement("DataFinePeriodo", "2026-03-31"));
        }

        if (withholding)
        {
            line.Add(new XElement("Ritenuta", "SI"));
        }

        var general = new XElement(
            "DatiGeneraliDocumento",
            new XElement("TipoDocumento", documentType),
            new XElement("Divisa", "EUR"),
            new XElement("Data", date),
            new XElement("Numero", number),
            new XElement("ImportoTotaleDocumento", Format(total)));
        if (withholding)
        {
            general.Add(new XElement(
                "DatiRitenuta",
                new XElement("TipoRitenuta", "RT01"),
                new XElement("ImportoRitenuta", Format(20m)),
                new XElement("AliquotaRitenuta", Format(20m)),
                new XElement("CausalePagamento", "A")));
        }

        var recipient = new XElement("DatiAnagrafici", new XElement("IdFiscaleIVA", new XElement("IdPaese", "IT"), new XElement("IdCodice", recipientVat)));
        if (recipientFiscalCode is not null)
        {
            recipient.Add(new XElement("CodiceFiscale", recipientFiscalCode));
        }

        var document = new XElement(
            "FatturaElettronica",
            new XElement(
                "FatturaElettronicaHeader",
                new XElement(
                    "CedentePrestatore",
                    new XElement(
                        "DatiAnagrafici",
                        new XElement("IdFiscaleIVA", new XElement("IdPaese", "IT"), new XElement("IdCodice", supplierVat)),
                        new XElement("Anagrafica", new XElement("Denominazione", supplierName)))),
                new XElement("CessionarioCommittente", recipient)),
            new XElement(
                "FatturaElettronicaBody",
                new XElement("DatiGenerali", general),
                new XElement(
                    "DatiBeniServizi",
                    line,
                    new XElement("DatiRiepilogo", new XElement("ImponibileImporto", Format(net)), new XElement("Imposta", Format(tax)))),
                new XElement(
                    "DatiPagamento",
                    new XElement("DettaglioPagamento", new XElement("DataScadenzaPagamento", "2026-04-05")))));
        return new XDocument(new XDeclaration("1.0", "UTF-8", null), document).Declaration + Environment.NewLine + document;
    }

    private static string Format(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
