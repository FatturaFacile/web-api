// <copyright file="XbrlInstanceBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Writes the XBRL 2.1 instance of a dossier. Element names and values are escaped by the XML writer.</summary>
public static class XbrlInstanceBuilder
{
#pragma warning disable S5332 // An XML namespace is an identifier, not a network endpoint.
    /// <summary>The XBRL instance namespace.</summary>
    public static readonly XNamespace Xbrli = "http://www.xbrl.org/2003/instance";

    /// <summary>The linkbase namespace.</summary>
    public static readonly XNamespace Link = "http://www.xbrl.org/2003/linkbase";

    private static readonly XNamespace Xlink = "http://www.w3.org/1999/xlink";

    private static readonly XNamespace Iso4217 = "http://www.xbrl.org/2003/iso4217";
#pragma warning restore S5332

    /// <summary>Writes the instance.</summary>
    /// <param name="source">What to write.</param>
    /// <returns>The UTF-8 bytes of the document.</returns>
    public static byte[] Build(XbrlSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        XNamespace ns = source.Taxonomy.Namespace;
        var root = new XElement(
            Xbrli + "xbrl",
            new XAttribute(XNamespace.Xmlns + "xbrli", Xbrli.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "link", Link.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xlink", Xlink.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "iso4217", Iso4217.NamespaceName),
            new XAttribute(XNamespace.Xmlns + source.Taxonomy.Prefix, ns.NamespaceName),
            new XElement(Link + "schemaRef", new XAttribute(Xlink + "type", "simple"), new XAttribute(Xlink + "href", source.Taxonomy.EntryPoint)));
        root.Add(Contexts(source));
        root.Add(Unit("u_money", "iso4217:" + source.Taxonomy.Unit), Unit("u_pure", "xbrli:pure"));
        AddStatement(root, source, source.BalanceSheet, "i", string.Empty);
        AddStatement(root, source, source.IncomeStatement, "d", string.Empty);
        AddStatement(root, source, source.CashFlow, "d", "CF");
        AddNotes(root, source);
        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true };
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, settings))
        {
            new XDocument(root).Save(writer);
        }

        return stream.ToArray();
    }

    private static XElement Unit(string id, string measure) =>
        new(Xbrli + "unit", new XAttribute("id", id), new XElement(Xbrli + "measure", measure));

    private static IEnumerable<XElement> Contexts(XbrlSource source)
    {
        var identifier = new string([.. source.Identifier.Where(XmlConvert.IsXmlChar)]);
        var years = source.PriorYear is null ? new[] { ("current", source.Year) } : [("current", source.Year), ("prior", source.PriorYear)];
        foreach (var (name, year) in years)
        {
            yield return Context("i_" + name, identifier, source.Taxonomy.EntityScheme, new XElement(Xbrli + "instant", Date(year.EndDate)));
            yield return Context(
                "d_" + name,
                identifier,
                source.Taxonomy.EntityScheme,
                new XElement(Xbrli + "startDate", Date(year.StartDate)),
                new XElement(Xbrli + "endDate", Date(year.EndDate)));
        }
    }

    private static XElement Context(string id, string identifier, string scheme, params XElement[] period) =>
        new(
            Xbrli + "context",
            new XAttribute("id", id),
            new XElement(Xbrli + "entity", new XElement(Xbrli + "identifier", new XAttribute("scheme", scheme), identifier)),
            new XElement(Xbrli + "period", period));

    private static string Date(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static XElement Fact(XbrlSource source, string name, decimal value, string context, string unit, int decimals) =>
        new(
            XNamespace.Get(source.Taxonomy.Namespace) + XmlConvert.VerifyNCName(name),
            new XAttribute("contextRef", context),
            new XAttribute("unitRef", unit),
            new XAttribute("decimals", decimals.ToString(CultureInfo.InvariantCulture)),
            SfMoney.Round(value, decimals).ToString(decimals == 0 ? "0" : "0.00", CultureInfo.InvariantCulture));

    private static void AddStatement(XElement root, XbrlSource source, IReadOnlyList<StatutoryLineDto> lines, string period, string namePrefix)
    {
        foreach (var line in lines.Where(l => l.XbrlElement is not null))
        {
            var name = namePrefix + line.XbrlElement![(line.XbrlElement!.IndexOf(':', StringComparison.Ordinal) + 1)..];
            (string Suffix, string? Amount)[] values =
            [
                ("current", line.Amount),
                ("prior", source.PriorYear is null ? null : line.ComparativeAmount),
            ];
            foreach (var (suffix, text) in values.Where(v => v.Amount is not null))
            {
                var amount = SfMoney.Parse(text);
                if (line.IsTotal || line.IsRounding || amount != 0m)
                {
                    root.Add(Fact(source, name, amount, period + "_" + suffix, "u_money", source.Scale));
                }
            }
        }
    }

    private static void AddNotes(XElement root, XbrlSource source)
    {
        if (source.Notes is not { } notes)
        {
            return;
        }

        void Add(string name, JsonNode? value, string context, string unit, int decimals)
        {
            if (value is not null)
            {
                root.Add(Fact(source, name, SfMoney.Parse(value.ToString()), context, unit, decimals));
            }
        }

        Add("NumberOfEmployeesAverage", notes["workforce"]?["total_headcount"], "d_current", "u_pure", 2);
        Add("FixedAssetsNetBookValueNotes", notes["fixed_assets"]?["totals"]?["net_book_value"], "i_current", "u_money", source.Scale);
        Add("ReceivablesBeyondFiveYears", notes["maturity"]?["receivables"]?["beyond_5y"], "i_current", "u_money", source.Scale);
        Add("PayablesBeyondFiveYears", notes["maturity"]?["payables"]?["beyond_5y"], "i_current", "u_money", source.Scale);
        foreach (var row in (notes["compensation"]?["rows"] as JsonArray ?? []).OfType<JsonObject>())
        {
            var role = string.Equals(row["role"]?.ToString(), "directors", StringComparison.Ordinal) ? "DirectorsCompensation" : "StatutoryAuditorsCompensation";
            Add(role, row["fees"], "d_current", "u_money", source.Scale);
        }
    }
}
