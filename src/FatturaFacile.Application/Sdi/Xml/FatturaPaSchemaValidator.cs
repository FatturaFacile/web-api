// <copyright file="FatturaPaSchemaValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Schema;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Validates a file against the official schema of its format: FPR12 and FPA12 share one, FSM10 has its own.
/// </summary>
public static class FatturaPaSchemaValidator
{
    private const string ResourcePrefix = "FatturaFacile.Application.Sdi.Xml.Resources.";
    private const string SimplifiedFormat = "FSM10";

    private static readonly Lazy<XmlSchemaSet> Ordinary = new(() => Compile("fatturapa-v1.2.3.xsd"));
    private static readonly Lazy<XmlSchemaSet> Simplified = new(() => Compile("fatturapa-fsm10-v1.0.2.xsd"));

    /// <summary>
    /// Validates a file.
    /// </summary>
    /// <param name="xml">The file.</param>
    /// <returns>The violations, empty when the file is valid.</returns>
    public static IReadOnlyList<string> Errors(string xml)
    {
        var document = FatturaPaDocumentLoader.TryLoad(xml);
        if (document?.Root is not { } root)
        {
            return ["The document is not well formed XML."];
        }

        var simplified = string.Equals((string?)root.Attribute("versione"), SimplifiedFormat, StringComparison.Ordinal);
        var schemas = (simplified ? Simplified : Ordinary).Value;
        var errors = new List<string>();
        if (!schemas.GlobalElements.Contains(new XmlQualifiedName(root.Name.LocalName, root.Name.NamespaceName)))
        {
            return [$"The element {root.Name.LocalName} is not declared by the FatturaPA schema."];
        }

        document.Validate(schemas, (_, args) => errors.Add(args.Message));
        return errors;
    }

    private static XmlSchemaSet Compile(string name)
    {
        var set = new XmlSchemaSet { XmlResolver = null };
        Add(set, "xmldsig-core-schema.xsd");
        Add(set, name);
        set.Compile();
        return set;
    }

    private static void Add(XmlSchemaSet set, string name)
    {
        using var stream = typeof(FatturaPaSchemaValidator).Assembly.GetManifestResourceStream(ResourcePrefix + name)
            ?? throw new InvalidOperationException($"The embedded schema {name} is missing.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        _ = set.Add(targetNamespace: null, reader);
    }
}
