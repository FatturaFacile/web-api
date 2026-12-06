// <copyright file="PayrollLedgerSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// The payroll accounts of the tenant as the API shows them.
/// </summary>
/// <param name="Id">The identifier, or <see langword="null"/> while the tenant never saved the settings.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="SalaryExpenseAccountId">The salary expense account.</param>
/// <param name="EmployerCostAccountId">The employer cost account.</param>
/// <param name="ExpenseAllowanceAccountId">The expense allowance account.</param>
/// <param name="EmployeePayableAccountId">The employee payable account.</param>
/// <param name="SocialPayableAccountId">The social contributions payable account.</param>
/// <param name="TaxPayableAccountId">The tax payable account.</param>
/// <param name="NonCashBenefitAccountId">The non-cash benefit account.</param>
/// <param name="RoundingAccountId">The rounding account.</param>
/// <param name="WageTypeAccounts">The account that replaces the account of its role for a wage type code.</param>
/// <param name="CreatedAt">When the settings were first saved.</param>
/// <param name="UpdatedAt">When the settings were last saved.</param>
public sealed record PayrollLedgerSettingsDto(
    Guid? Id,
    Guid? TenantId,
    Guid? SalaryExpenseAccountId,
    Guid? EmployerCostAccountId,
    Guid? ExpenseAllowanceAccountId,
    Guid? EmployeePayableAccountId,
    Guid? SocialPayableAccountId,
    Guid? TaxPayableAccountId,
    Guid? NonCashBenefitAccountId,
    Guid? RoundingAccountId,
    IReadOnlyDictionary<string, Guid?>? WageTypeAccounts,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Builds the DTO of the settings of a tenant.
    /// </summary>
    /// <param name="setting">The saved settings, or <see langword="null"/> when the tenant never saved them.</param>
    /// <param name="tenantId">The active tenant.</param>
    /// <returns>The DTO.</returns>
    public static PayrollLedgerSettingsDto From(PayrollLedgerSetting? setting, Guid? tenantId) =>
        setting is null
            ? new PayrollLedgerSettingsDto(
                Id: null,
                TenantId: tenantId,
                SalaryExpenseAccountId: null,
                EmployerCostAccountId: null,
                ExpenseAllowanceAccountId: null,
                EmployeePayableAccountId: null,
                SocialPayableAccountId: null,
                TaxPayableAccountId: null,
                NonCashBenefitAccountId: null,
                RoundingAccountId: null,
                WageTypeAccounts: null,
                CreatedAt: null,
                UpdatedAt: null)
            : new PayrollLedgerSettingsDto(
                setting.Id,
                setting.TenantId,
                setting.SalaryExpenseAccountId,
                setting.EmployerCostAccountId,
                setting.ExpenseAllowanceAccountId,
                setting.EmployeePayableAccountId,
                setting.SocialPayableAccountId,
                setting.TaxPayableAccountId,
                setting.NonCashBenefitAccountId,
                setting.RoundingAccountId,
                setting.WageTypeAccounts,
                setting.CreatedAt,
                setting.UpdatedAt);
}
