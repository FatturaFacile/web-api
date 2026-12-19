// <copyright file="PayrollProfileValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators and the rules of the employee profiles, the family allowance rates, the construction parameters and the declarations of the payroll module.</summary>
public sealed class PayrollProfileValidatorTests
{
    /// <summary>A profile without fields is valid, and a field that breaks its rule is reported under its name.</summary>
    [Fact]
    public void Profile_IsValidated()
    {
        var validator = new SaveEmployeeProfileCommandValidator();
        var empty = new SaveEmployeeProfileCommand();

        Assert.True(validator.Validate(empty).IsValid);
        Assert.True(validator.Validate(empty with
        {
            SocialSecurityNumber = new Optional<string?>("756.1234.5678.97"),
            QrIban = new Optional<string?>("CH4431999123000889012"),
            Gender = new Optional<string?>("M"),
            ResidenceCountry = new Optional<string?>("CH"),
            WorkCanton = new Optional<string?>("TI"),
            PayType = new Optional<string?>("hourly"),
            SalaryInstallmentsPerYear = new Optional<int?>(14),
            HourlyWage = new Optional<decimal?>(0m),
            IsWithholdingTaxSubject = new Optional<bool?>(true),
            WithholdingTaxCode = new Optional<string?>("A0N"),
            ItalianTaxCode = new Optional<string?>("VRDNNA85A41F205Z"),
            FrontierRegime = new Optional<string?>("new"),
            WithholdingTaxRatePercent = new Optional<decimal?>(value: null),
            Street = new Optional<string?>(value: null),
        }).IsValid);

        AssertField(empty with { SocialSecurityNumber = new Optional<string?>("756") }, "social_security_number");
        AssertField(empty with { SocialSecurityNumber = new Optional<string?>(new string('1', 31)) }, "social_security_number");
        AssertField(empty with { QrIban = new Optional<string?>("CH9300762011623852957") }, "qr_iban");
        AssertField(empty with { Iban = new Optional<string?>(new string('1', 35)) }, "iban");
        AssertField(empty with { Gender = new Optional<string?>("X") }, "gender");
        AssertField(empty with { ResidenceCountry = new Optional<string?>("CHE") }, "residence_country");
        AssertField(empty with { ResidenceCountry = new Optional<string?>(value: null) }, "residence_country");
        AssertField(empty with { ResidenceCanton = new Optional<string?>("XX") }, "residence_canton");
        AssertField(empty with { PayType = new Optional<string?>("daily") }, "pay_type");
        AssertField(empty with { PayType = new Optional<string?>(value: null) }, "pay_type");
        AssertField(empty with { SalaryInstallmentsPerYear = new Optional<int?>(11) }, "salary_installments_per_year");
        AssertField(empty with { SalaryInstallmentsPerYear = new Optional<int?>(value: null) }, "salary_installments_per_year");
        AssertField(empty with { HourlyWage = new Optional<decimal?>(-0.01m) }, "hourly_wage");
        AssertField(empty with { HourlyWage = new Optional<decimal?>(value: null) }, "hourly_wage");
        AssertField(empty with { WeeklyHours = new Optional<decimal?>(80.5m) }, "weekly_hours");
        AssertField(empty with { OtherEmploymentFtePercent = new Optional<decimal?>(101m) }, "other_employment_fte_percent");
        AssertField(empty with { DailySicknessRatePercent = new Optional<decimal?>(-1m) }, "daily_sickness_rate_percent");
        AssertField(empty with { ChurchTax = new Optional<bool?>(value: null) }, "church_tax");
        AssertField(empty with { IsWithholdingTaxSubject = new Optional<bool?>(true) }, "withholding_tax_code");
        AssertField(empty with { WithholdingTaxCode = new Optional<string?>("a0n") }, "withholding_tax_code");
        AssertField(empty with { ItalianTaxCode = new Optional<string?>("abc") }, "italian_tax_code");
        AssertField(empty with { FrontierRegime = new Optional<string?>("both") }, "frontier_regime");
        AssertField(empty with { SwissPermitType = new Optional<string?>("Q") }, "swiss_permit_type");
        AssertField(empty with { CclZone = new Optional<string?>(new string('z', 31)) }, "ccl_zone");
        AssertField(empty with { Street = new Optional<string?>(new string('s', 256)) }, "street");
    }

    /// <summary>A family allowance rate needs a known canton, a date and amounts above the federal minimum.</summary>
    [Fact]
    public void FamilyAllowanceRate_IsValidated()
    {
        var validator = new SaveFamilyAllowanceRateCommandValidator();
        var valid = new SaveFamilyAllowanceRateCommand
        {
            Canton = new Optional<string?>("TI"),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ChildAllowance = new Optional<decimal?>(215m),
            EducationAllowance = new Optional<decimal?>(268m),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["canton", "valid_from", "child_allowance", "education_allowance"], validator.Validate(new SaveFamilyAllowanceRateCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("canton", Assert.Single(validator.Validate(valid with { Canton = new Optional<string?>("ti") }).Errors).PropertyName);
        Assert.Equal("child_allowance", Assert.Single(validator.Validate(valid with { ChildAllowance = new Optional<decimal?>(214.99m) }).Errors).PropertyName);
        Assert.Equal("education_allowance", Assert.Single(validator.Validate(valid with { EducationAllowance = new Optional<decimal?>(267m) }).Errors).PropertyName);
    }

    /// <summary>The construction parameters need the agreement, the date, the hours, the first month, the wages and the source.</summary>
    [Fact]
    public void ConstructionParameters_AreValidated()
    {
        var validator = new SaveConstructionParametersCommandValidator();
        var figure = new WageMinimumInput { Monthly = new Optional<decimal?>(1m), Hourly = new Optional<decimal?>(0m) };
        var wages = new Dictionary<string, IReadOnlyDictionary<string, WageMinimumInput>> { ["A"] = new Dictionary<string, WageMinimumInput> { ["B"] = figure } };
        var valid = new SaveConstructionParametersCommand
        {
            AgreementCode = new Optional<string?>("LMV"),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            AnnualHours = new Optional<decimal?>(1m),
            AccountingYearStartMonth = new Optional<int?>(12),
            MinimumWages = new Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?>(wages),
            Source = new Optional<string?>("12345"),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["agreement_code", "valid_from", "annual_hours", "accounting_year_start_month", "minimum_wages", "source"], validator.Validate(new SaveConstructionParametersCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("agreement_code", Assert.Single(validator.Validate(valid with { AgreementCode = new Optional<string?>(new string('c', 31)) }).Errors).PropertyName);
        Assert.Equal("annual_hours", Assert.Single(validator.Validate(valid with { AnnualHours = new Optional<decimal?>(0.5m) }).Errors).PropertyName);
        Assert.Equal("annual_hours", Assert.Single(validator.Validate(valid with { AnnualHours = new Optional<decimal?>(3000.01m) }).Errors).PropertyName);
        Assert.Equal("accounting_year_start_month", Assert.Single(validator.Validate(valid with { AccountingYearStartMonth = new Optional<int?>(0) }).Errors).PropertyName);
        Assert.Equal("minimum_wages", Assert.Single(validator.Validate(valid with { MinimumWages = new Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?>(value: null) }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(valid with { Source = new Optional<string?>("1234") }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(valid with { Source = new Optional<string?>(new string('s', 2001)) }).Errors).PropertyName);

        var broken = new Dictionary<string, IReadOnlyDictionary<string, WageMinimumInput>> { ["A"] = new Dictionary<string, WageMinimumInput> { ["B"] = new WageMinimumInput { Monthly = new Optional<decimal?>(-1m) } } };
        Assert.Equal(
            ["minimum_wages.A.B.monthly", "minimum_wages.A.B.hourly"],
            validator.Validate(valid with { MinimumWages = new Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?>(broken) }).Errors.Select(e => e.PropertyName));
    }

    /// <summary>The year, month, version and period of the declarations are checked.</summary>
    [Fact]
    public void Declarations_AreValidated()
    {
        Assert.True(new GetTaxCertificateQueryValidator().Validate(new GetTaxCertificateQuery(2026, "5.0")).IsValid);
        Assert.False(new GetTaxCertificateQueryValidator().Validate(new GetTaxCertificateQuery(null, null)).IsValid);
        Assert.False(new ExportFrontierExchangeQueryValidator().Validate(new ExportFrontierExchangeQuery(2026, "7.0")).IsValid);
        Assert.True(new GetPayrollF24QueryValidator().Validate(new GetPayrollF24Query(2026, 12)).IsValid);
        Assert.False(new GetPayrollF24QueryValidator().Validate(new GetPayrollF24Query(2026, 0)).IsValid);
        Assert.False(new GetUniEmensQueryValidator().Validate(new GetUniEmensQuery(null, 1)).IsValid);

        var statement = new ExportWithholdingStatementQueryValidator();
        Assert.True(statement.Validate(new ExportWithholdingStatementQuery(2026, "quarterly", 4, "ZH")).IsValid);
        Assert.True(statement.Validate(new ExportWithholdingStatementQuery(2026, "annual", 1, "ZH")).IsValid);
        Assert.False(statement.Validate(new ExportWithholdingStatementQuery(2026, "quarterly", 5, "ZH")).IsValid);
        Assert.False(statement.Validate(new ExportWithholdingStatementQuery(2026, "annual", 2, "ZH")).IsValid);
        Assert.False(statement.Validate(new ExportWithholdingStatementQuery(2026, "monthly", 0, "ZH")).IsValid);
        Assert.Equal(["year", "period_type", "period", "canton"], statement.Validate(new ExportWithholdingStatementQuery(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["period_type", "canton"], statement.Validate(new ExportWithholdingStatementQuery(2026, "weekly", 1, "XX")).Errors.Select(e => e.PropertyName));

        var report = new ExportJointCommissionReportQueryValidator();
        Assert.True(report.Validate(new ExportJointCommissionReportQuery(new ConstructionReportFields("LMV", 2026, null))).IsValid);
        Assert.False(report.Validate(new ExportJointCommissionReportQuery(new ConstructionReportFields(null, null, null))).IsValid);
    }

    /// <summary>The periods of a statement give their months and highest number.</summary>
    [Fact]
    public void WithholdingPeriods_GiveTheirMonths()
    {
        Assert.Equal(12, PayrollWithholdingPeriodTypes.Maximum(PayrollWithholdingPeriodTypes.Monthly));
        Assert.Equal(4, PayrollWithholdingPeriodTypes.Maximum(PayrollWithholdingPeriodTypes.Quarterly));
        Assert.Equal(1, PayrollWithholdingPeriodTypes.Maximum(PayrollWithholdingPeriodTypes.Annual));
        Assert.Equal(1, PayrollWithholdingPeriodTypes.Maximum(null));
        Assert.Equal((5, 5), PayrollWithholdingPeriodTypes.Months(PayrollWithholdingPeriodTypes.Monthly, 5));
        Assert.Equal((4, 6), PayrollWithholdingPeriodTypes.Months(PayrollWithholdingPeriodTypes.Quarterly, 2));
        Assert.Equal((1, 12), PayrollWithholdingPeriodTypes.Months(PayrollWithholdingPeriodTypes.Annual, 1));
    }

    /// <summary>The figures of a profile are presented, and the stored wages are read back without failing on damaged text.</summary>
    [Fact]
    public void Figures_AreConverted()
    {
        Assert.Null(PayrollProfileFigures.Money(null));
        Assert.Equal("12.35", PayrollProfileFigures.Money(12.345m));
        Assert.Empty(PayrollProfileFigures.IbanWarnings(null));
        Assert.Empty(PayrollProfileFigures.IbanWarnings(string.Empty));
        Assert.Empty(PayrollProfileFigures.IbanWarnings("CH9300762011623852957"));
        Assert.Equal([PayrollProfileFigures.IbanChecksumInvalid], PayrollProfileFigures.IbanWarnings("CH0000000000000000000"));

        Assert.Empty(ConstructionMinimumWages.Read(null));
        Assert.Empty(ConstructionMinimumWages.Read("  "));
        Assert.Empty(ConstructionMinimumWages.Read("not json"));
        Assert.Empty(ConstructionMinimumWages.Read("null"));
        var wages = new Dictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>
        {
            ["B"] = new Dictionary<string, WageMinimumInput> { ["x"] = new WageMinimumInput { Monthly = new Optional<decimal?>(10m), Hourly = new Optional<decimal?>(2.5m) } },
            ["A"] = new Dictionary<string, WageMinimumInput> { ["y"] = new WageMinimumInput { Monthly = new Optional<decimal?>(20m), Hourly = new Optional<decimal?>(3m) } },
        };
        var read = ConstructionMinimumWages.Read(ConstructionMinimumWages.Write(wages));
        Assert.Equal(["A", "B"], read.Keys);
        Assert.Equal(2.5m, read["B"]["x"][ConstructionMinimumWages.Hourly]);
        Assert.Equal(20m, read["A"]["y"][ConstructionMinimumWages.Monthly]);
    }

    /// <summary>The declaration totals the amounts of its employees and adds the F24 line only when tax is due.</summary>
    [Fact]
    public void Filing_TotalsTheEmployees()
    {
        var rows = new[]
        {
            new PayrollFilingEmployeeDto { GrossSalary = "100.50", WithholdingTax = "10.00", SocialContributions = "1.25" },
            new PayrollFilingEmployeeDto { GrossSalary = "200.00", WithholdingTax = "5.50", SocialContributions = "2.00" },
        };

        var filing = PayrollFilings.Build(PayrollFilingKinds.F24, 2026, 3, version: null, rows);
        Assert.Equal("300.50", filing.TotalGrossSalary);
        Assert.Equal("15.50", filing.TotalWithholdingTax);
        Assert.Equal("3.25", filing.TotalSocialContributions);
        Assert.Equal(PayrollFilingKinds.WithholdingTaxCode, Assert.Single(filing.Payments).TaxCode);
        Assert.Equal("15.50", filing.Payments[0].Amount);
        Assert.Empty(PayrollFilings.Build(PayrollFilingKinds.UniEmens, 2026, 3, version: null, []).Payments);
        Assert.Equal(1.5m, PayrollFilings.Number("1.50"));
    }

    private static void AssertField(SaveEmployeeProfileCommand command, string field)
    {
        var errors = new SaveEmployeeProfileCommandValidator().Validate(command).Errors;
        Assert.Contains(errors, e => string.Equals(e.PropertyName, field, StringComparison.Ordinal));
    }
}
