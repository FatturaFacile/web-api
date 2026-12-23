// <copyright file="OssXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Builds the XML of an OSS / IOSS return and validates it against "oss-ioss-return-v1.xsd".</summary>
public static class OssXmlBuilder
{
    /// <summary>The schema version.</summary>
    public const string SchemaVersion = "oss-ioss-return-v1";

    private const string SchemaResource = "FatturaFacile.Application.TaxEngine.oss-ioss-return-v1.xsd";

    private static readonly XNamespace Ns = "urn:fatturafacile:oss:return:v1";

    private static readonly Lazy<XmlSchemaSet> Schemas = new(LoadSchemas);

    /// <summary>Builds the document.</summary>
    /// <param name="row">The return.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="identificationNumber">The VAT identification number.</param>
    /// <param name="generatedAt">The UTC generation time.</param>
    /// <returns>The XML.</returns>
    public static string Build(TaxEngineOssReturn row, IReadOnlyList<TaxEngineOssReturnLine> lines, string identificationNumber, DateTime generatedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(lines);
        var document = new XElement(
            Ns + "OssReturn",
            new XAttribute("version", "1.0"),
            new XElement(
                Ns + "Header",
                Text("Scheme", row.RegimeType),
                Text("IdentificationNumber", identificationNumber),
                Text("MemberStateOfIdentification", row.MemberStateOfIdentification),
                new XElement(
                    Ns + "Period",
                    Text("Year", row.QuarterPeriod[..4]),
                    Text("Quarter", row.QuarterPeriod[^1..]),
                    Text("StartDate", Date(row.PeriodStartDate)),
                    Text("EndDate", Date(row.PeriodEndDate))),
                Text("Currency", "EUR"),
                Text("GeneratedAt", generatedAt.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture))),
            new XElement(
                Ns + "Supplies",
                lines.Select(l => new XElement(
                    Ns + "Supply",
                    Text("ConsumptionMemberState", l.CountryIso2),
                    Text("TaxCategory", l.TaxCategory),
                    Text("VatRate", l.VatRateApplied.ToString("0.000", CultureInfo.InvariantCulture)),
                    Text("TaxableAmount", Amount(l.TaxableBaseEur)),
                    Text("VatAmount", Amount(l.VatAmountEur)),
                    Text("DocumentCount", l.InvoiceCount.ToString(CultureInfo.InvariantCulture))))),
            new XElement(
                Ns + "Totals",
                Text("TaxableAmount", Amount(row.TotalTaxableBaseEur)),
                Text("VatPayable", Amount(row.TotalOssVatPayableEur))));
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + document;
    }

    /// <summary>Gets the schema errors of a document.</summary>
    /// <param name="xml">The XML.</param>
    /// <returns>The errors; empty when valid.</returns>
    public static IReadOnlyList<string> Validate(string xml)
    {
        var errors = new List<string>();
        try
        {
            var document = XDocument.Parse(xml);
            document.Validate(Schemas.Value, (_, e) => errors.Add(e.Message));
            if (document.Root?.Name != Ns + "OssReturn")
            {
                errors.Add("The root element is not OssReturn.");
            }
        }
        catch (XmlException exception)
        {
            errors.Add(exception.Message);
        }

        return errors;
    }

    /// <summary>Gets the file name of a return.</summary>
    /// <param name="row">The return.</param>
    /// <returns>The name.</returns>
    public static string FileName(TaxEngineOssReturn row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var period = row.QuarterPeriod.Replace("-", string.Empty, StringComparison.Ordinal);
        var scheme = string.Equals(row.RegimeType, OssRegimeTypes.Ioss, StringComparison.Ordinal) ? "ioss" : "oss_union";
        return $"{scheme}_{row.MemberStateOfIdentification}_{period}.xml";
    }

    private static XElement Text(string name, string value) => new(Ns + name, value);

    private static string Date(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static XmlSchemaSet LoadSchemas()
    {
        using var stream = typeof(OssXmlBuilder).Assembly.GetManifestResourceStream(SchemaResource)
            ?? throw new InvalidOperationException("The OSS schema resource is missing.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var schemas = new XmlSchemaSet { XmlResolver = null };
        _ = schemas.Add(targetNamespace: null, reader);
        schemas.Compile();
        return schemas;
    }
}
