// <copyright file="PostingAccountRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The roles of the default posting accounts of a tenant (Laravel "PostingAccountRole"): the account the automatic postings
/// use for a purpose, the account types each role accepts and the tenant preference that backs it up.
/// </summary>
public static class PostingAccountRoles
{
    /// <summary>
    /// The sales revenue role.
    /// </summary>
    public const string SalesRevenue = "sales_revenue";

    /// <summary>
    /// The purchase expense role.
    /// </summary>
    public const string PurchaseExpense = "purchase_expense";

    /// <summary>
    /// The output VAT role.
    /// </summary>
    public const string OutputVat = "output_vat";

    /// <summary>
    /// The input VAT role.
    /// </summary>
    public const string InputVat = "input_vat";

    /// <summary>
    /// The trade receivables role.
    /// </summary>
    public const string Receivables = "receivables";

    /// <summary>
    /// The trade payables role.
    /// </summary>
    public const string Payables = "payables";

    /// <summary>
    /// The retained earnings role.
    /// </summary>
    public const string RetainedEarnings = "retained_earnings";

    /// <summary>
    /// The unrealised exchange gain role.
    /// </summary>
    public const string FxUnrealisedGain = "fx_unrealised_gain";

    /// <summary>
    /// The provision for unrealised exchange gains role.
    /// </summary>
    public const string FxUnrealisedGainProvision = "fx_unrealised_gain_provision";

    /// <summary>
    /// The unrealised exchange loss role.
    /// </summary>
    public const string FxUnrealisedLoss = "fx_unrealised_loss";

    /// <summary>
    /// The realised exchange gain role.
    /// </summary>
    public const string FxRealisedGain = "fx_realised_gain";

    /// <summary>
    /// The realised exchange loss role.
    /// </summary>
    public const string FxRealisedLoss = "fx_realised_loss";

    /// <summary>
    /// The rounding differences role.
    /// </summary>
    public const string Rounding = "rounding";

    /// <summary>
    /// The cash discount received role.
    /// </summary>
    public const string CashDiscountReceived = "cash_discount_received";

    /// <summary>
    /// The prepaid expenses role.
    /// </summary>
    public const string PrepaidExpense = "prepaid_expense";

    /// <summary>
    /// The deferred revenue role.
    /// </summary>
    public const string DeferredRevenue = "deferred_revenue";

    /// <summary>
    /// The accrued revenue role.
    /// </summary>
    public const string AccruedRevenue = "accrued_revenue";

    /// <summary>
    /// The accrued expenses role.
    /// </summary>
    public const string AccruedExpense = "accrued_expense";

    /// <summary>
    /// The bad debt expense role.
    /// </summary>
    public const string BadDebtExpense = "bad_debt_expense";

    /// <summary>
    /// The bad debt provision role.
    /// </summary>
    public const string BadDebtProvision = "bad_debt_provision";

    private static readonly string[] AssetOnly = [LedgerAccountTypes.Asset];
    private static readonly string[] LiabilityOnly = [LedgerAccountTypes.Liability];
    private static readonly string[] RevenueOnly = [LedgerAccountTypes.Revenue];
    private static readonly string[] ExpenseOnly = [LedgerAccountTypes.Expense];
    private static readonly string[] EquityOnly = [LedgerAccountTypes.Equity];
    private static readonly string[] CostTypes = [LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs];
    private static readonly string[] ProvisionTypes = [LedgerAccountTypes.Liability, LedgerAccountTypes.Equity];
    private static readonly string[] ResultTypes = [LedgerAccountTypes.Revenue, LedgerAccountTypes.Expense];

    private static readonly Dictionary<string, string[]> AccountTypesByRole = new(StringComparer.Ordinal)
    {
        [SalesRevenue] = RevenueOnly,
        [FxUnrealisedGain] = RevenueOnly,
        [FxRealisedGain] = RevenueOnly,
        [PurchaseExpense] = CostTypes,
        [OutputVat] = LiabilityOnly,
        [Payables] = LiabilityOnly,
        [DeferredRevenue] = LiabilityOnly,
        [AccruedExpense] = LiabilityOnly,
        [InputVat] = AssetOnly,
        [Receivables] = AssetOnly,
        [PrepaidExpense] = AssetOnly,
        [AccruedRevenue] = AssetOnly,
        [BadDebtProvision] = AssetOnly,
        [RetainedEarnings] = EquityOnly,
        [FxUnrealisedGainProvision] = ProvisionTypes,
        [FxUnrealisedLoss] = ExpenseOnly,
        [FxRealisedLoss] = ExpenseOnly,
        [BadDebtExpense] = ExpenseOnly,
        [Rounding] = ResultTypes,
        [CashDiscountReceived] = ResultTypes,
    };

    /// <summary>
    /// Gets every role, in the order the settings list them.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        SalesRevenue, PurchaseExpense, OutputVat, InputVat, Receivables, Payables, RetainedEarnings, FxUnrealisedGain,
        FxUnrealisedGainProvision, FxUnrealisedLoss, FxRealisedGain, FxRealisedLoss, Rounding, CashDiscountReceived,
        PrepaidExpense, DeferredRevenue, AccruedRevenue, AccruedExpense, BadDebtExpense, BadDebtProvision,
    ];

    /// <summary>
    /// Determines whether a value is a role.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the role exists.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Gets the account types a role accepts.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <returns>The accepted account types.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The role does not exist.</exception>
    public static IReadOnlyList<string> AllowedAccountTypes(string role) =>
        role is not null && AccountTypesByRole.TryGetValue(role, out var types)
            ? types
            : throw new ArgumentOutOfRangeException(nameof(role), role, "The posting account role does not exist.");

    /// <summary>
    /// Gets where the tenant preferences keep the account code of a role, as the preference group, the nested option and the key.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <returns>The path, or <see langword="null"/> when the role has no preference.</returns>
    public static (string Group, string Nested, string Key)? PreferencePath(string role) => role switch
    {
        SalesRevenue => ("accounting", "accounts", "revenue_account_code"),
        PurchaseExpense => ("accounting", "accounts", "cost_account_code"),
        OutputVat => ("accounting", "accounts", "output_vat_account_code"),
        InputVat => ("accounting", "accounts", "input_vat_account_code"),
        Receivables => ("accounting", "accounts", "receivables_account_code"),
        Payables => ("accounting", "accounts", "payables_account_code"),
        Rounding => ("accounting", "accounts", "rounding_account_code"),
        CashDiscountReceived => ("accounting", "accounts", "cash_discount_account_code"),
        PrepaidExpense => ("accounting", "accounts", "prepaid_expense_account_code"),
        DeferredRevenue => ("accounting", "accounts", "deferred_revenue_account_code"),
        AccruedRevenue => ("accounting", "accounts", "accrued_revenue_account_code"),
        AccruedExpense => ("accounting", "accounts", "accrued_expense_account_code"),
        BadDebtExpense => ("accounting", "accounts", "bad_debt_expense_account_code"),
        BadDebtProvision => ("accounting", "accounts", "bad_debt_provision_account_code"),
        FxUnrealisedGain => ("banking", "ledger_defaults", "fx_unrealised_gain_account_code"),
        FxUnrealisedGainProvision => ("banking", "ledger_defaults", "fx_unrealised_gain_provision_account_code"),
        FxUnrealisedLoss => ("banking", "ledger_defaults", "fx_unrealised_loss_account_code"),
        _ => null,
    };
}
