// <copyright file="PayrollAgreementValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators and the rules of the collective agreements, the compliance checks and the construction reports of the payroll module.</summary>
public sealed class PayrollAgreementValidatorTests
{
    /// <summary>An agreement needs a code and a name; the optional figures stay inside their limits.</summary>
    [Fact]
    public void Agreement_IsValidated()
    {
        var validator = new SavePayrollAgreementCommandValidator();
        var valid = new SavePayrollAgreementCommand { Code = new Optional<string?>("CCNL"), Name = new Optional<string?>("Metalworkers") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with
        {
            WeeklyHours = new Optional<decimal?>(80m),
            Installments = new Optional<int?>(14),
            FourteenthMonth = new Optional<int?>(12),
            EmployerInpsRatePercent = new Optional<decimal?>(100m),
            Notes = new Optional<string?>("n"),
        }).IsValid);
        Assert.Equal(["code", "name"], validator.Validate(new SavePayrollAgreementCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("code", Assert.Single(validator.Validate(valid with { Code = new Optional<string?>(new string('c', 31)) }).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(valid with { Name = new Optional<string?>(new string('n', 256)) }).Errors).PropertyName);
        Assert.Equal("weekly_hours", Assert.Single(validator.Validate(valid with { WeeklyHours = new Optional<decimal?>(80.5m) }).Errors).PropertyName);
        Assert.Equal("weekly_hours", Assert.Single(validator.Validate(valid with { WeeklyHours = new Optional<decimal?>(value: null) }).Errors).PropertyName);
        Assert.Equal("installments", Assert.Single(validator.Validate(valid with { Installments = new Optional<int?>(11) }).Errors).PropertyName);
        Assert.Equal("installments", Assert.Single(validator.Validate(valid with { Installments = new Optional<int?>(value: null) }).Errors).PropertyName);
        Assert.Equal("fourteenth_month", Assert.Single(validator.Validate(valid with { FourteenthMonth = new Optional<int?>(13) }).Errors).PropertyName);
        Assert.Equal("employer_inps_rate_percent", Assert.Single(validator.Validate(valid with { EmployerInpsRatePercent = new Optional<decimal?>(-1m) }).Errors).PropertyName);
        Assert.True(validator.Validate(valid with { EmployerInpsRatePercent = new Optional<decimal?>(value: null) }).IsValid);
    }

    /// <summary>A level needs a code and a monthly minimum of at least zero.</summary>
    [Fact]
    public void Level_IsValidated()
    {
        var validator = new SavePayrollAgreementLevelCommandValidator();
        var valid = new SavePayrollAgreementLevelCommand { Level = new Optional<string?>("A1"), MonthlyMinimum = new Optional<decimal?>(0m) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["level", "monthly_minimum"], validator.Validate(new SavePayrollAgreementLevelCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("level", Assert.Single(validator.Validate(valid with { Level = new Optional<string?>(new string('l', 31)) }).Errors).PropertyName);
        Assert.Equal("description", Assert.Single(validator.Validate(valid with { Description = new Optional<string?>(new string('d', 256)) }).Errors).PropertyName);
        Assert.Equal("monthly_minimum", Assert.Single(validator.Validate(valid with { MonthlyMinimum = new Optional<decimal?>(-0.01m) }).Errors).PropertyName);
    }

    /// <summary>A work calendar needs the agreement and one to 24 distinct months with hours between 0 and 400.</summary>
    [Fact]
    public void WorkCalendar_IsValidated()
    {
        var validator = new SaveWorkCalendarCommandValidator();
        var month = Month(2026, 3, 168m);
        var valid = new SaveWorkCalendarCommand { AgreementCode = new Optional<string?>("LMV"), Months = Months(month) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["agreement_code", "months"], validator.Validate(new SaveWorkCalendarCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("agreement_code", Assert.Single(validator.Validate(valid with { AgreementCode = new Optional<string?>(new string('a', 31)) }).Errors).PropertyName);
        Assert.Equal("months", Assert.Single(validator.Validate(valid with { Months = Months() }).Errors).PropertyName);
        Assert.Equal("months", Assert.Single(validator.Validate(valid with { Months = Months([.. Enumerable.Range(0, 25).Select(i => Month(2020 + i, 1, 1m))]) }).Errors).PropertyName);
        Assert.Equal("months.1.month", Assert.Single(validator.Validate(valid with { Months = Months(month, month) }).Errors).PropertyName);

        var errors = validator.Validate(valid with { Months = Months(new WorkCalendarMonthInput()) }).Errors.Select(e => e.PropertyName);
        Assert.Equal(["months.0.year", "months.0.month", "months.0.planned_hours"], errors);
        var ranges = validator.Validate(valid with { Months = Months(Month(1999, 13, 401m)) }).Errors.Select(e => e.PropertyName);
        Assert.Equal(["months.0.year", "months.0.month", "months.0.planned_hours"], ranges);
        Assert.Equal("months.0.planned_hours", Assert.Single(validator.Validate(valid with { Months = Months(Month(2026, 3, -1m)) }).Errors).PropertyName);
    }

    /// <summary>The salary declaration needs a year or a document, and a supported version.</summary>
    [Fact]
    public void SalaryDeclaration_IsValidated()
    {
        var validator = new ValidateSalaryDeclarationQueryValidator();
        var year = new ValidateSalaryDeclarationQuery { Year = new Optional<int?>(2026) };

        Assert.True(validator.Validate(year).IsValid);
        Assert.True(validator.Validate(new ValidateSalaryDeclarationQuery { Xml = new Optional<string?>("<a/>"), Version = new Optional<string?>("5.0") }).IsValid);
        Assert.Equal(["year", "xml"], validator.Validate(new ValidateSalaryDeclarationQuery { Xml = new Optional<string?>("  ") }).Errors.Select(e => e.PropertyName));
        Assert.Equal("year", Assert.Single(validator.Validate(new ValidateSalaryDeclarationQuery { Year = new Optional<int?>(1999) }).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(validator.Validate(year with { Version = new Optional<string?>("7.0") }).Errors).PropertyName);

        var export = new GetSalaryDeclarationXmlQueryValidator();
        Assert.True(export.Validate(new GetSalaryDeclarationXmlQuery(2026, "6.0")).IsValid);
        Assert.True(export.Validate(new GetSalaryDeclarationXmlQuery(2026, null)).IsValid);
        Assert.Equal("year", Assert.Single(export.Validate(new GetSalaryDeclarationXmlQuery(null, null)).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(export.Validate(new GetSalaryDeclarationXmlQuery(2026, "x")).Errors).PropertyName);
    }

    /// <summary>The child allowance overview and the construction reports need their period fields.</summary>
    [Fact]
    public void PeriodFields_AreValidated()
    {
        var overview = new GetChildAllowanceOverviewQueryValidator();
        Assert.True(overview.Validate(new GetChildAllowanceOverviewQuery(2026, 12, null)).IsValid);
        Assert.Equal(["year", "month"], overview.Validate(new GetChildAllowanceOverviewQuery(null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["year", "month"], overview.Validate(new GetChildAllowanceOverviewQuery(2101, 13, null)).Errors.Select(e => e.PropertyName));

        var hours = new GetConstructionHoursQueryValidator();
        Assert.True(hours.Validate(new GetConstructionHoursQuery(new ConstructionReportFields("LMV", 2026, null))).IsValid);
        Assert.Equal(["agreement_code", "accounting_year"], hours.Validate(new GetConstructionHoursQuery(new ConstructionReportFields(null, null, null))).Errors.Select(e => e.PropertyName));
        Assert.Equal("agreement_code", Assert.Single(hours.Validate(new GetConstructionHoursQuery(new ConstructionReportFields(new string('a', 31), 2026, null))).Errors).PropertyName);
        Assert.True(new GetJointCommissionReportQueryValidator().Validate(new GetJointCommissionReportQuery(new ConstructionReportFields("LMV", 2026, null))).IsValid);
    }

    /// <summary>A child gives right to the child allowance up to 16 years and to the education allowance from 15 to 25 years in education.</summary>
    [Fact]
    public void ChildAllowances_Classify()
    {
        var start = new DateOnly(2026, 6, 1);

        Assert.Equal((10, ChildAllowanceCategories.Child), ChildAllowances.Classify(Child(new DateOnly(2016, 6, 1)), start));
        Assert.Equal((9, ChildAllowanceCategories.Child), ChildAllowances.Classify(Child(new DateOnly(2016, 6, 2)), start));
        Assert.Equal((16, ChildAllowanceCategories.None), ChildAllowances.Classify(Child(new DateOnly(2010, 1, 1)), start));
        Assert.Equal((16, ChildAllowanceCategories.Education), ChildAllowances.Classify(Child(new DateOnly(2010, 1, 1), inEducation: true), start));
        Assert.Equal((15, ChildAllowanceCategories.Education), ChildAllowances.Classify(Child(new DateOnly(2011, 1, 1), inEducation: true, educationEnd: new DateOnly(2026, 6, 1)), start));
        Assert.Equal((15, ChildAllowanceCategories.Child), ChildAllowances.Classify(Child(new DateOnly(2011, 1, 1), inEducation: true, educationEnd: new DateOnly(2026, 5, 31)), start));
        Assert.Equal((25, ChildAllowanceCategories.None), ChildAllowances.Classify(Child(new DateOnly(2001, 1, 1), inEducation: true), start));
        Assert.Equal((14, ChildAllowanceCategories.Child), ChildAllowances.Classify(Child(new DateOnly(2012, 1, 1), inEducation: true), start));
    }

    /// <summary>The salary declaration XML round-trips through the checker; broken documents are reported.</summary>
    [Fact]
    public void SalaryDeclaration_IsWrittenAndChecked()
    {
        var employee = new SalaryDeclarationEmployee(Guid.NewGuid(), "Anna Verdi", null, 12, 60000m, 58000m);
        var declaration = new SalaryDeclaration("6.0", 2026, [employee]);
        var xml = System.Text.Encoding.UTF8.GetString(SalaryDeclarationXml.ToBytes(declaration));

        var ok = SalaryDeclarationChecker.Check(xml);
        Assert.True(ok.Valid);
        Assert.Equal("6.0", ok.Version);
        Assert.True(SalaryDeclarationChecker.Check(System.Text.Encoding.UTF8.GetString(SalaryDeclarationXml.ToBytes(new SalaryDeclaration("5.0", 2026, [])))).Valid);
        Assert.Equal("xml_malformed", Assert.Single(SalaryDeclarationChecker.Check("<a>").Errors).Code);
        Assert.Equal("xml_malformed", Assert.Single(SalaryDeclarationChecker.Check("<!DOCTYPE a [<!ENTITY x \"y\">]><a/>").Errors).Code);
        Assert.Equal("root_invalid", Assert.Single(SalaryDeclarationChecker.Check("<Other/>").Errors).Code);
        Assert.Equal(["version_invalid", "year_invalid", "employees_missing"], SalaryDeclarationChecker.Check("<SalaryDeclaration version=\"1\" year=\"x\"/>").Errors.Select(e => e.Code));

        const string broken = "<SalaryDeclaration version=\"6.0\" year=\"2026\"><Employees><Employee id=\"x\"><Name/><MonthsPaid>13</MonthsPaid><GrossSalary>-1</GrossSalary><WithholdingTaxBasis>a</WithholdingTaxBasis></Employee></Employees><Totals><GrossSalary>5</GrossSalary></Totals></SalaryDeclaration>";
        Assert.Equal(
            ["employee_id_invalid", "employee_name_missing", "months_invalid", "gross_invalid", "withholding_basis_invalid", "total_mismatch"],
            SalaryDeclarationChecker.Check(broken).Errors.Select(e => e.Code));
        Assert.Equal(60000m, declaration.TotalGrossSalary);
        Assert.Equal(58000m, declaration.TotalWithholdingTaxBasis);
        Assert.Equal(176m, ConstructionHours.MonthlyWage(1m, 2112m));
        Assert.True(SalaryDeclarationVersions.IsValid(null));
    }

    private static PayrollEmployeeChild Child(DateOnly birth, bool inEducation = false, DateOnly? educationEnd = null) =>
        new() { DateOfBirth = birth, InEducation = inEducation, EducationEndDate = educationEnd };

    private static WorkCalendarMonthInput Month(int year, int number, decimal hours) =>
        new() { Year = new Optional<int?>(year), Month = new Optional<int?>(number), PlannedHours = new Optional<decimal?>(hours) };

    private static Optional<IReadOnlyList<WorkCalendarMonthInput>?> Months(params WorkCalendarMonthInput[] items) => new(items);
}
