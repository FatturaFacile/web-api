// <copyright file="IXmlSchemaCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Checks an XML document against one schema before it is signed or transmitted (Laravel "XmlSchemaValidatorInterface").
/// </summary>
public interface IXmlSchemaCheck
{
    /// <summary>Gets the stable identifier of the schema family.</summary>
    public string Schema { get; }

    /// <summary>Gets the schema version label.</summary>
    public string Version { get; }

    /// <summary>Validates a document.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The violations, empty when the document is valid.</returns>
    public IReadOnlyList<string> Errors(string xml);
}
