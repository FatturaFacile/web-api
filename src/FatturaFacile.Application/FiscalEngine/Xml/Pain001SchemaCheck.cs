// <copyright file="Pain001SchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// ISO 20022 customer credit transfer (pain.001.001.03 and .09); the namespace of the document selects the schema.
/// </summary>
public sealed class Pain001SchemaCheck : IXmlSchemaCheck
{
    private const string NamespacePrefix = "urn:iso:std:iso:20022:tech:xsd:";
    private static readonly string[] Supported = ["pain.001.001.03", "pain.001.001.09"];

    /// <inheritdoc/>
    public string Schema => "pain.001";

    /// <inheritdoc/>
    public string Version => "pain.001.001.03 / pain.001.001.09";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml) =>
        XmlSchemaFiles.TryLoad(xml) is { } document ? Inspect(document) : [XmlSchemaFiles.Malformed];

    private static IReadOnlyList<string> Inspect(XDocument document)
    {
        var namespaceName = document.Root!.Name.NamespaceName;
        var version = Array.Find(Supported, v => string.Equals(NamespacePrefix + v, namespaceName, StringComparison.Ordinal));
        return version is null
            ? [$"The ISO 20022 namespace {namespaceName} is not a supported pain.001 version."]
            : XmlSchemaFiles.Validate(document, version + ".xsd");
    }
}
