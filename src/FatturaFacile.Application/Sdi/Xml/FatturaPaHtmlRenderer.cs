// <copyright file="FatturaPaHtmlRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Renders a FatturaPA file as a read-only HTML page labelled with the element names of the schema. Every value is
/// encoded and attachments are listed by name only.
/// </summary>
public static class FatturaPaHtmlRenderer
{
    private const string Head =
        "<!DOCTYPE html><html lang=\"it\"><head><meta charset=\"utf-8\"><meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; style-src 'unsafe-inline'\">"
        + "<title>FatturaPA</title><style>body{font:14px/1.4 sans-serif;margin:1.5rem;color:#222}h2{font-size:1rem;margin:1.2rem 0 .3rem;border-bottom:1px solid #ccc}"
        + "dl{display:grid;grid-template-columns:max-content 1fr;gap:.15rem 1rem;margin:.2rem 0}dt{color:#666}dd{margin:0}.sub{margin-left:1rem}</style></head><body>";

    /// <summary>
    /// Renders a file.
    /// </summary>
    /// <param name="xml">The file.</param>
    /// <returns>The HTML page.</returns>
    /// <exception cref="BusinessRuleViolationException">The content is not a FatturaPA document.</exception>
    public static string Render(string xml)
    {
        var root = FatturaPaDocumentLoader.TryLoad(xml)?.Root;
        if (root is null || !string.Equals(root.Name.LocalName, "FatturaElettronica", StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(FatturaPaReader.InvalidFileCode, FatturaPaReader.InvalidFileMessage);
        }

        var page = new StringBuilder(Head).Append("<h1>").Append(Encode((string?)root.Attribute("versione") ?? string.Empty)).Append("</h1>");
        foreach (var block in root.Elements().SelectMany(part => part.Elements()))
        {
            _ = page.Append("<section><h2>").Append(Encode(block.Name.LocalName)).Append("</h2>");
            AppendBody(page, block);
            _ = page.Append("</section>");
        }

        return page.Append("</body></html>").ToString();
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private static void AppendRow(StringBuilder page, string name, string value) =>
        page.Append("<dt>").Append(Encode(name)).Append("</dt><dd>").Append(Encode(value)).Append("</dd>");

    private static void AppendBody(StringBuilder page, XElement element)
    {
        if (string.Equals(element.Name.LocalName, "Allegati", StringComparison.Ordinal))
        {
            _ = page.Append("<dl>");
            foreach (var name in new[] { "NomeAttachment", "FormatoAttachment" })
            {
                AppendRow(page, name, FatturaPaDocumentLoader.Text(element, name) ?? string.Empty);
            }

            _ = page.Append("</dl>");
            return;
        }

        var children = element.Elements().Where(e => !string.Equals(e.Name.LocalName, "Attachment", StringComparison.Ordinal)).ToList();
        var leaves = children.Where(e => !e.HasElements).ToList();
        if (leaves.Count > 0)
        {
            _ = page.Append("<dl>");
            leaves.ForEach(leaf => AppendRow(page, leaf.Name.LocalName, leaf.Value.Trim()));
            _ = page.Append("</dl>");
        }

        foreach (var child in children.Where(e => e.HasElements))
        {
            _ = page.Append("<div class=\"sub\"><strong>").Append(Encode(child.Name.LocalName)).Append("</strong>");
            AppendBody(page, child);
            _ = page.Append("</div>");
        }
    }
}
