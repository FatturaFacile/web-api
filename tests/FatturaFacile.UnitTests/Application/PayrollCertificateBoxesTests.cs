// <copyright file="PayrollCertificateBoxesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The boxes of the Swiss salary certificate.</summary>
public sealed class PayrollCertificateBoxesTests
{
    /// <summary>The lines are added up into the boxes by their wage type and their kind.</summary>
    [Fact]
    public void Lines_AreAddedUp_IntoTheBoxes()
    {
        var certificate = new PayrollSalaryCertificate();

        PayrollCertificateBoxes.Fill(
            certificate,
            [
                Line(SwissWageTypeCodes.MonthlySalary, 10_000m, PayrollPayslipLineKinds.Earning),
                Line("1100", 500m, PayrollPayslipLineKinds.Earning),
                Line("4000", 300m, PayrollPayslipLineKinds.Earning),
                Line("2000", 200m, PayrollPayslipLineKinds.Earning),
                Line("9999", 100m, PayrollPayslipLineKinds.Earning),
                Line("capital", 1_000m, PayrollPayslipLineKinds.Earning, box: "4"),
                Line("5000", 250m, PayrollPayslipLineKinds.Earning),
                Line("expense", 50m, PayrollPayslipLineKinds.Earning, box: "13.2.3"),
                Line(SwissWageTypeCodes.Ahv, -556.5m, PayrollPayslipLineKinds.Deduction),
                Line(SwissWageTypeCodes.Alv, -115.5m, PayrollPayslipLineKinds.Deduction),
                Line(SwissWageTypeCodes.Nbu, -20m, PayrollPayslipLineKinds.Deduction),
                Line(SwissWageTypeCodes.Bvg, -400m, PayrollPayslipLineKinds.Deduction),
                Line(SwissWageTypeCodes.WithholdingTax, -1_000m, PayrollPayslipLineKinds.Deduction),
                Line(SwissWageTypeCodes.AhvEmployer, 556.5m, PayrollPayslipLineKinds.Employer),
                Line("info", 99m, PayrollPayslipLineKinds.Info),
            ]);

        Assert.Equal(10_000m, certificate.Box1Salary);
        Assert.Equal(300m, certificate.Box2Benefits);
        Assert.Equal(500m, certificate.Box3Irregular);
        Assert.Equal(1_000m, certificate.Box4Capital);
        Assert.Equal(300m, certificate.Box7Other);
        Assert.Equal(12_100m, certificate.Box8Gross);
        Assert.Equal(692m, certificate.Box9SocialContributions);
        Assert.Equal(400m, certificate.Box10Pension);
        Assert.Equal(11_008m, certificate.Box11Net);
        Assert.Equal(1_000m, certificate.Box12WithholdingTax);
        Assert.Equal(300m, certificate.Box13Expenses);
    }

    /// <summary>No line gives empty boxes, and the arguments are checked.</summary>
    [Fact]
    public void NoLines_GiveEmptyBoxes()
    {
        var certificate = new PayrollSalaryCertificate();

        PayrollCertificateBoxes.Fill(certificate, []);

        Assert.Equal(0m, certificate.Box8Gross);
        Assert.Equal(0m, certificate.Box11Net);
        Assert.Throws<ArgumentNullException>(() => PayrollCertificateBoxes.Fill(null!, []));
        Assert.Throws<ArgumentNullException>(() => PayrollCertificateBoxes.Fill(certificate, null!));
    }

    private static PayrollPayslipLine Line(string code, decimal amount, string kind, string? box = null) =>
        new() { WageTypeCode = code, Amount = amount, Kind = kind, CertificateBox = box };
}
