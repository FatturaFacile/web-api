// <copyright file="FatturaPaStylesheetRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Xsl;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Renders a file in the readable form accountants know: "ministerial" applies the official Agenzia delle Entrate
/// stylesheet of the format; any other style, whose stylesheet is not installed, uses <see cref="FatturaPaHtmlRenderer"/>.
/// </summary>
public static class FatturaPaStylesheetRenderer
{
    /// <summary>The style of the official stylesheet.</summary>
    public const string Ministerial = "ministerial";

    /// <summary>The style of the AssoSoftware stylesheet, which is not bundled.</summary>
    public const string AssoSoftware = "assosoftware";

    private const string ResourcePrefix = "FatturaFacile.Application.Sdi.Xml.Resources.";

    private static readonly Lazy<XslCompiledTransform> Ordinary = new(() => Compile("fatturapa_ordinaria_v1.2.3.xsl"));
    private static readonly Lazy<XslCompiledTransform> PublicAdministration = new(() => Compile("fatturapa_pa_v1.2.3.xsl"));
    private static readonly Lazy<XslCompiledTransform> Simplified = new(() => Compile("fatturapa_vfsm10_v1.0.2.xsl"));

    /// <summary>
    /// Renders a file. Anything but the "assosoftware" style is the ministerial one.
    /// </summary>
    /// <param name="xml">The file.</param>
    /// <param name="style">The style.</param>
    /// <returns>The HTML page.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The content is not a FatturaPA document.</exception>
    public static string Render(string xml, string? style)
    {
        // The fallback renderer also rejects anything that is not a FatturaPA document.
        var fallback = FatturaPaHtmlRenderer.Render(xml);
        if (string.Equals(style, AssoSoftware, StringComparison.Ordinal))
        {
            return fallback;
        }

        var document = FatturaPaDocumentLoader.TryLoad(xml)!;
        var transform = (string?)document.Root!.Attribute("versione") switch
        {
            "FPA12" => PublicAdministration.Value,
            "FSM10" => Simplified.Value,
            _ => Ordinary.Value,
        };

        using var input = document.CreateReader();
        using var output = new Utf8StringWriter();
        using (var writer = XmlWriter.Create(output, transform.OutputSettings))
        {
            transform.Transform(input, arguments: null, writer, documentResolver: XmlResolver.ThrowingResolver);
        }

        return output.ToString();
    }

    private static XslCompiledTransform Compile(string name)
    {
        using var stream = typeof(FatturaPaStylesheetRenderer).Assembly.GetManifestResourceStream(ResourcePrefix + name)
            ?? throw new InvalidOperationException($"The embedded stylesheet {name} is missing.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var transform = new XslCompiledTransform();
        transform.Load(reader, XsltSettings.Default, stylesheetResolver: XmlResolver.ThrowingResolver);
        return transform;
    }
}
