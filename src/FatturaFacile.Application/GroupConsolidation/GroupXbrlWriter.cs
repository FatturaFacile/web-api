// <copyright file="GroupXbrlWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Xml;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>
/// Writes an XBRL instance in an extension namespace of the platform, one fact per group account. It references no filing taxonomy: the facts have to be
/// mapped to the one of the registry before they are submitted.
/// </summary>
public static class GroupXbrlWriter
{
    /// <summary>The namespace of the facts.</summary>
    public const string Namespace = "urn:fatturafacile:consolidation:1";

    [SuppressMessage("Security", "S5332:Using clear-text protocols is security-sensitive", Justification = "An XML namespace name fixed by XBRL; nothing is fetched.")]
    private const string Instance = "http://www.xbrl.org/2003/instance";

    [SuppressMessage("Security", "S5332:Using clear-text protocols is security-sensitive", Justification = "An XML namespace name fixed by XBRL; nothing is fetched.")]
    private const string Currencies = "http://www.xbrl.org/2003/iso4217";
    private const string Instant = "instant";
    private const string Duration = "duration";

    /// <summary>Writes the instance.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="balances">The final balances with their nature, zero ones left out by the writer.</param>
    /// <param name="statements">The statements.</param>
    /// <returns>The UTF-8 document.</returns>
    public static byte[] Write(GroupPerimeter perimeter, IReadOnlyList<(string Account, string Nature, decimal Balance)> balances, StatementsDto statements)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        ArgumentNullException.ThrowIfNull(balances);
        ArgumentNullException.ThrowIfNull(statements);
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true, CloseOutput = false }))
        {
            writer.WriteStartElement("xbrli", "xbrl", Instance);
            writer.WriteAttributeString("xmlns", "iso4217", ns: null, Currencies);
            writer.WriteAttributeString("xmlns", "cons", ns: null, Namespace);
            Context(writer, perimeter, Instant);
            Context(writer, perimeter, Duration);
            Unit(writer, perimeter.PresentationCurrency);
            writer.WriteElementString("cons", "AccountingStandard", Namespace, perimeter.AccountingStandard);
            writer.WriteElementString("cons", "PresentationCurrency", Namespace, perimeter.PresentationCurrency);

            var unit = "u" + perimeter.PresentationCurrency;
            foreach (var (account, nature, balance) in balances.Where(b => b.Balance != 0m))
            {
                Fact(writer, XmlConvert.EncodeLocalName("Account_" + account), balance, string.Equals(nature, "revenue", StringComparison.Ordinal) || string.Equals(nature, "expense", StringComparison.Ordinal) ? Duration : Instant, unit);
            }

            Fact(writer, "TotalAssets", statements.BalanceSheet.TotalAssets, Instant, unit);
            Fact(writer, "TotalLiabilitiesAndEquity", statements.BalanceSheet.TotalLiabilitiesEquity, Instant, unit);
            Fact(writer, "ConsolidatedNetIncome", statements.IncomeStatement.NetIncome, Duration, unit);
            Fact(writer, "NetIncomeAttributableToNonControllingInterests", statements.IncomeStatement.NetIncomeNci, Duration, unit);
            Fact(writer, "NetIncomeAttributableToOwnersOfTheParent", statements.IncomeStatement.NetIncomeGroup, Duration, unit);
            writer.WriteEndElement();
        }

        return stream.ToArray();
    }

    private static void Context(XmlWriter writer, GroupPerimeter perimeter, string id)
    {
        writer.WriteStartElement("xbrli", "context", Instance);
        writer.WriteAttributeString("id", id);
        writer.WriteStartElement("xbrli", "entity", Instance);
        writer.WriteStartElement("xbrli", "identifier", Instance);
        writer.WriteAttributeString("scheme", Namespace);
        writer.WriteString(perimeter.HoldingTenantId.ToString());
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteStartElement("xbrli", "period", Instance);
        if (string.Equals(id, Instant, StringComparison.Ordinal))
        {
            writer.WriteElementString("xbrli", Instant, Instance, Date(perimeter.PeriodEnd));
        }
        else
        {
            writer.WriteElementString("xbrli", "startDate", Instance, Date(perimeter.PeriodStart));
            writer.WriteElementString("xbrli", "endDate", Instance, Date(perimeter.PeriodEnd));
        }

        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void Unit(XmlWriter writer, string currency)
    {
        writer.WriteStartElement("xbrli", "unit", Instance);
        writer.WriteAttributeString("id", "u" + currency);
        writer.WriteElementString("xbrli", "measure", Instance, "iso4217:" + currency);
        writer.WriteEndElement();
    }

    private static void Fact(XmlWriter writer, string name, string value, string context, string unit) =>
        Fact(writer, name, GroupWorksheetBalances.Parse(value), context, unit);

    private static void Fact(XmlWriter writer, string name, decimal value, string context, string unit)
    {
        writer.WriteStartElement("cons", name, Namespace);
        writer.WriteAttributeString("contextRef", context);
        writer.WriteAttributeString("unitRef", unit);
        writer.WriteAttributeString("decimals", "2");
        writer.WriteString(decimal.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture));
        writer.WriteEndElement();
    }

    private static string Date(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
