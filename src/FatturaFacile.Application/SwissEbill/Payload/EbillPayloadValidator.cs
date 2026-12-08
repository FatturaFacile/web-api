// <copyright file="EbillPayloadValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Schema;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Validates a payload against the XSD of the module before it leaves the system.
/// </summary>
public static class EbillPayloadValidator
{
    /// <summary>The namespace of the payload.</summary>
    public const string NamespaceUri = "urn:swiss-ebill:invoice:1";

    private const string Resource = "FatturaFacile.Application.SwissEbill.Payload.swiss-ebill-invoice.xsd";

    private static readonly Lazy<XmlSchemaSet> Schemas = new(Load);

    /// <summary>
    /// Checks a payload.
    /// </summary>
    /// <param name="xml">The XML.</param>
    /// <returns>The violations, empty when the XML fits the schema.</returns>
    public static IReadOnlyList<EbillViolation> Violations(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var violations = new List<EbillViolation>();
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            ValidationType = ValidationType.Schema,
            Schemas = Schemas.Value,
        };
        settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
        settings.ValidationEventHandler += (_, e) => violations.Add(new(
            "xsd_invalid",
            string.Create(CultureInfo.InvariantCulture, $"payload:{e.Message} (line {e.Exception.LineNumber})")));
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            while (reader.Read())
            {
                // The schema errors are collected by the handler while the document is read.
            }
        }
        catch (XmlException)
        {
            return [new("xml_malformed", "payload")];
        }

        return violations;
    }

    private static XmlSchemaSet Load()
    {
        using var stream = typeof(EbillPayloadValidator).Assembly.GetManifestResourceStream(Resource)
            ?? throw new InvalidOperationException("The eBill schema is missing from the assembly.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var set = new XmlSchemaSet { XmlResolver = null };
        _ = set.Add(NamespaceUri, reader);
        set.Compile();
        return set;
    }
}
