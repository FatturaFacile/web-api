// <copyright file="ItalianVatLipeSchema.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Schema;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Checks a LIPE file against the structural profile of the module. The profile is not the official schema of the Agenzia
/// delle Entrate: the file must still pass the official control software.
/// </summary>
public static class ItalianVatLipeSchema
{
    private const string ResourceName = "FatturaFacile.Application.ItalianVat.Lipe.lipe-ivp18-profile.xsd";

    /// <summary>Validates a document.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The errors, empty when the document is valid.</returns>
    /// <exception cref="InvalidOperationException">The embedded profile is missing.</exception>
    public static IReadOnlyList<string> Errors(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var schemas = new XmlSchemaSet { XmlResolver = null };
        using (var resource = typeof(ItalianVatLipeSchema).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("The LIPE schema profile is missing."))
        using (var schemaReader = XmlReader.Create(resource, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
        {
            _ = schemas.Add(targetNamespace: null, schemaReader);
        }

        List<string> errors = [];
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            ValidationType = ValidationType.Schema,
            Schemas = schemas,
        };
        settings.ValidationEventHandler += (_, e) => errors.Add(e.Message);

        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            while (reader.Read())
            {
                // Reading validates the document as a side effect.
            }
        }
        catch (XmlException)
        {
            return ["The LIPE document is not well-formed XML."];
        }

        return errors;
    }
}
