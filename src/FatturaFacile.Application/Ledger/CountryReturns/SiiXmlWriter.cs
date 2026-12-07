// <copyright file="SiiXmlWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Writes a SII book as an XML file (Laravel "LocalizationPackController@sii"). No Laravel source was available, so the document is a
/// simplified form of the AEAT "SuministroLRFacturasEmitidas" and "SuministroLRFacturasRecibidas" messages: the header with the
/// holder, and a record per VAT line with the period, the invoice, the rate, the base and the tax. It is not signed or schema checked.
/// </summary>
public static class SiiXmlWriter
{
    /// <summary>
    /// The version of the SII interface written in the header.
    /// </summary>
    public const string InterfaceVersion = "1.1";

    /// <summary>
    /// Writes a book.
    /// </summary>
    /// <param name="type">The book: "issued" or "received".</param>
    /// <param name="register">The VAT register of the period.</param>
    /// <param name="holderName">The name of the holder (the company).</param>
    /// <param name="holderTaxId">The NIF of the holder.</param>
    /// <param name="first">The first day of the period.</param>
    /// <param name="last">The last day of the period.</param>
    /// <returns>The XML file.</returns>
    public static LedgerExportFile Write(string type, VatRegisterDto register, string holderName, string holderTaxId, DateOnly first, DateOnly last)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(register);
        ArgumentNullException.ThrowIfNull(holderName);
        ArgumentNullException.ThrowIfNull(holderTaxId);
        var issued = string.Equals(type, SiiTypes.Issued, StringComparison.Ordinal);
        var suffix = issued ? "Emitidas" : "Recibidas";
        var root = new XElement(
            "SuministroLRFacturas" + suffix,
            new XElement(
                "Cabecera",
                new XElement("IDVersionSii", InterfaceVersion),
                new XElement("Titular", new XElement("NombreRazon", holderName), new XElement("NIF", holderTaxId)),
                new XElement("TipoComunicacion", "A0")));
        foreach (var line in register.Lines)
        {
            root.Add(Record(issued, suffix, line));
        }

        using MemoryStream stream = new();
        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true };
        using (var writer = XmlWriter.Create(stream, settings))
        {
            new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), root).Save(writer);
        }

        var name = $"sii-{type}-{LedgerDateFormat.Day(first)}-{LedgerDateFormat.Day(last)}.xml";
        return new LedgerExportFile(stream.ToArray(), "application/xml", name);
    }

    private static XElement Record(bool issued, string suffix, VatRegisterLineDto line)
    {
        var date = DateOnly.ParseExact(line.PostingDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new XElement(
            "RegistroLRFacturas" + suffix,
            new XElement(
                "PeriodoLiquidacion",
                new XElement("Ejercicio", date.Year.ToString(CultureInfo.InvariantCulture)),
                new XElement("Periodo", date.Month.ToString("00", CultureInfo.InvariantCulture))),
            new XElement(
                "IDFactura",
                new XElement("NumSerieFactura", line.EntryNumber),
                new XElement("FechaExpedicionFactura", date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture))),
            new XElement("DescripcionOperacion", line.Description),
            new XElement(
                "DesgloseIVA",
                new XElement(
                    "DetalleIVA",
                    new XElement("TipoImpositivo", Number(line.VatRate ?? 0m)),
                    new XElement("BaseImponible", Number(line.TaxableAmount)),
                    new XElement(issued ? "CuotaRepercutida" : "CuotaSoportada", Number(line.VatAmount)))));
    }

    private static string Number(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
