// <copyright file="XbrlInstanceCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// XBRL 2.1 instance: the structural profile plus the references a schema cannot state (schemaRef, contexts and units).
/// </summary>
public sealed class XbrlInstanceCheck : IXmlSchemaCheck
{
    private const string Profile = "xbrl-instance-profile-v1.xsd";

#pragma warning disable S5332 // An XML namespace is an identifier, not a network endpoint.
    private static readonly XNamespace Instance = "http://www.xbrl.org/2003/instance";
    private static readonly XNamespace Linkbase = "http://www.xbrl.org/2003/linkbase";
    private static readonly XNamespace XLink = "http://www.w3.org/1999/xlink";
#pragma warning restore S5332

    /// <inheritdoc/>
    public string Schema => "xbrl";

    /// <inheritdoc/>
    public string Version => "XBRL 2.1 instance profile v1";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        return XmlSchemaFiles.DeclaresDocType(xml) ? [XmlSchemaFiles.DocTypeRefused] : Inspect(xml);
    }

    private static IReadOnlyList<string> Inspect(string xml) => XmlSchemaFiles.TryLoad(xml) is { Root: { } root } document
        ? [.. XmlSchemaFiles.Validate(document, Profile).Concat(ReferenceErrors(root)).Distinct(StringComparer.Ordinal)]
        : [XmlSchemaFiles.Malformed];

    private static HashSet<string> Ids(XElement root, string name) => root
        .Elements(Instance + name)
        .Where(_ => root.Name == Instance + "xbrl")
        .Select(e => (string?)e.Attribute("id") ?? string.Empty)
        .Where(id => id.Length > 0)
        .ToHashSet(StringComparer.Ordinal);

    private static IEnumerable<string> ReferenceErrors(XElement root)
    {
        var isInstance = root.Name == Instance + "xbrl";
        List<XElement> references = isInstance ? [.. root.Elements(Linkbase + "schemaRef")] : [];
        if (references.Count == 0)
        {
            yield return "The XBRL instance has no schemaRef to the taxonomy entry point.";
        }

        if (references.Exists(r => string.IsNullOrWhiteSpace((string?)r.Attribute(XLink + "href"))))
        {
            yield return "The XBRL schemaRef has no xlink:href.";
        }

        var contexts = Ids(root, "context");
        var units = Ids(root, "unit");
        if (contexts.Count == 0)
        {
            yield return "The XBRL instance has no context.";
        }

        foreach (var fact in root.Elements().Where(e => isInstance && e.Name.Namespace != Instance && e.Name.Namespace != Linkbase))
        {
            var prefix = fact.GetPrefixOfNamespace(fact.Name.Namespace);
            var name = string.IsNullOrEmpty(prefix) ? fact.Name.LocalName : $"{prefix}:{fact.Name.LocalName}";
            var context = (string?)fact.Attribute("contextRef") ?? string.Empty;
            if (!contexts.Contains(context))
            {
                yield return $"The fact {name} refers to the unknown context \"{context}\".";
            }

            var unit = (string?)fact.Attribute("unitRef") ?? string.Empty;
            if (unit.Length > 0 && !units.Contains(unit))
            {
                yield return $"The fact {name} refers to the unknown unit \"{unit}\".";
            }
        }
    }
}
