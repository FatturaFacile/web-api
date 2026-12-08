// <copyright file="XmlSchemaFiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Safe loading (no DTD, no external resources) and validation against the schemas bundled with the fiscal engine.
/// </summary>
public static class XmlSchemaFiles
{
    /// <summary>The message of a document that is not well-formed.</summary>
    public const string Malformed = "The document is not well-formed XML.";

    /// <summary>The message of a document with a DOCTYPE or entity declaration.</summary>
    public const string DocTypeRefused = "Documents with a DOCTYPE or entity declaration are refused.";

    private const string ResourcePrefix = "FatturaFacile.Application.FiscalEngine.Xml.Resources.";

    private static readonly ConcurrentDictionary<string, XmlSchemaSet> Compiled = new(StringComparer.Ordinal);

    /// <summary>Whether the document declares a DOCTYPE or an entity.</summary>
    /// <param name="xml">The document.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool DeclaresDocType(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        return xml.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase) || xml.Contains("<!ENTITY", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Loads a document.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The document, or <see langword="null"/> when it is not well-formed or declares a DTD.</returns>
    public static XDocument? TryLoad(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            return XDocument.Load(reader, LoadOptions.SetLineInfo);
        }
        catch (XmlException)
        {
            return null;
        }
    }

    /// <summary>Validates a loaded document against a bundled schema; a root the schema does not declare is a violation.</summary>
    /// <param name="document">The document.</param>
    /// <param name="fileName">The schema file.</param>
    /// <returns>The distinct violations.</returns>
    public static IReadOnlyList<string> Validate(XDocument document, string fileName)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        var schemas = Compiled.GetOrAdd(fileName, Compile);
        var root = document.Root!.Name;
        if (!schemas.GlobalElements.Contains(new XmlQualifiedName(root.LocalName, root.NamespaceName)))
        {
            return [$"The element {root.LocalName} is not declared by the schema."];
        }

        var errors = new List<string>();
        document.Validate(schemas, (_, args) => errors.Add($"{args.Message} (line {args.Exception.LineNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)})"));
        return [.. errors.Distinct(StringComparer.Ordinal)];
    }

    private static XmlSchemaSet Compile(string fileName)
    {
        using var stream = typeof(XmlSchemaFiles).Assembly.GetManifestResourceStream(ResourcePrefix + fileName)
            ?? throw new InvalidOperationException($"The embedded schema {fileName} is missing.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var set = new XmlSchemaSet { XmlResolver = null };
        _ = set.Add(targetNamespace: null, reader);
        set.Compile();
        return set;
    }
}
