// <copyright file="Pain008SchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// ISO 20022 customer direct debit initiation (pain.008.001.02).
/// </summary>
public sealed class Pain008SchemaCheck : IXmlSchemaCheck
{
    private const string SchemaFile = "pain.008.001.02.xsd";

    /// <inheritdoc/>
    public string Schema => "pain.008";

    /// <inheritdoc/>
    public string Version => SchemaFile;

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml) =>
        XmlSchemaFiles.TryLoad(xml) is { } document ? XmlSchemaFiles.Validate(document, SchemaFile) : [XmlSchemaFiles.Malformed];
}
