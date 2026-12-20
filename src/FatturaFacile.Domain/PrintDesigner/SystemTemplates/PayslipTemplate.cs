// <copyright file="PayslipTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The A4 payslip: the company, the employee and the period, the gross pay, the deductions and the net pay.</summary>
public static class PayslipTemplate
{
    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build() => new(
        PrintSystemTemplateCatalog.PayslipStandard,
        PrintDocumentTypes.Payslip,
        PrintPageSizes.A4,
        PrintOrientations.Portrait,
        CustomWidthMm: null,
        CustomHeightMm: null,
        Layout(
            PageNumber("page_number", 175d, 4d, 20d),
            Image("logo", new PrintArea(15d, 10d, 50d, 20d), "Brand.Logo"),
            Text("brand_name", new PrintArea(15d, 10d, 100d, 8d), "{{Brand.Name}}", 14d, bold: true).VisibleIf("not Brand.Logo"),
            Text("company", new PrintArea(120d, 10d, 75d, 24d), "{{Company.Name}}\n{{Company.Address}}\n{{Company.Zip}} {{Company.City}}\n{{Company.VatNumber}}", 9d, align: "right"),
            Text("title", new PrintArea(15d, 50d, 180d, 9d), "{{Caption.Payslip}}", 16d, bold: true),
            Text("employee", new PrintArea(15d, 66d, 180d, 16d), "{{Caption.Employee}}: {{Payslip.EmployeeName}} ({{Payslip.EmployeeCode}})\n{{Caption.Period}}: {{Payslip.Period}}", 11d),
            Divider("rule_top", 15d, 88d, 180d),
            Text("gross_label", new PrintArea(15d, 94d, 120d, 7d), "{{Caption.GrossPay}}", 11d),
            Text("gross_value", new PrintArea(135d, 94d, 60d, 7d), "{{Document.Currency}} {{Payslip.Gross}}", 11d, align: "right"),
            Text("deductions_label", new PrintArea(15d, 104d, 120d, 7d), "{{Caption.Deductions}}", 11d),
            Text("deductions_value", new PrintArea(135d, 104d, 60d, 7d), "{{Document.Currency}} {{Payslip.Deductions}}", 11d, align: "right"),
            Divider("rule_net", 15d, 114d, 180d),
            Text("net_label", new PrintArea(15d, 118d, 120d, 8d), "{{Caption.NetPay}}", 13d, bold: true),
            Text("net_value", new PrintArea(135d, 118d, 60d, 8d), "{{Document.Currency}} {{Payslip.Net}}", 13d, bold: true, align: "right"),
            Text("payment_date", new PrintArea(15d, 132d, 180d, 6d), "{{Caption.Date}}: {{Payslip.PaymentDate}}", 10d)),
        []);
}
