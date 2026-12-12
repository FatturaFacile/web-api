// <copyright file="PortfolioAccountRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The posting roles of the portfolio besides the receivables and payables control accounts (Laravel "PortfolioAccountRole").
/// </summary>
public static class PortfolioAccountRoles
{
    /// <summary>Receivable bills in the vault.</summary>
    public const string BillsInPortfolio = "bills_in_portfolio";

    /// <summary>Cheques on hand.</summary>
    public const string ChecksOnHand = "checks_on_hand";

    /// <summary>Payable bills issued.</summary>
    public const string PayableBills = "payable_bills";

    private const string Asset = "asset";
    private const string Liability = "liability";
    private const string Expense = "expense";
    private const string Revenue = "revenue";
    private const string Debit = "debit";
    private const string Credit = "credit";

    /// <summary>Gets every role with its built-in account.</summary>
    public static IReadOnlyList<PortfolioAccountRole> All { get; } =
    [
        new(BillsInPortfolio, "1300", "Cambiali attive in portafoglio", Asset, Debit),
        new(ChecksOnHand, "1310", "Assegni in cassa", Asset, Debit),
        new("bills_sbf", "1330", "Effetti presentati SBF", Asset, Debit),
        new("bills_after_collection", "1340", "Effetti presentati al dopo incasso", Asset, Debit),
        new("checks_deposited", "1350", "Assegni c/versamento SBF", Asset, Debit),
        new(PayableBills, "2300", "Cambiali passive", Liability, Credit),
        new("sbf_advances", "2270", "Banca c/ anticipi effetti", Liability, Credit),
        new("discount_interest", "6560", "Interessi passivi bancari su sconto effetti", Expense, Debit),
        new("bank_fees", "6565", "Commissioni bancarie su effetti", Expense, Debit),
        new("deferral_cost", "6580", "Interessi passivi di dilazione", Expense, Debit),
        new("deferral_income", "4430", "Interessi attivi di dilazione", Revenue, Credit),
        new("default_interest_income", "4440", "Interessi di mora attivi", Revenue, Credit),
        new("risk_discounted", "1910", "Rischi per effetti scontati e SBF", Asset, Debit),
        new("risk_discounted_counter", "2910", "Effetti scontati e SBF c/rischi", Liability, Credit),
        new("risk_endorsed", "1920", "Rischi per effetti girati", Asset, Debit),
        new("risk_endorsed_counter", "2920", "Effetti girati c/rischi", Liability, Credit),
    ];

    /// <summary>Finds a role.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The role, or <see langword="null"/>.</returns>
    public static PortfolioAccountRole? Find(string role) => All.FirstOrDefault(r => string.Equals(r.Role, role, StringComparison.Ordinal));
}
