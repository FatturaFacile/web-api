// <copyright file="SalaryDeclarationXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Writes a salary declaration as XML. The layout belongs to this application: it is not the certified Swissdec schema.</summary>
public static class SalaryDeclarationXml
{
    /// <summary>The name of the root element.</summary>
    public const string Root = "SalaryDeclaration";

    /// <summary>Writes the declaration as UTF-8 XML.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The bytes of the document.</returns>
    public static byte[] ToBytes(SalaryDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", standalone: null),
            new XElement(
                Root,
                new XAttribute("version", declaration.Version),
                new XAttribute("year", declaration.Year.ToString(CultureInfo.InvariantCulture)),
                new XElement("Employees", declaration.Employees.Select(EmployeeElement)),
                new XElement(
                    "Totals",
                    new XElement("GrossSalary", Money(declaration.TotalGrossSalary)),
                    new XElement("WithholdingTaxBasis", Money(declaration.TotalWithholdingTaxBasis)))));
        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true }))
        {
            document.Save(writer);
        }

        return stream.ToArray();
    }

    /// <summary>Formats an amount with two decimals and a point.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal value) => FrontierDecimals.Money(value);

    private static XElement EmployeeElement(SalaryDeclarationEmployee employee) =>
        new(
            "Employee",
            new XAttribute("id", employee.EmployeeId),
            new XElement("Name", employee.Name),
            new XElement("AhvNumber", employee.AhvNumber ?? string.Empty),
            new XElement("MonthsPaid", employee.MonthsPaid.ToString(CultureInfo.InvariantCulture)),
            new XElement("GrossSalary", Money(employee.GrossSalary)),
            new XElement("WithholdingTaxBasis", Money(employee.WithholdingTaxBasis)));
}
