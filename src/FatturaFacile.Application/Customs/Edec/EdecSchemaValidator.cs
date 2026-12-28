// <copyright file="EdecSchemaValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace FatturaFacile.Application.Customs.Edec;

/// <summary>Validates declaration messages against the e-dec schema v4.0 published by BAZG, kept unchanged.</summary>
public static class EdecSchemaValidator
{
    private const string Resource = "FatturaFacile.Application.Customs.Edec.edec_v_4_0.xsd";

    private const string ReceiptResource = "FatturaFacile.Application.Customs.Edec.edecReceiptResponse_v_3_0.xsd";

    private static readonly Lazy<XmlSchemaSet> Schemas = new(() => Load(Resource));

    private static readonly Lazy<XmlSchemaSet> ReceiptSchemas = new(() => Load(ReceiptResource));

    /// <summary>Lists the schema violations of a message.</summary>
    /// <param name="xml">The message.</param>
    /// <returns>The violations, empty when the message is valid.</returns>
    public static IReadOnlyList<string> Errors(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var errors = new List<string>();
        XDocument.Parse(xml).Validate(Schemas.Value, (_, args) => errors.Add(args.Message));
        return errors;
    }

    /// <summary>Lists where an assessment decision departs from the edecReceipt response schema v3.0.</summary>
    /// <param name="document">The decision.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<string> ReceiptErrors(XDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var errors = new List<string>();
        document.Validate(ReceiptSchemas.Value, (_, args) => errors.Add(args.Message));
        return errors;
    }

    private static XmlSchemaSet Load(string resource)
    {
        using var stream = typeof(EdecSchemaValidator).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException("The e-dec schema is missing from the assembly.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var schemas = new XmlSchemaSet { XmlResolver = null };
        _ = schemas.Add(targetNamespace: null, reader);
        schemas.Compile();
        return schemas;
    }
}
