// <copyright file="ReconciliationXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Builds the XML documents of the payroll reconciliation exports.</summary>
public static class ReconciliationXml
{
    private const string HoursFormat = "0.00";

    private static readonly (string Element, Func<PayableHoursDto, int> Minutes)[] Figures =
    [
        ("Worked", x => x.WorkedMinutes),
        ("Ordinary", x => x.OrdinaryMinutes),
        ("Overtime", x => x.OvertimeMinutes),
        ("Night", x => x.NightMinutes),
        ("SundayHoliday", x => x.SundayHolidayMinutes),
        ("PaidLeave", x => x.PaidLeaveMinutes),
        ("UnpaidLeave", x => x.UnpaidLeaveMinutes),
        ("Sick", x => x.SickMinutes),
        ("Accident", x => x.AccidentMinutes),
        ("Credited", x => x.CreditedMinutes),
        ("Payable", x => x.PayableMinutes),
        ("Target", x => x.TargetMinutes),
        ("FteTarget", x => x.FteTargetMinutes),
        ("Balance", x => x.BalanceMinutes),
    ];

    /// <summary>Builds the attendance document of the Libro Unico del Lavoro.</summary>
    /// <param name="snapshot">The facts of the locked month.</param>
    /// <returns>The XML text.</returns>
    public static string LulAttendance(ReconciliationExportFacts snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        XNamespace ns = ReconciliationFormats.XmlNamespace;
        var employees = new XElement(ns + "Employees");
        foreach (var row in snapshot.Employees)
        {
            employees.Add(new XElement(
                ns + "Employee",
                new XAttribute("id", row.EmployeeId.ToString("D")),
                new XAttribute("number", row.EmployeeNumber),
                new XAttribute("jurisdiction", row.Jurisdiction),
                new XElement(ns + "FullName", row.FullName),
                new XElement(ns + "FteRatio", row.FteRatio.ToString(CultureInfo.InvariantCulture)),
                Figure(ns, "PayableHours", row.Breakdown)));
        }

        var root = new XElement(
            ns + "LulAttendance",
            new XAttribute("version", "1.0"),
            new XElement(
                ns + "Period",
                new XAttribute("year", snapshot.Year),
                new XAttribute("month", snapshot.Month),
                new XAttribute("from", snapshot.From),
                new XAttribute("to", snapshot.To)),
            new XElement(ns + "Company", new XElement(ns + "Name", snapshot.CompanyName)),
            new XElement(
                ns + "Reconciliation",
                new XAttribute("lockedAt", snapshot.LockedAt),
                new XAttribute("blockingAnomalies", snapshot.BlockingCount),
                new XAttribute("warningAnomalies", snapshot.WarningCount),
                new XAttribute("overridden", snapshot.Overridden ? "true" : "false")),
            employees,
            Figure(ns, "Totals", snapshot.Totals));
        return Write(new XDocument(root));
    }

    /// <summary>Builds the salary declaration structure of the attendance period, ready for the ELM channel; not validated against the official schema.</summary>
    /// <param name="snapshot">The facts of the locked month.</param>
    /// <returns>The XML text.</returns>
    public static string SwissdecElm(ReconciliationExportFacts snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var persons = snapshot.Employees.Select(row => Person(snapshot, row)).ToList();
        var root = new XElement(
            "SalaryDeclaration",
            new XElement(
                "Company",
                new XElement(
                    "CompanyDescription",
                    new XElement("Name", new XElement("HR-RC-Name", snapshot.CompanyName)),
                    new XElement("UID-BFS", new XElement("UID", snapshot.CompanyUid))),
                persons,
                new XElement("SalaryCounters", new XElement("NumberOf-Statistic-Salary-Tags", persons.Count))),
            new XElement(
                "GeneralSalaryDeclarationDescription",
                new XElement("CreationDate", snapshot.LockedAt),
                new XElement("AccountingPeriod", snapshot.Year)));
        var document = new XDocument(root);
        root.AddFirst(new XComment(" Not validated against the official Swissdec schema and not Swissdec certified. "));
        return Write(document);
    }

    private static XElement Person(ReconciliationExportFacts snapshot, ReconciliationEmployeeDto row)
    {
        var detail = snapshot.Details.GetValueOrDefault(row.EmployeeId);
        var weeklyHours = detail?.WeeklyHours is > 0m
            ? detail.WeeklyHours.Value
            : ReconciliationLimits.SwissFullTimeWeeklyHours * row.FteRatio;
        var weekly = decimal.Round(weeklyHours, 2, MidpointRounding.AwayFromZero).ToString(HoursFormat, CultureInfo.InvariantCulture);
        var activity = decimal.Round(row.FteRatio * 100m, 2, MidpointRounding.AwayFromZero).ToString(HoursFormat, CultureInfo.InvariantCulture);
        var breakdown = row.Breakdown;
        return new XElement(
            "Person",
            new XElement(
                "Particulars",
                new XElement("EmployeeNumber", row.EmployeeNumber),
                new XElement("Lastname", detail?.LastName),
                new XElement("Firstname", detail?.FirstName)),
            new XElement(
                "Work",
                new XElement("EntryDate", detail?.HireDate),
                new XElement("WithdrawalDate", detail?.TerminationDate),
                new XElement("WorkingTime", new XElement("Steady", new XElement("WeeklyHours", weekly))),
                new XElement("ActivityRate", activity)),
            new XElement(
                "StatisticSalaries",
                new XElement(
                    "StatisticSalary",
                    new XElement("Month", snapshot.Month),
                    new XElement("WeeklyHours", weekly),
                    new XElement("ActivityRate", activity))),
            new XElement(
                "x-AttendanceSummary",
                new XElement("Period", string.Create(CultureInfo.InvariantCulture, $"{snapshot.Year:0000}-{snapshot.Month:00}")),
                new XElement("WorkedMinutes", breakdown.WorkedMinutes),
                new XElement("OrdinaryMinutes", breakdown.OrdinaryMinutes),
                new XElement("OvertimeMinutes", breakdown.OvertimeMinutes),
                new XElement("NightMinutes", breakdown.NightMinutes),
                new XElement("SundayHolidayMinutes", breakdown.SundayHolidayMinutes),
                new XElement("PaidLeaveMinutes", breakdown.PaidLeaveMinutes),
                new XElement("UnpaidLeaveMinutes", breakdown.UnpaidLeaveMinutes),
                new XElement("SickMinutes", breakdown.SickMinutes),
                new XElement("AccidentMinutes", breakdown.AccidentMinutes),
                new XElement("PayableMinutes", breakdown.PayableMinutes),
                new XElement("TargetMinutes", breakdown.TargetMinutes),
                new XElement("FteTargetMinutes", breakdown.FteTargetMinutes)));
    }

    private static XElement Figure(XNamespace ns, string name, PayableHoursDto figures)
    {
        var element = new XElement(ns + name);
        foreach (var (figure, minutes) in Figures)
        {
            var value = minutes(figures);
            element.Add(new XElement(ns + figure, new XAttribute("minutes", value), PayableHoursDto.HoursOf(value).ToString(HoursFormat, CultureInfo.InvariantCulture)));
        }

        if (figures.OvertimeTiers.Count > 0)
        {
            var tiers = new XElement(ns + "OvertimeTiers");
            foreach (var tier in figures.OvertimeTiers)
            {
                var node = new XElement(ns + "Tier", new XAttribute("minutes", tier.Minutes), tier.Hours.ToString(HoursFormat, CultureInfo.InvariantCulture));
                AddAttribute(node, "ruleCode", tier.RuleCode);
                AddAttribute(node, "wageTypeCode", tier.WageTypeCode);
                AddAttribute(node, "premiumPercent", tier.PremiumPercent?.ToString(CultureInfo.InvariantCulture));
                tiers.Add(node);
            }

            element.Add(tiers);
        }

        return element;
    }

    private static void AddAttribute(XElement node, string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            node.Add(new XAttribute(name, value));
        }
    }

    private static string Write(XDocument document)
    {
        var builder = new StringBuilder();
        var settings = new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), OmitXmlDeclaration = false };
        using (var writer = new Utf8StringWriter(builder))
        using (var xml = XmlWriter.Create(writer, settings))
        {
            document.Save(xml);
        }

        return builder.ToString();
    }

    private sealed class Utf8StringWriter(StringBuilder builder) : StringWriter(builder, CultureInfo.InvariantCulture)
    {
        public override Encoding Encoding => new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    }
}
