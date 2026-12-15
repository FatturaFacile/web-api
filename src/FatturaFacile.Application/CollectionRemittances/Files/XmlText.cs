// <copyright file="XmlText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>Writes an XML document with its UTF-8 declaration.</summary>
public static class XmlText
{
    /// <summary>Writes the document.</summary>
    /// <param name="root">The root element.</param>
    /// <returns>The XML.</returns>
    public static string Write(XElement root)
    {
        ArgumentNullException.ThrowIfNull(root);
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root + "\n";
    }
}
