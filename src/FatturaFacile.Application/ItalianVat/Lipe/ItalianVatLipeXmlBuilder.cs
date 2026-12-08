// <copyright file="ItalianVatLipeXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Writes the XML file of the periodic VAT settlements communication (LIPE, supply IVP18): one module per month or quarter,
/// amounts with a decimal comma, boxes that are not positive left out.
/// </summary>
public static class ItalianVatLipeXmlBuilder
{
    /// <summary>The most modules of one communication.</summary>
    public const int MaxModules = 5;

    private const string Declaration = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n";
    private const int SuffixLength = 5;
    private const string Base36 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private static readonly XNamespace Iv = "urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp";

    private static readonly XNamespace Signature = "http://www.w3.org/2000/09/xmldsig#";

    /// <summary>Gets the file name: IT, the tax code, _LI_ and a five character base 36 progressive.</summary>
    /// <param name="taxCode">The sender tax code.</param>
    /// <param name="progressive">The progressive.</param>
    /// <returns>The file name.</returns>
    public static string FileName(string taxCode, int progressive)
    {
        var value = Math.Max(0, progressive);
        var suffix = new StringBuilder();
        do
        {
            _ = suffix.Insert(0, Base36[value % Base36.Length]);
            value /= Base36.Length;
        }
        while (value > 0);

        var padded = suffix.ToString().PadLeft(SuffixLength, '0');
        return $"IT{taxCode}_LI_{padded[^SuffixLength..]}.xml";
    }

    /// <summary>Formats an amount with two decimals and a decimal comma.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string FormatAmount(decimal value) => ItalianVatMoney.Text(value).Replace('.', ',');

    /// <summary>Builds one communication; the identity is read from the first module.</summary>
    /// <param name="modules">The modules, from 1 to 5, all monthly or all quarterly.</param>
    /// <returns>The document.</returns>
    /// <exception cref="ArgumentException">The modules cannot form one communication.</exception>
    public static string Build(IReadOnlyList<ItalianVatLipeModuleData> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        if (modules.Count is 0 or > MaxModules)
        {
            throw new ArgumentException("A LIPE communication holds from 1 to 5 modules.", nameof(modules));
        }

        var data = modules[0];
        if (modules.Any(m => (m.Month is null) != (data.Month is null)))
        {
            throw new ArgumentException("The modules of a LIPE communication must all be monthly or all quarterly.", nameof(modules));
        }

        var header = new XElement(Iv + "Intestazione", new XElement(Iv + "CodiceFornitura", "IVP18"));
        var front = new XElement(
            Iv + "Frontespizio",
            new XElement(Iv + "CodiceFiscale", data.TaxCode),
            new XElement(Iv + "AnnoImposta", data.Year.ToString(CultureInfo.InvariantCulture)),
            new XElement(Iv + "PartitaIVA", data.VatNumber));

        if (!string.IsNullOrWhiteSpace(data.DeclarantTaxCode))
        {
            header.Add(new XElement(Iv + "CodiceFiscaleDichiarante", data.DeclarantTaxCode), new XElement(Iv + "CodiceCarica", data.DeclarantRoleCode));
            front.Add(new XElement(Iv + "CFDichiarante", data.DeclarantTaxCode), new XElement(Iv + "CodiceCaricaDichiarante", data.DeclarantRoleCode));
        }

        front.Add(new XElement(Iv + "FirmaDichiarazione", "1"));

        var root = new XElement(
            Iv + "Fornitura",
            new XAttribute(XNamespace.Xmlns + "iv", Iv.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "ds", Signature.NamespaceName),
            header,
            new XElement(Iv + "Comunicazione", new XAttribute("identificativo", "00001"), front, new XElement(Iv + "DatiContabili", modules.Select(Module))));

        var text = new StringBuilder(Declaration);
        var settings = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true, NewLineChars = "\n" };
        using (var writer = XmlWriter.Create(text, settings))
        {
            root.Save(writer);
        }

        return text.Append('\n').ToString();
    }

    private static XElement Module(ItalianVatLipeModuleData data)
    {
        var period = data.Month is { } month
            ? new XElement(Iv + "Mese", month.ToString(CultureInfo.InvariantCulture))
            : new XElement(Iv + "Trimestre", (data.Quarter ?? 1).ToString(CultureInfo.InvariantCulture));
        var module = new XElement(Iv + "Modulo", period);

        if (data.Subcontracting)
        {
            module.Add(new XElement(Iv + "Subfornitura", "1"));
        }

        if (data.ExceptionalEvents is { } events)
        {
            module.Add(new XElement(Iv + "EventiEccezionali", events.ToString(CultureInfo.InvariantCulture)));
        }

        var difference = data.OutputVat - data.InputVat;
        Add(module, "TotaleOperazioniAttive", data.ActiveOperations);
        Add(module, "TotaleOperazioniPassive", data.PassiveOperations);
        Add(module, "IvaEsigibile", data.OutputVat);
        Add(module, "IvaDetratta", data.InputVat);
        Add(module, "IvaDovuta", difference);
        Add(module, "IvaCredito", -difference);
        Add(module, "DebitoPrecedente", data.PreviousDebit);
        Add(module, "CreditoPeriodoPrecedente", data.PreviousCredit);
        Add(module, "CreditoAnnoPrecedente", data.PreviousYearCredit);
        Add(module, "VersamentiAutoUE", data.EuAutoPayments);
        Add(module, "CreditiImposta", data.TaxCredits);
        Add(module, "InteressiDovuti", data.Interest);
        if (data.AdvanceMethod is { } method)
        {
            module.Add(new XElement(Iv + "Metodo", method.ToString(CultureInfo.InvariantCulture)));
        }

        Add(module, "Acconto", data.Advance);
        Add(module, "ImportoDaVersare", data.Payable);
        Add(module, "ImportoACredito", -data.Payable);
        return module;
    }

    private static void Add(XElement module, string name, decimal value)
    {
        if (value > 0m)
        {
            module.Add(new XElement(Iv + name, FormatAmount(value)));
        }
    }
}
