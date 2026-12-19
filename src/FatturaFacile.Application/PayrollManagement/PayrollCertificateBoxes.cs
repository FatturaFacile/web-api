// <copyright file="PayrollCertificateBoxes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Adds up the lines of the final payslips of a year into the boxes of the Swiss salary certificate.</summary>
public static class PayrollCertificateBoxes
{
    private static readonly Dictionary<string, string?> CatalogBoxes = SwissWageTypeCatalog.Create()
        .ToDictionary(w => w.Code, w => w.CertificateBox, StringComparer.Ordinal);

    private static readonly string[] SocialCodes = [SwissWageTypeCodes.Ahv, SwissWageTypeCodes.Alv, SwissWageTypeCodes.Nbu];

    /// <summary>Fills the boxes of a certificate from the lines of the payslips of the year.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="lines">The lines of the payslips of the employee in the year.</param>
    public static void Fill(PayrollSalaryCertificate certificate, IReadOnlyCollection<PayrollPayslipLine> lines)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        ArgumentNullException.ThrowIfNull(lines);
        decimal Box(params string[] boxes) => lines
            .Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Earning, StringComparison.Ordinal) && boxes.Contains(MainBox(l), StringComparer.Ordinal))
            .Sum(l => l.Amount);
        decimal Deducted(params string[] codes) => Math.Abs(lines
            .Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Deduction, StringComparison.Ordinal) && codes.Contains(l.WageTypeCode, StringComparer.Ordinal))
            .Sum(l => l.Amount));

        var other = lines
            .Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Earning, StringComparison.Ordinal) && !new[] { "1", "2", "3", "4", "13" }.Contains(MainBox(l), StringComparer.Ordinal))
            .Sum(l => l.Amount);
        certificate.Box1Salary = FrontierDecimals.Round(Box("1"));
        certificate.Box2Benefits = FrontierDecimals.Round(Box("2"));
        certificate.Box3Irregular = FrontierDecimals.Round(Box("3"));
        certificate.Box4Capital = FrontierDecimals.Round(Box("4"));
        certificate.Box7Other = FrontierDecimals.Round(other);
        certificate.Box8Gross = certificate.Box1Salary + certificate.Box2Benefits + certificate.Box3Irregular + certificate.Box4Capital + certificate.Box7Other;
        certificate.Box9SocialContributions = FrontierDecimals.Round(Deducted(SocialCodes));
        certificate.Box10Pension = FrontierDecimals.Round(Deducted(SwissWageTypeCodes.Bvg));
        certificate.Box11Net = certificate.Box8Gross - certificate.Box9SocialContributions - certificate.Box10Pension;
        certificate.Box12WithholdingTax = FrontierDecimals.Round(Deducted(SwissWageTypeCodes.WithholdingTax));
        certificate.Box13Expenses = FrontierDecimals.Round(Box("13"));
    }

    private static string MainBox(PayrollPayslipLine line)
    {
        var box = line.CertificateBox ?? CatalogBoxes.GetValueOrDefault(line.WageTypeCode);
        if (string.IsNullOrEmpty(box))
        {
            return "7";
        }

        var dot = box.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? box : box[..dot];
    }
}
