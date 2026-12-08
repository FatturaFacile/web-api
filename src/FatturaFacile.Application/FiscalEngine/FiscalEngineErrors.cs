// <copyright file="FiscalEngineErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.FiscalEngine;

/// <summary>
/// The problem codes of the fiscal engine.
/// </summary>
public static class FiscalEngineErrors
{
    /// <summary>No engine serves the country.</summary>
    public const string UnsupportedCountry = "fiscal_engine_unsupported_country";

    /// <summary>No rule is valid on the date.</summary>
    public const string RuleNotFound = "fiscal_engine_rule_not_found";

    /// <summary>The period overlaps another rule of the company.</summary>
    public const string RulePeriodOverlap = "fiscal_engine_rule_period_overlap";

    /// <summary>Statutory rules cannot be changed.</summary>
    public const string GlobalRuleReadOnly = "fiscal_engine_global_rule_read_only";

    /// <summary>The schema identifier is not registered.</summary>
    public const string UnknownXmlSchema = "fiscal_engine_unknown_xml_schema";

    /// <summary>The schema of the document could not be recognised.</summary>
    public const string XmlSchemaUndetected = "fiscal_engine_xml_schema_undetected";

    /// <summary>Creates the failure of a country without an engine.</summary>
    /// <param name="code">The country code.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Country(string code) => new(
        UnsupportedCountry,
        $"No fiscal engine is available for the country {code}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["country"] = code });

    /// <summary>Creates the failure of an unregistered schema.</summary>
    /// <param name="identifier">The identifier.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Schema(string identifier) => new(
        UnknownXmlSchema,
        $"The XML schema {identifier} is not registered.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["schema"] = identifier });
}
