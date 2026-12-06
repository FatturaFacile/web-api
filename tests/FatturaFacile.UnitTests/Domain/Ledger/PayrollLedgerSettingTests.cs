// <copyright file="PayrollLedgerSettingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class PayrollLedgerSettingTests
{
    [Fact]
    public void NewSetting_HasNoAccounts()
    {
        var setting = new PayrollLedgerSetting();

        Assert.All(PayrollAccountFields.All, field => Assert.Null(setting.GetAccount(field)));
        Assert.Null(setting.WageTypeAccounts);
        Assert.Null(setting.WageTypeAccountsJson);
        Assert.Null(setting.TenantId);
    }

    [Fact]
    public void SetAccount_StoresAndClearsEveryField()
    {
        var setting = new PayrollLedgerSetting();
        var accounts = PayrollAccountFields.All.ToDictionary(field => field, _ => Guid.NewGuid(), StringComparer.Ordinal);

        foreach (var (field, id) in accounts)
        {
            setting.SetAccount(field, id);
        }

        Assert.All(accounts, pair => Assert.Equal(pair.Value, setting.GetAccount(pair.Key)));
        Assert.Equal(accounts[PayrollAccountFields.SalaryExpense], setting.SalaryExpenseAccountId);
        Assert.Equal(accounts[PayrollAccountFields.EmployerCost], setting.EmployerCostAccountId);
        Assert.Equal(accounts[PayrollAccountFields.ExpenseAllowance], setting.ExpenseAllowanceAccountId);
        Assert.Equal(accounts[PayrollAccountFields.EmployeePayable], setting.EmployeePayableAccountId);
        Assert.Equal(accounts[PayrollAccountFields.SocialPayable], setting.SocialPayableAccountId);
        Assert.Equal(accounts[PayrollAccountFields.TaxPayable], setting.TaxPayableAccountId);
        Assert.Equal(accounts[PayrollAccountFields.NonCashBenefit], setting.NonCashBenefitAccountId);
        Assert.Equal(accounts[PayrollAccountFields.Rounding], setting.RoundingAccountId);

        foreach (var field in PayrollAccountFields.All)
        {
            setting.SetAccount(field, null);
        }

        Assert.All(PayrollAccountFields.All, field => Assert.Null(setting.GetAccount(field)));
    }

    [Fact]
    public void GetAndSetAccount_RejectAnUnknownField()
    {
        var setting = new PayrollLedgerSetting();

        Assert.Throws<ArgumentException>(() => setting.GetAccount("nonsense"));
        Assert.Throws<ArgumentException>(() => setting.SetAccount("nonsense", Guid.NewGuid()));
    }

    [Fact]
    public void SetWageTypeAccounts_StoresTheMapAndClearsIt()
    {
        var setting = new PayrollLedgerSetting();
        var advance = Guid.NewGuid();

        setting.SetWageTypeAccounts(new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["ADVANCE"] = advance, ["TFR"] = null });

        Assert.Equal(advance, setting.WageTypeAccounts!["ADVANCE"]);
        Assert.Null(setting.WageTypeAccounts["TFR"]);
        Assert.NotNull(setting.WageTypeAccountsJson);

        setting.SetWageTypeAccounts(null);

        Assert.Null(setting.WageTypeAccounts);
        Assert.Null(setting.WageTypeAccountsJson);
    }

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var setting = new PayrollLedgerSetting();
        var tenant = Guid.NewGuid();

        setting.AssignTenant(tenant);

        Assert.Equal(tenant, setting.TenantId);
    }

    [Fact]
    public void Fields_ListTheEightAccounts() =>
        Assert.Equal(8, PayrollAccountFields.All.Count);
}
