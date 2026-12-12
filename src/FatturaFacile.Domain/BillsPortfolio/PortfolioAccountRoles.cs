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

    /// <summary>Endorsed effects still at risk (memo account).</summary>
    public const string RiskEndorsed = "risk_endorsed";

    /// <summary>Counter account of the endorsed effects at risk.</summary>
    public const string RiskEndorsedCounter = "risk_endorsed_counter";

    /// <summary>Discounted and SBF effects still at risk (memo account).</summary>
    public const string RiskDiscounted = "risk_discounted";

    /// <summary>Counter account of the discounted effects at risk.</summary>
    public const string RiskDiscountedCounter = "risk_discounted_counter";

    /// <summary>Effects presented subject to collection.</summary>
    public const string BillsSbf = "bills_sbf";

    /// <summary>Effects presented for credit after collection.</summary>
    public const string BillsAfterCollection = "bills_after_collection";

    /// <summary>Cheques deposited at the bank.</summary>
    public const string ChecksDeposited = "checks_deposited";

    /// <summary>Bank advances on effects.</summary>
    public const string SbfAdvances = "sbf_advances";

    /// <summary>Bank fees on effects.</summary>
    public const string BankFees = "bank_fees";

    /// <summary>Interest paid to the bank on discounted effects and advances.</summary>
    public const string DiscountInterest = "discount_interest";

    /// <summary>Deferral interest paid.</summary>
    public const string DeferralCost = "deferral_cost";

    /// <summary>Deferral interest earned.</summary>
    public const string DeferralIncome = "deferral_income";

    /// <summary>Default interest earned.</summary>
    public const string DefaultInterestIncome = "default_interest_income";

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
        new(BillsSbf, "1330", "Effetti presentati SBF", Asset, Debit),
        new(BillsAfterCollection, "1340", "Effetti presentati al dopo incasso", Asset, Debit),
        new(ChecksDeposited, "1350", "Assegni c/versamento SBF", Asset, Debit),
        new(PayableBills, "2300", "Cambiali passive", Liability, Credit),
        new(SbfAdvances, "2270", "Banca c/ anticipi effetti", Liability, Credit),
        new(DiscountInterest, "6560", "Interessi passivi bancari su sconto effetti", Expense, Debit),
        new(BankFees, "6565", "Commissioni bancarie su effetti", Expense, Debit),
        new(DeferralCost, "6580", "Interessi passivi di dilazione", Expense, Debit),
        new(DeferralIncome, "4430", "Interessi attivi di dilazione", Revenue, Credit),
        new(DefaultInterestIncome, "4440", "Interessi di mora attivi", Revenue, Credit),
        new(RiskDiscounted, "1910", "Rischi per effetti scontati e SBF", Asset, Debit),
        new(RiskDiscountedCounter, "2910", "Effetti scontati e SBF c/rischi", Liability, Credit),
        new(RiskEndorsed, "1920", "Rischi per effetti girati", Asset, Debit),
        new(RiskEndorsedCounter, "2920", "Effetti girati c/rischi", Liability, Credit),
    ];

    /// <summary>Finds a role.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The role, or <see langword="null"/>.</returns>
    public static PortfolioAccountRole? Find(string role) => All.FirstOrDefault(r => string.Equals(r.Role, role, StringComparison.Ordinal));
}
