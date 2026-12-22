// <copyright file="SelfInvoiceXmlValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Validates the file of a self-invoice (Laravel "SelfInvoiceXmlValidator"): the type, the issuer and the currency, then the official
/// schema and the congruity rules of SDI.
/// </summary>
public static class SelfInvoiceXmlValidator
{
    /// <summary>Validates the file.</summary>
    /// <param name="xml">The file.</param>
    /// <returns>The errors; empty when the file is valid.</returns>
    public static IReadOnlyList<string> Errors(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        XDocument document;
        try
        {
            document = XDocument.Parse(xml);
        }
        catch (XmlException)
        {
            return ["Malformed XML payload."];
        }

        List<string> errors = [];
        var type = Value(document, "TipoDocumento");
        var knownType = SelfInvoiceDocumentTypes.All.Contains(type, StringComparer.Ordinal);
        if (!knownType)
        {
            errors.Add($"TipoDocumento '{type}' is not a supported self-invoice type.");
        }

        var issuer = Value(document, "SoggettoEmittente");
        if (knownType && SelfInvoiceDocumentTypes.IsSameParty(type))
        {
            if (issuer.Length > 0)
            {
                errors.Add("SoggettoEmittente must be omitted on same-party self-invoices (TD21, TD27).");
            }
        }
        else if (!string.Equals(issuer, SelfInvoiceDocumentTypes.BuyerIssuer, StringComparison.Ordinal))
        {
            errors.Add("SoggettoEmittente must be 'CC' for buyer-issued integration/self-invoices.");
        }

        if (!string.Equals(Value(document, "Divisa"), "EUR", StringComparison.Ordinal))
        {
            errors.Add("Divisa must be 'EUR' on Italian Esterometro/Reverse Charge XML.");
        }

        errors.AddRange(FatturaPaSchemaValidator.Errors(xml));
        foreach (var issue in FatturaPaCongruityValidator.Validate(xml).Errors)
        {
            errors.Add(issue.Path.Length > 0 ? $"{issue.Code} ({issue.Path})" : issue.Code);
        }

        return [.. errors.Distinct(StringComparer.Ordinal)];
    }

    private static string Value(XDocument document, string name) =>
        (document.Descendants().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal))?.Value ?? string.Empty).Trim();
}
