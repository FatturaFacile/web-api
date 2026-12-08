// <copyright file="XmlPreflightPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// The preventive schema pipeline: picks the check of a schema, switched off globally or per schema by the options.
/// </summary>
/// <param name="checks">The registered checks.</param>
/// <param name="options">The settings.</param>
public sealed class XmlPreflightPipeline(IEnumerable<IXmlSchemaCheck> checks, IOptions<FiscalEngineOptions> options)
{
    private readonly Dictionary<string, IXmlSchemaCheck> _checks = checks.ToDictionary(c => c.Schema, StringComparer.Ordinal);

    /// <summary>Recognises the schema family of a document from its root element and namespace.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The identifier, or <see langword="null"/>.</returns>
    public static string? Detect(string xml) => XmlSchemaFiles.TryLoad(xml)?.Root is { } root ? Family(root.Name) : null;

    /// <summary>Gets the registered schemas, sorted by identifier.</summary>
    /// <returns>The schemas.</returns>
    public IReadOnlyList<XmlSchemaDto> Schemas() => [.. _checks.Values.OrderBy(c => c.Schema, StringComparer.Ordinal).Select(c => new XmlSchemaDto(c.Schema, c.Version))];

    /// <summary>Validates a document.</summary>
    /// <param name="schema">The schema identifier.</param>
    /// <param name="xml">The document.</param>
    /// <returns>The report.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The schema is not registered.</exception>
    public XmlPreflightReportDto Check(string schema, string xml)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(xml);
        var check = _checks.TryGetValue(schema, out var found) ? found : throw FiscalEngineErrors.Schema(schema);
        var enabled = options.Value.PreflightEnabled && !options.Value.DisabledSchemas.Contains(schema, StringComparer.Ordinal);
        var errors = enabled ? check.Errors(xml) : [];
        return new XmlPreflightReportDto(schema, check.Version, enabled, errors.Count == 0, errors);
    }

    private static string? Family(XName root)
    {
        var name = root.LocalName;
        var space = root.NamespaceName;
        return name switch
        {
            "FatturaElettronica" => "fatturapa",
            "Fornitura" when space.Contains("agenziaentrate.gov.it", StringComparison.Ordinal) => "lipe",
            _ when space.Contains("eCH-0217", StringComparison.Ordinal) => "suissetax",
            _ when string.Equals(space, "urn:swiss-ebill:invoice:1", StringComparison.Ordinal) => "ebill",
            "Document" when space.Contains("pain.001", StringComparison.Ordinal) => "pain.001",
            "Document" when space.Contains("pain.008", StringComparison.Ordinal) => "pain.008",
            "xbrl" when space.Contains("xbrl.org/2003/instance", StringComparison.Ordinal) => "xbrl",
            "RT" or "ricevutaTelematica" or "paaSILInviaRT" => "pagopa-rt",
            "FlussoRiversamento" or "flussoRiversamento" or "FDR" => "pagopa-fdr",
            _ => null,
        };
    }
}
