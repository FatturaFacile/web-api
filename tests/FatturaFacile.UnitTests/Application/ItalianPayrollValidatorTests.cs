// <copyright file="ItalianPayrollValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianPayroll;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the Italian payroll commands and the helpers they share.</summary>
public sealed class ItalianPayrollValidatorTests
{
    /// <summary>The causal mappings need a format, a list and distinct causal codes with a short external code.</summary>
    [Fact]
    public void CausalMappings_AreValidated()
    {
        var validator = new SaveCausalMappingsCommandValidator();
        var valid = new SaveCausalMappingsCommand
        {
            ConsultantFormat = "zucchetti",
            Mappings = [new CausalMappingInput("FER", "F01"), new CausalMappingInput("ROL", "R01")],
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["consultant_format", "mappings"], [.. validator.Validate(new SaveCausalMappingsCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("consultant_format", Assert.Single(validator.Validate(valid with { ConsultantFormat = "other" }).Errors).PropertyName);
        Assert.Equal("mappings", Assert.Single(validator.Validate(valid with { Mappings = [] }).Errors).PropertyName);

        var bad = validator.Validate(valid with
        {
            Mappings =
            [
                new CausalMappingInput("FER", "F01"),
                new CausalMappingInput("FER", new string('x', 25)),
                new CausalMappingInput(null, null),
                new CausalMappingInput("ZZZ", "Z"),
            ],
        }).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("mappings.1.causal_code", bad);
        Assert.Contains("mappings.1.external_code", bad);
        Assert.Contains("mappings.2.causal_code", bad);
        Assert.Contains("mappings.2.external_code", bad);
        Assert.Contains("mappings.3.causal_code", bad);
    }

    /// <summary>The ledger accounts need distinct roles of the catalog and an account.</summary>
    [Fact]
    public void GlAccounts_AreValidated()
    {
        var validator = new SaveGlAccountsCommandValidator();
        var valid = new SaveGlAccountsCommand { Accounts = [new GlAccountInput("gross_wages", Guid.NewGuid())] };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal("accounts", Assert.Single(validator.Validate(new SaveGlAccountsCommand()).Errors).PropertyName);
        Assert.Equal("accounts", Assert.Single(validator.Validate(new SaveGlAccountsCommand { Accounts = [] }).Errors).PropertyName);

        var bad = validator.Validate(new SaveGlAccountsCommand
        {
            Accounts = [new GlAccountInput("gross_wages", Guid.NewGuid()), new GlAccountInput("gross_wages", null), new GlAccountInput("bogus", Guid.NewGuid())],
        }).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("accounts.1.role", bad);
        Assert.Contains("accounts.1.account_id", bad);
        Assert.Contains("accounts.2.role", bad);
    }

    /// <summary>A period needs a year and a month in range.</summary>
    [Fact]
    public void Period_IsValidated()
    {
        var validator = new StoreItalianPayrollPeriodCommandValidator();
        var valid = new StoreItalianPayrollPeriodCommand { Year = 2026, Month = 3 };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["year", "month"], [.. validator.Validate(new StoreItalianPayrollPeriodCommand()).Errors.Select(e => e.PropertyName)]);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = 1999 }).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = 2101 }).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(valid with { Month = 0 }).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(valid with { Month = 13 }).Errors).PropertyName);
    }

    /// <summary>The accounting figures are amounts with at most two decimals, and the employee nets need an employee and an amount.</summary>
    [Fact]
    public void Accounting_IsValidated()
    {
        var validator = new ImportAccountingCommandValidator();
        var valid = new ImportAccountingCommand
        {
            TotalGrossWages = 3000m,
            InpsEmployeeWithholding = 300m,
            InpsEmployerContribution = 900m,
            IrpefWithholding = 400m,
            RegionalMunicipalAddizionali = 100m,
            TfrMonthlyAccrual = 200m,
            TfrFondoTesoreriaOrPrevidenza = 50m,
            NetPayable = 2200m,
            EmployeeNets = [new EmployeeNetInput(Guid.NewGuid(), 2200m)],
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { InailAccrual = 10.25m, EmployeeNets = null }).IsValid);
        Assert.Equal(8, validator.Validate(new ImportAccountingCommand()).Errors.Count);
        Assert.Equal("total_gross_wages", Assert.Single(validator.Validate(valid with { TotalGrossWages = -1m }).Errors).PropertyName);
        Assert.Equal("net_payable", Assert.Single(validator.Validate(valid with { NetPayable = 1.234m }).Errors).PropertyName);
        Assert.Equal("inail_accrual", Assert.Single(validator.Validate(valid with { InailAccrual = -5m }).Errors).PropertyName);

        var nets = validator.Validate(valid with { EmployeeNets = [new EmployeeNetInput(null, null)] }).Errors.ConvertAll(e => e.PropertyName);
        Assert.Equal(["employee_nets.0.employee_id", "employee_nets.0.net_amount"], nets);
    }

    /// <summary>A payslip is opened as a cedolino or a cu.</summary>
    [Fact]
    public void OpenPayslip_IsValidated()
    {
        var validator = new OpenMyPayslipCommandValidator();

        Assert.True(validator.Validate(new OpenMyPayslipCommand { DocumentKind = "cedolino" }).IsValid);
        Assert.True(validator.Validate(new OpenMyPayslipCommand { DocumentKind = "cu" }).IsValid);
        Assert.Equal("document_kind", Assert.Single(validator.Validate(new OpenMyPayslipCommand()).Errors).PropertyName);
        Assert.Equal("document_kind", Assert.Single(validator.Validate(new OpenMyPayslipCommand { DocumentKind = "other" }).Errors).PropertyName);
    }

    /// <summary>The helpers round, write and read the values of the module.</summary>
    [Fact]
    public void Helpers_RoundWriteAndRead()
    {
        Assert.Equal("2500.00", ItalianPayrollAmounts.Text(2500m));
        Assert.Equal("1.01", ItalianPayrollAmounts.Text(1.005m));
        Assert.True(ItalianPayrollAmounts.IsCents(1.25m));
        Assert.False(ItalianPayrollAmounts.IsCents(1.255m));
        Assert.Equal("mappings 0 causal code", ItalianPayrollRules.Label("mappings.0.causal_code".Replace('.', ' ')));
        Assert.Null(ItalianPayrollJson.Read(null));
        Assert.Null(ItalianPayrollJson.Read("  "));
        Assert.Null(ItalianPayrollJson.Read("{not json"));
        Assert.Equal(1, ItalianPayrollJson.Read(/*lang=json,strict*/ """{"a":1}""")!.Value.GetProperty("a").GetInt32());
    }

    /// <summary>The errors carry the codes the translations are keyed by.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("italian_payroll_period_not_found", ItalianPayrollErrors.PeriodNotFound().Code);
        Assert.Equal("italian_payroll_distribution_not_found", ItalianPayrollErrors.DistributionNotFound().Code);
        Assert.Equal("italian_payroll_document_not_found", ItalianPayrollErrors.DocumentNotFound().Code);
        Assert.Equal("italian_payroll_accounting_already_imported", ItalianPayrollErrors.AccountingAlreadyImported().Code);
        Assert.True(ItalianPayrollErrors.AccountNotConfigured("tfr_fund").Errors.ContainsKey("gl_accounts"));
        Assert.True(ItalianPayrollErrors.Unbalanced().Errors.ContainsKey("net_payable"));
    }
}
