// <copyright file="FatturaPaDocumentLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Loads untrusted XML: no document type definition and no external resource.
/// </summary>
public static class FatturaPaDocumentLoader
{
    /// <summary>
    /// Parses a document.
    /// </summary>
    /// <param name="xml">The text.</param>
    /// <returns>The document, or <see langword="null"/> when it is not well formed.</returns>
    public static XDocument? TryLoad(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        try
        {
            using var text = new StringReader(xml.TrimStart('\uFEFF', ' ', '\t', '\r', '\n'));
            using var reader = XmlReader.Create(text, settings);
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            return null;
        }
    }

    /// <summary>
    /// The first descendant with a local name.
    /// </summary>
    /// <param name="node">Where to look.</param>
    /// <param name="name">The local name.</param>
    /// <returns>The trimmed text, or <see langword="null"/> when there is no such element.</returns>
    public static string? Text(XContainer node, string name)
    {
        ArgumentNullException.ThrowIfNull(node);
        return node.Descendants().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal))?.Value.Trim();
    }
}
