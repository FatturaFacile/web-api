// <copyright file="WithholdingXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Writes the XML files of the module.</summary>
public static class WithholdingXml
{
    /// <summary>Removes the characters XML cannot hold.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The text without them.</returns>
    public static string Clean(string? value)
    {
        var source = value ?? string.Empty;
        var text = new StringBuilder(source.Length);
        var index = 0;
        while (index < source.Length)
        {
            var pair = index + 1 < source.Length && XmlConvert.IsXmlSurrogatePair(source[index + 1], source[index]);
            if (pair || XmlConvert.IsXmlChar(source[index]))
            {
                _ = text.Append(source, index, pair ? 2 : 1);
            }

            index += pair ? 2 : 1;
        }

        return text.ToString();
    }

    /// <summary>Writes a document with its declaration, in UTF-8.</summary>
    /// <param name="root">The root element.</param>
    /// <returns>The text.</returns>
    public static string Write(XElement root)
    {
        ArgumentNullException.ThrowIfNull(root);
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root + "\n";
    }
}
