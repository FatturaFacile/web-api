// <copyright file="CensusExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The CSV and XML exports of a census declaration.
/// </summary>
public static class CensusExport
{
    private static readonly char[] QuoteTriggers = [',', '"', '\\', '\n', '\r', '\t', ' '];

    private static readonly string[] Header =
        ["census_year", "country", "apiary_code", "registry_code", "name", "municipality", "province_canton", "apiary_type", "hives", "nuclei"];

    /// <summary>Writes the comma separated export; cells a spreadsheet would run as a formula are neutralised.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The UTF-8 bytes.</returns>
    public static byte[] Csv(CensusDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        var text = new StringBuilder();
        _ = text.AppendJoin(',', Header).Append('\n');
        foreach (var apiary in CensusViews.Snapshot(declaration))
        {
            string[] cells =
            [
                Number(declaration.CensusYear),
                declaration.Country,
                apiary.Code,
                apiary.RegistryCode ?? string.Empty,
                apiary.Name,
                apiary.Municipality ?? string.Empty,
                apiary.ProvinceCanton ?? string.Empty,
                apiary.ApiaryType,
                Number(apiary.Hives),
                Number(apiary.Nuclei),
            ];
            _ = text.AppendJoin(',', cells.Select(Field)).Append('\n');
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    /// <summary>Writes the structured XML export.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The UTF-8 bytes.</returns>
    public static byte[] Xml(CensusDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        var root = new XElement(
            "BeekeepingCensus",
            new XAttribute("year", declaration.CensusYear),
            new XAttribute("country", declaration.Country),
            new XAttribute("totalHives", declaration.TotalHives),
            new XAttribute("totalNuclei", declaration.TotalNuclei),
            CensusViews.Snapshot(declaration).Select(apiary => new XElement(
                "Apiary",
                new XAttribute("code", apiary.Code),
                new XElement("RegistryCode", apiary.RegistryCode ?? string.Empty),
                new XElement("Name", apiary.Name),
                new XElement("Municipality", apiary.Municipality ?? string.Empty),
                new XElement("ProvinceCanton", apiary.ProvinceCanton ?? string.Empty),
                new XElement("Type", apiary.ApiaryType),
                new XElement("Hives", apiary.Hives),
                new XElement("Nuclei", apiary.Nuclei))));

        return Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root.ToString(SaveOptions.DisableFormatting) + "\n");
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Field(string value)
    {
        var safe = LedgerAccountsExporter.Neutralize(value);
        return safe.IndexOfAny(QuoteTriggers) < 0 ? safe : "\"" + safe.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
