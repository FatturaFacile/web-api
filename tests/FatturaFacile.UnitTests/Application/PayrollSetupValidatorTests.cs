// <copyright file="PayrollSetupValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the salary certificate, payroll settings and short-time work routes and the helpers they share.</summary>
public sealed class PayrollSetupValidatorTests
{
    /// <summary>The list of the certificates accepts the years and the months of the calendar.</summary>
    [Fact]
    public void CertificateList_IsValidated()
    {
        var validator = new ListPayrollCertificatesQueryValidator();

        Assert.True(validator.Validate(new ListPayrollCertificatesQuery(new GridRequest(), null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListPayrollCertificatesQuery(new GridRequest(), Guid.NewGuid(), 2026, 12)).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new ListPayrollCertificatesQuery(new GridRequest(), null, 1999, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new ListPayrollCertificatesQuery(new GridRequest(), null, null, 0)).Errors).PropertyName);
    }

    /// <summary>The generation needs a year of the calendar.</summary>
    [Fact]
    public void Generation_NeedsAYear()
    {
        var validator = new GeneratePayrollCertificatesCommandValidator();

        Assert.True(validator.Validate(new GeneratePayrollCertificatesCommand { Year = new Optional<int?>(2026) }).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GeneratePayrollCertificatesCommand()).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new GeneratePayrollCertificatesCommand { Year = new Optional<int?>(2101) }).Errors).PropertyName);
    }

    /// <summary>The Swiss settings accept no change and refuse every value out of its range.</summary>
    [Fact]
    public void SwissSettings_AreValidated()
    {
        var validator = new SavePayrollSwissSettingsCommandValidator();
        Assert.True(validator.Validate(new SavePayrollSwissSettingsCommand()).IsValid);
        Assert.True(validator.Validate(new SavePayrollSwissSettingsCommand
        {
            AhvEmployeeRatePercent = new Optional<decimal?>(20m),
            AlvAnnualCeiling = new Optional<decimal?>(0.01m),
            BvgEmployerSharePercent = new Optional<decimal?>(100m),
            PensionerAllowanceMonthly = new Optional<decimal?>(0m),
            DefaultWorkCanton = new Optional<string?>("TI"),
            UvgInsurer = new Optional<string?>(null),
            WithholdingDebtorNumbers = new Optional<IReadOnlyList<string>?>(["A1"]),
        }).IsValid);

        var result = validator.Validate(new SavePayrollSwissSettingsCommand
        {
            AhvEmployeeRatePercent = new Optional<decimal?>(20.01m),
            AhvEmployerRatePercent = new Optional<decimal?>(-1m),
            AhvAdministrationCostPercent = new Optional<decimal?>(21m),
            AlvEmployeeRatePercent = new Optional<decimal?>(21m),
            AlvEmployerRatePercent = new Optional<decimal?>(21m),
            AlvAnnualCeiling = new Optional<decimal?>(0m),
            UvgAnnualCeiling = new Optional<decimal?>(null),
            NbuEmployeeRatePercent = new Optional<decimal?>(21m),
            BuEmployerRatePercent = new Optional<decimal?>(21m),
            KtgEmployeeRatePercent = new Optional<decimal?>(21m),
            KtgEmployerRatePercent = new Optional<decimal?>(21m),
            FakEmployerRatePercent = new Optional<decimal?>(21m),
            BvgEmployerSharePercent = new Optional<decimal?>(49m),
            BvgRiskRatePercent = new Optional<decimal?>(21m),
            PensionerAllowanceMonthly = new Optional<decimal?>(-1m),
            DefaultWorkCanton = new Optional<string?>("XX"),
            AhvMemberNumber = new Optional<string?>(new string('1', 51)),
            UvgInsurer = new Optional<string?>(new string('1', 256)),
            BvgInsurer = new Optional<string?>(new string('1', 256)),
            WithholdingDebtorNumbers = new Optional<IReadOnlyList<string>?>(["ok", new string('1', 51)]),
        });
        var fields = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);

        Assert.Equal(20, fields.Count);
        Assert.Contains("withholding_debtor_numbers.1", fields);
        Assert.Contains("default_work_canton", fields);
        Assert.Contains("uvg_annual_ceiling", fields);
        Assert.False(validator.Validate(new SavePayrollSwissSettingsCommand { DefaultWorkCanton = new Optional<string?>(null) }).IsValid);
    }

    /// <summary>The Italian settings refuse long codes and rates out of the range of a percentage.</summary>
    [Fact]
    public void ItalianSettings_AreValidated()
    {
        var validator = new SavePayrollItalianSettingsCommandValidator();

        Assert.True(validator.Validate(new SavePayrollItalianSettingsCommand()).IsValid);
        Assert.True(validator.Validate(new SavePayrollItalianSettingsCommand { InpsCompanyNumber = new Optional<string?>(null), EmployeeInpsRatePercent = new Optional<decimal?>(100m) }).IsValid);
        var fields = validator.Validate(new SavePayrollItalianSettingsCommand
        {
            InpsCompanyNumber = new Optional<string?>(new string('1', 31)),
            InpsOfficeCode = new Optional<string?>(new string('1', 31)),
            InailCode = new Optional<string?>(new string('1', 31)),
            EmployeeInpsRatePercent = new Optional<decimal?>(100.5m),
            EmployerInpsRatePercent = new Optional<decimal?>(null),
        }).Errors.Select(e => e.PropertyName).ToArray();

        Assert.Equal(["inps_company_number", "inps_office_code", "inail_code", "employee_inps_rate_percent", "employer_inps_rate_percent"], fields);
    }

    /// <summary>A case needs a known kind, a cause and a start, and cannot end before it starts.</summary>
    [Fact]
    public void ShortTimeCase_IsValidated()
    {
        var validator = new SaveShortTimeCaseCommandValidator();
        var valid = new SaveShortTimeCaseCommand
        {
            Kind = new Optional<string?>("economic"),
            Cause = new Optional<string?>("Fewer orders"),
            StartsOn = new Optional<DateOnly?>(new DateOnly(2026, 3, 1)),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { EndsOn = new Optional<DateOnly?>(new DateOnly(2026, 3, 1)), IsUrgent = new Optional<bool?>(true) }).IsValid);
        Assert.Equal(["kind", "cause", "starts_on"], [.. validator.Validate(new SaveShortTimeCaseCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("kind", Assert.Single(validator.Validate(valid with { Kind = new Optional<string?>("holiday") }).Errors).PropertyName);
        Assert.Equal("cause", Assert.Single(validator.Validate(valid with { Cause = new Optional<string?>(new string('c', 2001)) }).Errors).PropertyName);
        Assert.Equal("is_urgent", Assert.Single(validator.Validate(valid with { IsUrgent = new Optional<bool?>(null) }).Errors).PropertyName);
        Assert.Equal("ends_on", Assert.Single(validator.Validate(valid with { EndsOn = new Optional<DateOnly?>(new DateOnly(2026, 2, 28)) }).Errors).PropertyName);
        Assert.Equal("authority_reference", Assert.Single(validator.Validate(valid with { AuthorityReference = new Optional<string?>(new string('r', 121)) }).Errors).PropertyName);
    }

    /// <summary>A claim needs employees whose hours are between 0 and 400 and that appear once.</summary>
    [Fact]
    public void ShortTimeClaim_IsValidated()
    {
        var validator = new CalculateShortTimeClaimCommandValidator();
        var anna = Guid.NewGuid();
        var valid = new CalculateShortTimeClaimCommand { Employees = [new ShortTimeEmployeeInput(anna, 160m, 100m, 0m, 0m, 0m, true)] };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Year = new Optional<int?>(2026), Month = new Optional<int?>(12) }).IsValid);
        Assert.True(validator.Validate(valid with { Employees = [new ShortTimeEmployeeInput(anna, null, null, null, null, null, null)] }).IsValid);
        Assert.Equal("employees", Assert.Single(validator.Validate(new CalculateShortTimeClaimCommand()).Errors).PropertyName);
        Assert.Equal("employees", Assert.Single(validator.Validate(new CalculateShortTimeClaimCommand { Employees = [] }).Errors).PropertyName);
        var many = Enumerable.Repeat(new ShortTimeEmployeeInput(anna, null, null, null, null, null, null), CalculateShortTimeClaimCommand.MaximumEmployees + 1).ToList();
        Assert.Equal("employees", Assert.Single(validator.Validate(new CalculateShortTimeClaimCommand { Employees = many }).Errors).PropertyName);
        Assert.Equal(["year", "month"], [.. validator.Validate(valid with { Year = new Optional<int?>(1999), Month = new Optional<int?>(13) }).Errors.Select(e => e.PropertyName)]);

        var fields = validator.Validate(new CalculateShortTimeClaimCommand
        {
            Employees =
            [
                new ShortTimeEmployeeInput(anna, 401m, -1m, 500m, 401m, -1m, true),
                new ShortTimeEmployeeInput(anna, 0m, 400m, null, null, 0m, false),
                new ShortTimeEmployeeInput(null, null, null, null, null, null, null),
            ],
        }).Errors.Select(e => e.PropertyName).ToArray();

        Assert.Equal(
            [
                "employees.0.target_hours",
                "employees.0.worked_hours",
                "employees.0.absence_hours",
                "employees.0.overtime_hours",
                "employees.0.regular_allowances",
                "employees.1.employee_id",
                "employees.2.employee_id",
            ],
            fields);
    }

    /// <summary>A list of strings is kept as JSON and read back; anything that is not a list is empty.</summary>
    [Fact]
    public void StringList_IsWrittenAndRead()
    {
        Assert.Equal("[\"A1\",\"B2\"]", PayrollStringList.Write(["A1", "B2"]));
        Assert.Equal(["A1", "B2"], PayrollStringList.Read("[\"A1\",\"B2\"]"));
        Assert.Empty(PayrollStringList.Read(null));
        Assert.Empty(PayrollStringList.Read(" "));
        Assert.Empty(PayrollStringList.Read("null"));
        Assert.Empty(PayrollStringList.Read("{not json"));
        Assert.Throws<ArgumentNullException>(() => PayrollStringList.Write(null!));
    }

    /// <summary>The partial updates set what the request has and leave the rest.</summary>
    [Fact]
    public void Settings_AreAppliedWhenPresent()
    {
        var number = 1m;
        var text = "old";

        PayrollSettingsRules.ApplyNumber(default, v => number = v);
        PayrollSettingsRules.ApplyNumber(new Optional<decimal?>(null), v => number = v);
        Assert.Equal(1m, number);
        PayrollSettingsRules.ApplyNumber(new Optional<decimal?>(2.5m), v => number = v);
        Assert.Equal(2.5m, number);

        PayrollSettingsRules.ApplyText(default, v => text = v!);
        Assert.Equal("old", text);
        PayrollSettingsRules.ApplyText(new Optional<string?>("new"), v => text = v!);
        Assert.Equal("new", text);
        var cleared = new List<string?> { "x" };
        PayrollSettingsRules.ApplyText(new Optional<string?>(null), v => cleared[0] = v);
        Assert.Null(cleared[0]);
        Assert.Throws<ArgumentNullException>(() => PayrollSettingsRules.ApplyNumber(default, null!));
        Assert.Throws<ArgumentNullException>(() => PayrollSettingsRules.ApplyText(default, null!));
    }
}
