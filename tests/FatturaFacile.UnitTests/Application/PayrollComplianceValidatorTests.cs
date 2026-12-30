// <copyright file="PayrollComplianceValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the wage type, withholding statement, Swissdec, tariff, reimbursement and payslip link routes and the helpers they share.</summary>
public sealed class PayrollComplianceValidatorTests
{
    /// <summary>The reimbursement needs an amount that is not negative.</summary>
    [Fact]
    public void Reimbursement_IsValidated()
    {
        var validator = new RecordShortTimeReimbursementCommandValidator();

        Assert.True(validator.Validate(new RecordShortTimeReimbursementCommand { Amount = new Optional<decimal?>(0m) }).IsValid);
        Assert.Equal("amount", Assert.Single(validator.Validate(new RecordShortTimeReimbursementCommand()).Errors).PropertyName);
        Assert.Equal("amount", Assert.Single(validator.Validate(new RecordShortTimeReimbursementCommand { Amount = new Optional<decimal?>(-0.01m) }).Errors).PropertyName);
    }

    /// <summary>A wage type needs a code, a name and a kind of the catalog.</summary>
    [Fact]
    public void WageType_IsValidated()
    {
        var validator = new SaveWageTypeCommandValidator();
        var valid = new SaveWageTypeCommand
        {
            Code = new Optional<string?>("1A2B3C"),
            Name = new Optional<string?>("Bonus"),
            Kind = new Optional<string?>("Earning"),
            CertificateBox = new Optional<string?>("3"),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["code", "name", "kind"], [.. validator.Validate(new SaveWageTypeCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("code", Assert.Single(validator.Validate(valid with { Code = new Optional<string?>("abc") }).Errors).PropertyName);
        Assert.Equal("code", Assert.Single(validator.Validate(valid with { Code = new Optional<string?>("1234567") }).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(valid with { Name = new Optional<string?>(new string('n', 256)) }).Errors).PropertyName);
        Assert.Equal("kind", Assert.Single(validator.Validate(valid with { Kind = new Optional<string?>("Other") }).Errors).PropertyName);
        Assert.Equal("certificate_box", Assert.Single(validator.Validate(valid with { CertificateBox = new Optional<string?>(new string('b', 11)) }).Errors).PropertyName);
    }

    /// <summary>The statement of a period needs a year, a period type, a period inside the type and a known canton.</summary>
    [Fact]
    public void WithholdingStatements_AreValidated()
    {
        var show = new GetWithholdingStatementQueryValidator();
        var close = new CloseWithholdingStatementCommandValidator();

        Assert.True(show.Validate(new GetWithholdingStatementQuery(2026, "monthly", 12, null)).IsValid);
        Assert.True(show.Validate(new GetWithholdingStatementQuery(2026, "quarterly", 4, "TI")).IsValid);
        Assert.True(show.Validate(new GetWithholdingStatementQuery(2026, "annual", 1, "ZH")).IsValid);
        Assert.True(close.Validate(new CloseWithholdingStatementCommand(2026, "annual", 1, "ZH")).IsValid);
        Assert.Equal(["year", "period_type", "period"], [.. show.Validate(new GetWithholdingStatementQuery(null, null, null, null)).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("period", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "monthly", 13, null)).Errors).PropertyName);
        Assert.Equal("period", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "quarterly", 5, null)).Errors).PropertyName);
        Assert.Equal("period", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "annual", 2, null)).Errors).PropertyName);
        Assert.Equal("period", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "annual", 0, null)).Errors).PropertyName);
        Assert.Equal("period_type", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "weekly", 1, null)).Errors).PropertyName);
        Assert.Equal("canton", Assert.Single(show.Validate(new GetWithholdingStatementQuery(2026, "annual", 1, "XX")).Errors).PropertyName);
        Assert.Equal("canton", Assert.Single(close.Validate(new CloseWithholdingStatementCommand(2026, "annual", 1, null)).Errors).PropertyName);
        Assert.Equal("canton", Assert.Single(close.Validate(new CloseWithholdingStatementCommand(2026, "annual", 1, string.Empty)).Errors).PropertyName);
    }

    /// <summary>The Swissdec routes need a year and a known version.</summary>
    [Fact]
    public void Swissdec_IsValidated()
    {
        Assert.True(new GetSwissdecDeclarationQueryValidator().Validate(new GetSwissdecDeclarationQuery(2026, null)).IsValid);
        Assert.True(new GetSwissdecReadinessQueryValidator().Validate(new GetSwissdecReadinessQuery(2026, "5.0")).IsValid);
        Assert.True(new TransmitSwissdecDeclarationCommandValidator().Validate(new TransmitSwissdecDeclarationCommand(2026, "6.0")).IsValid);
        Assert.Equal("year", Assert.Single(new GetSwissdecDeclarationQueryValidator().Validate(new GetSwissdecDeclarationQuery(null, null)).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(new GetSwissdecReadinessQueryValidator().Validate(new GetSwissdecReadinessQuery(2026, "4.0")).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(new TransmitSwissdecDeclarationCommandValidator().Validate(new TransmitSwissdecDeclarationCommand(2026, "x")).Errors).PropertyName);
    }

    /// <summary>The tariff import needs a file that is not too large.</summary>
    [Fact]
    public void TariffImport_IsValidated()
    {
        var validator = new ImportWithholdingTaxTariffsCommandValidator();

        Assert.True(validator.Validate(new ImportWithholdingTaxTariffsCommand("06")).IsValid);
        Assert.Equal("content", Assert.Single(validator.Validate(new ImportWithholdingTaxTariffsCommand(null)).Errors).PropertyName);
        Assert.Equal("content", Assert.Single(validator.Validate(new ImportWithholdingTaxTariffsCommand("  ")).Errors).PropertyName);
        Assert.Equal("file", Assert.Single(validator.Validate(new ImportWithholdingTaxTariffsCommand(new string('x', ImportWithholdingTaxTariffsCommand.MaximumLength + 1))).Errors).PropertyName);
    }

    /// <summary>The payslip link needs a birth date.</summary>
    [Fact]
    public void PayslipLink_NeedsABirthDate()
    {
        var validator = new OpenPayslipLinkQueryValidator();

        Assert.True(validator.Validate(new OpenPayslipLinkQuery("token", new DateOnly(1990, 1, 2))).IsValid);
        // The pipeline turns the member name into birth_date
        Assert.Equal("BirthDate", Assert.Single(validator.Validate(new OpenPayslipLinkQuery("token", null)).Errors).PropertyName);
    }

    /// <summary>The hash of a token is the stable lower case SHA-256.</summary>
    [Fact]
    public void TokenHash_IsStable()
    {
        Assert.Equal("2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824", PayslipLinks.Hash("hello"));
        Assert.Throws<ArgumentNullException>(() => PayslipLinks.Hash(null!));
    }

    /// <summary>The declaration is presented with its totals and never as certified.</summary>
    [Fact]
    public void Declaration_IsPresented()
    {
        var anna = Guid.NewGuid();
        var declaration = new SalaryDeclaration("6.0", 2026, [new SalaryDeclarationEmployee(anna, "Anna Verdi", "756.1234.5678.97", 12, 60_000m, 55_000.5m)]);

        var presented = SwissdecDeclarations.Present(declaration);

        Assert.Equal(2026, presented.Year);
        Assert.Equal(1, presented.EmployeeCount);
        Assert.Equal("60000.00", presented.TotalGrossSalary);
        Assert.Equal("55000.50", presented.TotalWithholdingTaxBasis);
        Assert.False(presented.Certified);
        Assert.Equal(anna, presented.Employees[0].EmployeeId);
        Assert.Equal("55000.50", presented.Employees[0].WithholdingTaxBasis);
        Assert.Throws<ArgumentNullException>(() => SwissdecDeclarations.Present(null!));
    }

    /// <summary>The status says the payroll is not certified.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Status_SaysTheSoftwareIsNotCertified()
    {
        var status = await new GetSwissdecStatusQueryHandler().Handle(new GetSwissdecStatusQuery(), CancellationToken.None);

        Assert.False(status.Certified);
        Assert.Equal(GetSwissdecStatusQueryHandler.RecordOnly, status.Mode);
        Assert.Equal(["5.0", "6.0"], status.SupportedVersions);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetSwissdecStatusQueryHandler().Handle(null!, CancellationToken.None));
    }

    /// <summary>The saved Swiss settings replace the default rates of the calculation.</summary>
    [Fact]
    public void SavedSettings_ReplaceTheDefaultRates()
    {
        var person = new Employee
        {
            FullName = "Anna Verdi",
            BaseAnnualSalary = 120_000m,
            HireDate = new DateOnly(2018, 1, 1),
            FteRatio = 1m,
        };
        var saved = new PayrollSwissSettings { AhvEmployeeRatePercent = 6m, AlvEmployeeRatePercent = 2m, DefaultCanton = "ZH" };

        var defaults = PayrollMonthCalculator.Calculate(new PayrollMonthBasis(person, null, []), 2026, 3)!;
        var custom = PayrollMonthCalculator.Calculate(new PayrollMonthBasis(person, null, [], saved), 2026, 3)!;

        Assert.Equal(-530m, defaults.Lines.Single(l => string.Equals(l.WageTypeCode, "9000", StringComparison.Ordinal)).Amount);
        Assert.Equal(-600m, custom.Lines.Single(l => string.Equals(l.WageTypeCode, "9000", StringComparison.Ordinal)).Amount);
        Assert.Equal(-200m, custom.Lines.Single(l => string.Equals(l.WageTypeCode, "9010", StringComparison.Ordinal)).Amount);
    }
}
