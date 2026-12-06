// <copyright file="PayrollLedgerSettingsDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayrollLedgerSettingsDtoTests
{
    [Fact]
    public void From_NoSavedSettings_IsEmptyButKnowsTheTenant()
    {
        var tenant = Guid.NewGuid();

        var dto = PayrollLedgerSettingsDto.From(setting: null, tenant);

        Assert.Equal((null, tenant), (dto.Id, dto.TenantId));
        Assert.Null(dto.SalaryExpenseAccountId);
        Assert.Null(dto.WageTypeAccounts);
        Assert.Null(dto.CreatedAt);
        Assert.Null(dto.UpdatedAt);
    }

    [Fact]
    public void From_CopiesEveryAccountOfTheSavedSettings()
    {
        var setting = new PayrollLedgerSetting();
        setting.AssignTenant(Guid.NewGuid());
        var accounts = PayrollAccountFields.All.ToDictionary(field => field, _ => Guid.NewGuid(), StringComparer.Ordinal);
        foreach (var (field, id) in accounts)
        {
            setting.SetAccount(field, id);
        }

        setting.SetWageTypeAccounts(new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["TFR"] = accounts[PayrollAccountFields.Rounding] });

        var dto = PayrollLedgerSettingsDto.From(setting, tenantId: null);

        Assert.Equal((setting.Id, setting.TenantId), (dto.Id, dto.TenantId));
        Assert.Equal(
            PayrollAccountFields.All.Select(f => (Guid?)accounts[f]),
            [dto.SalaryExpenseAccountId, dto.EmployerCostAccountId, dto.ExpenseAllowanceAccountId, dto.EmployeePayableAccountId, dto.SocialPayableAccountId, dto.TaxPayableAccountId, dto.NonCashBenefitAccountId, dto.RoundingAccountId]);
        Assert.Equal(accounts[PayrollAccountFields.Rounding], dto.WageTypeAccounts!["TFR"]);
    }
}
