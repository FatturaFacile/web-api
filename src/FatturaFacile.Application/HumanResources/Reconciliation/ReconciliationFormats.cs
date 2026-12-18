// <copyright file="ReconciliationFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The formats a locked payroll month can be exported in, and the jurisdictions an export can be limited to.</summary>
public static class ReconciliationFormats
{
    /// <summary>The CSV extract of the Libro Unico del Lavoro.</summary>
    public const string LulCsv = "lul_csv";

    /// <summary>The JSON document of the attendance for the Libro Unico del Lavoro.</summary>
    public const string LulJson = "lul_json";

    /// <summary>The XML document of the attendance for the Libro Unico del Lavoro.</summary>
    public const string LulXml = "lul_xml";

    /// <summary>The ELM-ready salary declaration structure of the attendance period.</summary>
    public const string SwissdecElm = "swissdec_elm";

    /// <summary>Every jurisdiction.</summary>
    public const string AllJurisdictions = "all";

    /// <summary>The XML namespace of the attendance document.</summary>
    public const string XmlNamespace = "urn:fatturafacile:hr:lul-attendance:1.0";

    /// <summary>Gets the formats.</summary>
    public static IReadOnlyList<string> All { get; } = [LulCsv, LulJson, LulXml, SwissdecElm];

    /// <summary>Gets the accepted jurisdictions.</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = ["CH", "IT", AllJurisdictions];
}
