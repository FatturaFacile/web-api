// <copyright file="PagoPaCanonical.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Namespace agnostic reading of a pagoPA payload: the elements are found by local name, as the consuming parsers do (Laravel
/// "PayloadReader"), and collected into a canonical document the profile schema can validate.
/// </summary>
public static class PagoPaCanonical
{
    /// <summary>Loads a payload.</summary>
    /// <param name="xml">The payload.</param>
    /// <returns>The root, or <see langword="null"/> when the payload is empty, not well-formed or declares a DTD.</returns>
    public static XElement? Load(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var payload = xml.Trim();
        return XmlSchemaFiles.DeclaresDocType(payload) ? null : XmlSchemaFiles.TryLoad(payload)?.Root;
    }

    /// <summary>Gets the first non-empty value among candidate local names.</summary>
    /// <param name="context">The element searched with its descendants.</param>
    /// <param name="names">The candidate names, in order of preference.</param>
    /// <returns>The trimmed value, or <see langword="null"/>.</returns>
    public static string? Text(XElement context, params string[] names)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(names);
        return names
            .Select(name => context.DescendantsAndSelf().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal))?.Value.Trim())
            .FirstOrDefault(value => !string.IsNullOrEmpty(value));
    }

    /// <summary>Builds an element when the value is present, so the schema decides whether it was required.</summary>
    /// <param name="name">The element name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public static XElement? Optional(string name, string? value) => value is null ? null : new XElement(name, value);

    /// <summary>Builds an amount element, in cents when the payload states cents, else in euros.</summary>
    /// <param name="centsName">The element of an amount in cents.</param>
    /// <param name="euroName">The element of an amount in euros.</param>
    /// <param name="cents">The value in cents.</param>
    /// <param name="euro">The value in euros.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public static XElement? Amount(string centsName, string euroName, string? cents, string? euro) =>
        cents is not null ? new XElement(centsName, cents) : Optional(euroName, euro);
}
