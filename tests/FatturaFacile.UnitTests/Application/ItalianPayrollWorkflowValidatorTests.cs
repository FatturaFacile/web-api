// <copyright file="ItalianPayrollWorkflowValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Domain.ItalianPayroll;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the workflow commands of the Italian payroll (validate, export, cedolini, SEPA, TFR ledger) and the helpers they share.</summary>
public sealed class ItalianPayrollWorkflowValidatorTests
{
    private const string ValidIban = "IT60X0542811101000000123456";

    /// <summary>The fringe benefits need an employee and an amount of at least zero, and are optional.</summary>
    [Fact]
    public void Validate_ChecksTheFringeBenefits()
    {
        var validator = new ValidateItalianPayrollAttendanceCommandValidator();
        var valid = new ValidateItalianPayrollAttendanceCommand { FringeBenefits = [new FringeBenefitInput(Guid.NewGuid(), 10m)] };

        Assert.True(validator.Validate(new ValidateItalianPayrollAttendanceCommand()).IsValid);
        Assert.True(validator.Validate(valid).IsValid);

        var bad = validator.Validate(valid with { FringeBenefits = [new FringeBenefitInput(null, null), new FringeBenefitInput(Guid.NewGuid(), -1m)] }).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("fringe_benefits.0.employee_id", bad);
        Assert.Contains("fringe_benefits.0.amount", bad);
        Assert.Contains("fringe_benefits.1.amount", bad);
        Assert.DoesNotContain("fringe_benefits.1.employee_id", bad);
    }

    /// <summary>The export needs a known format and an alphanumeric company code of at most six characters.</summary>
    [Fact]
    public void Export_ChecksTheFormatAndTheCompanyCode()
    {
        var validator = new ExportItalianPayrollAttendanceCommandValidator();
        var valid = new ExportItalianPayrollAttendanceCommand { ConsultantFormat = "zucchetti", CompanyCode = "AB12" };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["consultant_format", "company_code"], [.. validator.Validate(new ExportItalianPayrollAttendanceCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("consultant_format", Assert.Single(validator.Validate(valid with { ConsultantFormat = "other" }).Errors).PropertyName);
        Assert.Equal("company_code", Assert.Single(validator.Validate(valid with { CompanyCode = "ABCDEFG" }).Errors).PropertyName);
        Assert.Equal("company_code", Assert.Single(validator.Validate(valid with { CompanyCode = "A-1" }).Errors).PropertyName);
        Assert.Equal(2, validator.Validate(valid with { CompanyCode = "ABCDEFG-" }).Errors.Count);
    }

    /// <summary>The bundle must be present, a real PDF and not larger than 50 MB.</summary>
    [Fact]
    public void Cedolini_ChecksTheBundle()
    {
        var validator = new ImportCedoliniCommandValidator();
        var pdf = new EmployeeDocumentUpload("bundle.pdf", "%PDF-1.7 content"u8.ToArray());

        Assert.True(validator.Validate(new ImportCedoliniCommand { BundlePdf = pdf }).IsValid);
        Assert.Equal("bundle_pdf", Assert.Single(validator.Validate(new ImportCedoliniCommand()).Errors).PropertyName);
        Assert.Equal("bundle_pdf", Assert.Single(validator.Validate(new ImportCedoliniCommand { BundlePdf = new EmployeeDocumentUpload("empty.pdf", ReadOnlyMemory<byte>.Empty) }).Errors).PropertyName);
        Assert.Equal("bundle_pdf", Assert.Single(validator.Validate(new ImportCedoliniCommand { BundlePdf = new EmployeeDocumentUpload("bundle.txt", "text"u8.ToArray()) }).Errors).PropertyName);
        Assert.Equal("bundle_pdf", Assert.Single(validator.Validate(new ImportCedoliniCommand { BundlePdf = new EmployeeDocumentUpload("fake.pdf", "not a pdf"u8.ToArray()) }).Errors).PropertyName);

        var large = new byte[(ImportCedoliniCommandValidator.MaxKilobytes * 1024) + 1];
        Assert.Equal("bundle_pdf", Assert.Single(validator.Validate(new ImportCedoliniCommand { BundlePdf = new EmployeeDocumentUpload("large.pdf", large) }).Errors).PropertyName);
    }

    /// <summary>The SEPA file needs the debtor, a valid IBAN, an optional well formed BIC and an execution date that is not past.</summary>
    [Fact]
    public void Sepa_ChecksTheDebtorAndTheDate()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 4, 10, 8, 0, 0, DateTimeKind.Utc));
        var validator = new GenerateItalianPayrollSepaCommandValidator(clock.Object);
        var valid = new GenerateItalianPayrollSepaCommand
        {
            DebtorName = "Fattura Facile Srl",
            DebtorIban = ValidIban,
            DebtorBic = "BCITITMM",
            ExecutionDate = new DateOnly(2026, 4, 10),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { DebtorBic = null }).IsValid);
        Assert.True(validator.Validate(valid with { DebtorBic = "BCITITMM123" }).IsValid);
        Assert.Equal(["debtor_name", "debtor_iban", "execution_date"], [.. validator.Validate(new GenerateItalianPayrollSepaCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("debtor_name", Assert.Single(validator.Validate(valid with { DebtorName = new string('x', 71) }).Errors).PropertyName);
        Assert.Equal("debtor_iban", Assert.Single(validator.Validate(valid with { DebtorIban = new string('1', 35) }).Errors).PropertyName);
        Assert.Equal("debtor_iban", Assert.Single(validator.Validate(valid with { DebtorIban = "IT00X0542811101000000123456" }).Errors).PropertyName);
        Assert.Equal("debtor_bic", Assert.Single(validator.Validate(valid with { DebtorBic = "BCIT" }).Errors).PropertyName);
        Assert.Equal("execution_date", Assert.Single(validator.Validate(valid with { ExecutionDate = new DateOnly(2026, 4, 9) }).Errors).PropertyName);
        Assert.Throws<ArgumentNullException>(() => new GenerateItalianPayrollSepaCommandValidator(null!));
    }

    /// <summary>The TFR ledger needs a year between 2000 and 2100 and an index between -5 and 30 percent.</summary>
    [Fact]
    public void TfrLedger_ChecksTheYearAndTheIndex()
    {
        var validator = new GetItalianTfrLedgerQueryValidator();

        Assert.True(validator.Validate(new GetItalianTfrLedgerQuery(2026, null, null)).IsValid);
        Assert.True(validator.Validate(new GetItalianTfrLedgerQuery(2026, Guid.NewGuid(), -5m)).IsValid);
        Assert.True(validator.Validate(new GetItalianTfrLedgerQuery(2026, null, 30m)).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetItalianTfrLedgerQuery(null, null, null)).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetItalianTfrLedgerQuery(1999, null, null)).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetItalianTfrLedgerQuery(2101, null, null)).Errors).PropertyName);
        Assert.Equal("foi_percent", Assert.Single(validator.Validate(new GetItalianTfrLedgerQuery(2026, null, -5.01m)).Errors).PropertyName);
        Assert.Equal("foi_percent", Assert.Single(validator.Validate(new GetItalianTfrLedgerQuery(2026, null, 30.01m)).Errors).PropertyName);
    }

    /// <summary>The month helpers give the first and last day and refuse a period in the wrong state.</summary>
    [Fact]
    public void Month_GivesTheDays_AndGuardsTheState()
    {
        var period = new ItalianPayrollPeriod { Year = 2028, Month = 2 };

        Assert.Equal(new DateOnly(2028, 2, 1), ItalianPayrollMonth.First(period));
        Assert.Equal(new DateOnly(2028, 2, 29), ItalianPayrollMonth.Last(period));
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.AttendanceOpen);

        var conflict = Assert.Throws<FatturaFacile.Domain.Exceptions.ConflictException>(() => ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.Paid));
        Assert.Equal("italian_payroll_period_status_invalid", conflict.Code);
        Assert.Throws<ArgumentNullException>(() => ItalianPayrollMonth.First(null!));
        Assert.Throws<ArgumentNullException>(() => ItalianPayrollMonth.Last(null!));
        Assert.Throws<ArgumentNullException>(() => ItalianPayrollMonth.Require(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => ItalianPayrollMonth.Require(period, null!));
    }

    /// <summary>The new business errors carry their codes.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("italian_payroll_accounting_not_found", ItalianPayrollErrors.AccountingNotImported().Code);
        Assert.True(ItalianPayrollErrors.AccountingRequired().Errors.ContainsKey("period"));
    }
}
