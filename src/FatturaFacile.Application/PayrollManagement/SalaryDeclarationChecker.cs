// <copyright file="SalaryDeclarationChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks the structure of a salary declaration document. It is no XSD validation: the layout belongs to this application.</summary>
public static class SalaryDeclarationChecker
{
    /// <summary>Checks a document.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The outcome.</returns>
    public static SalaryDeclarationValidationDto Check(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var issues = new List<SalaryDeclarationIssueDto>();
        XDocument document;
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException exception)
        {
            return new SalaryDeclarationValidationDto { Valid = false, Errors = [new SalaryDeclarationIssueDto("xml_malformed", exception.Message, Path: null)] };
        }

        var root = document.Root!;
        if (!string.Equals(root.Name.LocalName, SalaryDeclarationXml.Root, StringComparison.Ordinal))
        {
            return new SalaryDeclarationValidationDto
            {
                Valid = false,
                Errors = [new SalaryDeclarationIssueDto("root_invalid", $"The root element must be {SalaryDeclarationXml.Root}.", Pointer(root.Name.LocalName))],
            };
        }

        var version = (string?)root.Attribute("version");
        if (!SalaryDeclarationVersions.Supported.Contains(version ?? string.Empty, StringComparer.Ordinal))
        {
            issues.Add(new SalaryDeclarationIssueDto("version_invalid", "The version must be 5.0 or 6.0.", Pointer(SalaryDeclarationXml.Root, "@version")));
        }

        if (!int.TryParse((string?)root.Attribute("year"), NumberStyles.None, CultureInfo.InvariantCulture, out var year) || year is < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear)
        {
            issues.Add(new SalaryDeclarationIssueDto("year_invalid", "The year must be a year between 2000 and 2100.", Pointer(SalaryDeclarationXml.Root, "@year")));
        }

        var employees = root.Element("Employees")?.Elements("Employee").ToList();
        if (employees is null)
        {
            issues.Add(new SalaryDeclarationIssueDto("employees_missing", "The Employees element is required.", Pointer(SalaryDeclarationXml.Root, "Employees")));
            return Result(version, issues);
        }

        var gross = 0m;
        for (var index = 0; index < employees.Count; index++)
        {
            gross += CheckEmployee(employees[index], index, issues);
        }

        var total = Amount(root.Element("Totals")?.Element("GrossSalary")?.Value);
        if (total is null || total.Value != FrontierDecimals.Round(gross))
        {
            issues.Add(new SalaryDeclarationIssueDto("total_mismatch", "The total gross salary does not match the sum of the employees.", Pointer(SalaryDeclarationXml.Root, "Totals", "GrossSalary")));
        }

        return Result(version, issues);
    }

    private static string Pointer(params string[] steps) => string.Join('/', steps);

    private static SalaryDeclarationValidationDto Result(string? version, List<SalaryDeclarationIssueDto> issues) =>
        new() { Valid = issues.Count == 0, Version = version, Errors = issues };

    private static decimal CheckEmployee(XElement employee, int index, List<SalaryDeclarationIssueDto> issues)
    {
        var path = Pointer(SalaryDeclarationXml.Root, "Employees", string.Create(CultureInfo.InvariantCulture, $"Employee[{index + 1}]"));
        if (!Guid.TryParse((string?)employee.Attribute("id"), out _))
        {
            issues.Add(new SalaryDeclarationIssueDto("employee_id_invalid", "The employee id must be a UUID.", Pointer(path, "@id")));
        }

        if (string.IsNullOrWhiteSpace(employee.Element("Name")?.Value))
        {
            issues.Add(new SalaryDeclarationIssueDto("employee_name_missing", "The employee name is required.", Pointer(path, "Name")));
        }

        if (!int.TryParse(employee.Element("MonthsPaid")?.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var months) || months is < 1 or > 12)
        {
            issues.Add(new SalaryDeclarationIssueDto("months_invalid", "The months paid must be between 1 and 12.", Pointer(path, "MonthsPaid")));
        }

        var amount = Amount(employee.Element("GrossSalary")?.Value);
        if (amount is null or < 0m)
        {
            issues.Add(new SalaryDeclarationIssueDto("gross_invalid", "The gross salary must be an amount of at least 0.", Pointer(path, "GrossSalary")));
        }

        if (Amount(employee.Element("WithholdingTaxBasis")?.Value) is null or < 0m)
        {
            issues.Add(new SalaryDeclarationIssueDto("withholding_basis_invalid", "The withholding tax basis must be an amount of at least 0.", Pointer(path, "WithholdingTaxBasis")));
        }

        return amount is > 0m ? amount.Value : 0m;
    }

    private static decimal? Amount(string? text) =>
        decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) ? FrontierDecimals.Round(value) : null;
}
