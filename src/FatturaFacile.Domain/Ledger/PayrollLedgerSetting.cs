// <copyright file="PayrollLedgerSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The payroll accounts of a tenant (table "payroll_ledger_settings", Laravel "Modules\GeneralLedger\Models\PayrollLedgerSetting"):
/// where the payroll runs are posted. One row per tenant.
/// </summary>
public sealed class PayrollLedgerSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the salary expense account.
    /// </summary>
    public Guid? SalaryExpenseAccountId { get; private set; }

    /// <summary>
    /// Gets the employer cost account.
    /// </summary>
    public Guid? EmployerCostAccountId { get; private set; }

    /// <summary>
    /// Gets the expense allowance account.
    /// </summary>
    public Guid? ExpenseAllowanceAccountId { get; private set; }

    /// <summary>
    /// Gets the employee payable account.
    /// </summary>
    public Guid? EmployeePayableAccountId { get; private set; }

    /// <summary>
    /// Gets the social contributions payable account.
    /// </summary>
    public Guid? SocialPayableAccountId { get; private set; }

    /// <summary>
    /// Gets the tax payable account.
    /// </summary>
    public Guid? TaxPayableAccountId { get; private set; }

    /// <summary>
    /// Gets the non-cash benefit account.
    /// </summary>
    public Guid? NonCashBenefitAccountId { get; private set; }

    /// <summary>
    /// Gets the rounding account.
    /// </summary>
    public Guid? RoundingAccountId { get; private set; }

    /// <summary>
    /// Gets the stored map of wage type codes to accounts (column "wage_type_accounts"), or <see langword="null"/>.
    /// </summary>
    public string? WageTypeAccountsJson { get; private set; }

    /// <summary>
    /// Gets the account that replaces the account of its role for a wage type code.
    /// </summary>
    public IReadOnlyDictionary<string, Guid?>? WageTypeAccounts =>
        WageTypeAccountsJson is null
            ? null
            : JsonSerializer.Deserialize<Dictionary<string, Guid?>>(WageTypeAccountsJson, JsonSerializerOptions.Default);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Gets the account of a field.
    /// </summary>
    /// <param name="field">The field (see <see cref="PayrollAccountFields"/>).</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">The field does not exist.</exception>
    public Guid? GetAccount(string field) => field switch
    {
        PayrollAccountFields.SalaryExpense => SalaryExpenseAccountId,
        PayrollAccountFields.EmployerCost => EmployerCostAccountId,
        PayrollAccountFields.ExpenseAllowance => ExpenseAllowanceAccountId,
        PayrollAccountFields.EmployeePayable => EmployeePayableAccountId,
        PayrollAccountFields.SocialPayable => SocialPayableAccountId,
        PayrollAccountFields.TaxPayable => TaxPayableAccountId,
        PayrollAccountFields.NonCashBenefit => NonCashBenefitAccountId,
        PayrollAccountFields.Rounding => RoundingAccountId,
        _ => throw new ArgumentException("The payroll account field does not exist.", nameof(field)),
    };

    /// <summary>
    /// Sets the account of a field.
    /// </summary>
    /// <param name="field">The field (see <see cref="PayrollAccountFields"/>).</param>
    /// <param name="accountId">The account, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentException">The field does not exist.</exception>
    public void SetAccount(string field, Guid? accountId)
    {
        switch (field)
        {
            case PayrollAccountFields.SalaryExpense:
                SalaryExpenseAccountId = accountId;
                break;
            case PayrollAccountFields.EmployerCost:
                EmployerCostAccountId = accountId;
                break;
            case PayrollAccountFields.ExpenseAllowance:
                ExpenseAllowanceAccountId = accountId;
                break;
            case PayrollAccountFields.EmployeePayable:
                EmployeePayableAccountId = accountId;
                break;
            case PayrollAccountFields.SocialPayable:
                SocialPayableAccountId = accountId;
                break;
            case PayrollAccountFields.TaxPayable:
                TaxPayableAccountId = accountId;
                break;
            case PayrollAccountFields.NonCashBenefit:
                NonCashBenefitAccountId = accountId;
                break;
            case PayrollAccountFields.Rounding:
                RoundingAccountId = accountId;
                break;
            default:
                throw new ArgumentException("The payroll account field does not exist.", nameof(field));
        }
    }

    /// <summary>
    /// Sets the accounts of the wage types.
    /// </summary>
    /// <param name="accounts">The account of each wage type code, or <see langword="null"/> to clear the map.</param>
    public void SetWageTypeAccounts(IReadOnlyDictionary<string, Guid?>? accounts) =>
        WageTypeAccountsJson = accounts is null ? null : JsonSerializer.Serialize(accounts, JsonSerializerOptions.Default);
}
