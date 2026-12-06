// <copyright file="PayrollAccountFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The names of the accounts of the payroll ledger settings, as the API calls them.
/// </summary>
public static class PayrollAccountFields
{
    /// <summary>
    /// The salary expense account.
    /// </summary>
    public const string SalaryExpense = "salary_expense_account_id";

    /// <summary>
    /// The employer cost account.
    /// </summary>
    public const string EmployerCost = "employer_cost_account_id";

    /// <summary>
    /// The expense allowance account.
    /// </summary>
    public const string ExpenseAllowance = "expense_allowance_account_id";

    /// <summary>
    /// The employee payable account.
    /// </summary>
    public const string EmployeePayable = "employee_payable_account_id";

    /// <summary>
    /// The social contributions payable account.
    /// </summary>
    public const string SocialPayable = "social_payable_account_id";

    /// <summary>
    /// The tax payable account.
    /// </summary>
    public const string TaxPayable = "tax_payable_account_id";

    /// <summary>
    /// The non-cash benefit account.
    /// </summary>
    public const string NonCashBenefit = "non_cash_benefit_account_id";

    /// <summary>
    /// The rounding account.
    /// </summary>
    public const string Rounding = "rounding_account_id";

    /// <summary>
    /// The name of the field that maps a wage type code to its own account.
    /// </summary>
    public const string WageTypeAccounts = "wage_type_accounts";

    /// <summary>
    /// Gets every account field, in the order of the settings.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
        [SalaryExpense, EmployerCost, ExpenseAllowance, EmployeePayable, SocialPayable, TaxPayable, NonCashBenefit, Rounding];
}
