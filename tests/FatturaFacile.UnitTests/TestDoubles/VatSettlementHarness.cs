// <copyright file="VatSettlementHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services of the VAT settlements: a journal harness for 2026 with the VAT, settlement, interest and bank
/// accounts, the VAT settings pointing at them, and helpers that post sales and purchases with their VAT data.
/// </summary>
public sealed class VatSettlementHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VatSettlementHarness"/> class.
    /// </summary>
    public VatSettlementHarness()
    {
        OutputVat = Ledger.AddAccount("2200", type: LedgerAccountTypes.Liability);
        InputVat = Ledger.AddAccount("1170");
        SettlementAccount = Ledger.AddAccount("2201", type: LedgerAccountTypes.Liability);
        InterestExpense = Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        Bank = Ledger.AddAccount("1010");
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Reader = new VatLedgerReader(Journals.Lines, Journals.Entries, Ledger.Accounts, Ledger.Executor);
        Calendar = new StatementCalendar(Ledger.FiscalPeriods, Ledger.FiscalYears);
        Accounts = new VatAccountResolver(Ledger.VatSettings, VatCodes, Ledger.Accounts, Ledger.Tenants, Ledger.TenantProvider.Object);
        Calculation = new VatSettlementCalculationService(Settlements, Ledger.VatSettings, Ledger.Tenants, Ledger.TenantProvider.Object, Calendar, Reader, Journals.Currency, Ledger.ActorService, Accounts);
        var defaults = new LedgerDefaultAccounts(Journals.PostingAccounts, Ledger.Accounts, new InMemoryRepository<BankAccount>(), Ledger.Tenants, Ledger.TenantProvider.Object, Journals.Currency, Ledger.UnitOfWork.Object);
        Posting = new VatSettlementPostingService(Ledger.Accounts, Reader, Journals.Posting, Journals.Periods, Ledger.ActorService, defaults, Accounts);
        Annual = new VatAnnualReconciliationService(Settlements, Ledger.VatSettings, Reader, Journals.Currency, Accounts);
        Book = new VatRegisterBook(Ledger.VatSettings, Reader, Accounts);
    }

    /// <summary>
    /// Gets the resolver of the VAT accounts.
    /// </summary>
    public VatAccountResolver Accounts { get; }

    /// <summary>
    /// Gets the journal harness (fiscal year 2026, the debit account "1100" and the revenue account "4000").
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the settlements.
    /// </summary>
    public InMemoryRepository<VatSettlement> Settlements { get; } = new();

    /// <summary>
    /// Gets the VAT codes.
    /// </summary>
    public InMemoryRepository<LedgerVatCode> VatCodes { get; } = new();

    /// <summary>
    /// Gets the output VAT account.
    /// </summary>
    public LedgerAccount OutputVat { get; }

    /// <summary>
    /// Gets the input VAT account.
    /// </summary>
    public LedgerAccount InputVat { get; }

    /// <summary>
    /// Gets the VAT settlement account.
    /// </summary>
    public LedgerAccount SettlementAccount { get; }

    /// <summary>
    /// Gets the interest expense account.
    /// </summary>
    public LedgerAccount InterestExpense { get; }

    /// <summary>
    /// Gets the bank account.
    /// </summary>
    public LedgerAccount Bank { get; }

    /// <summary>
    /// Gets the purchase expense account.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the VAT ledger reader.
    /// </summary>
    public VatLedgerReader Reader { get; }

    /// <summary>
    /// Gets the fiscal calendar lookups.
    /// </summary>
    public StatementCalendar Calendar { get; }

    /// <summary>
    /// Gets the calculation service.
    /// </summary>
    public VatSettlementCalculationService Calculation { get; }

    /// <summary>
    /// Gets the posting service.
    /// </summary>
    public VatSettlementPostingService Posting { get; }

    /// <summary>
    /// Gets the annual reconciliation service.
    /// </summary>
    public VatAnnualReconciliationService Annual { get; }

    /// <summary>
    /// Gets the register book.
    /// </summary>
    public VatRegisterBook Book { get; }

    /// <summary>
    /// Builds a calculation command for a calendar month of 2026.
    /// </summary>
    /// <param name="number">The month.</param>
    /// <returns>The command.</returns>
    public static CalculateTaxSettlementCommand Month(int number) => new() { Year = 2026, Period = number };

    /// <summary>
    /// Saves the VAT settings of the tenant: the VAT accounts, the settlement and interest accounts, and the changes of the callback.
    /// </summary>
    /// <param name="change">The changes to the default values, if any.</param>
    /// <returns>The settings.</returns>
    public VatTaxSetting Configure(Func<VatTaxSettingValues, VatTaxSettingValues>? change = null)
    {
        var setting = new VatTaxSetting();
        var values = setting.ToValues() with
        {
            OutputVatAccountIds = [OutputVat.Id.ToString()],
            InputVatAccountIds = [InputVat.Id.ToString()],
            SettlementAccountId = SettlementAccount.Id,
            InterestExpenseAccountId = InterestExpense.Id,
        };
        setting.Apply(change is null ? values : change(values));
        Ledger.VatSettings.Items.Add(setting);
        return setting;
    }

    /// <summary>
    /// Posts a sale: the customer debit, the revenue and the output VAT with its VAT data.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostSaleAsync(DateOnly date, decimal net, decimal rate = 22m)
    {
        var tax = Math.Round(net * rate / 100m, 4, MidpointRounding.AwayFromZero);
        return Post(
            date,
            "Sale",
            [
                new JournalPostingLine { AccountId = Journals.Debit.Id, DebitAmount = net + tax },
                new JournalPostingLine { AccountId = Journals.Credit.Id, CreditAmount = net },
                new JournalPostingLine { AccountId = OutputVat.Id, CreditAmount = tax, VatBaseAmount = net, VatTaxAmount = tax, VatRatePercent = rate, VatTreatment = "standard" },
            ]);
    }

    /// <summary>
    /// Posts a credit note on a sale: the sale with the sides swapped.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostSaleCreditNoteAsync(DateOnly date, decimal net, decimal rate = 22m)
    {
        var tax = Math.Round(net * rate / 100m, 4, MidpointRounding.AwayFromZero);
        return Post(
            date,
            "Credit note",
            [
                new JournalPostingLine { AccountId = Journals.Debit.Id, CreditAmount = net + tax },
                new JournalPostingLine { AccountId = Journals.Credit.Id, DebitAmount = net },
                new JournalPostingLine { AccountId = OutputVat.Id, DebitAmount = tax, VatBaseAmount = net, VatTaxAmount = tax, VatRatePercent = rate, VatTreatment = "standard" },
            ]);
    }

    /// <summary>
    /// Posts a purchase: the expense, the input VAT with its VAT data and the bank credit.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostPurchaseAsync(DateOnly date, decimal net, decimal rate = 22m)
    {
        var tax = Math.Round(net * rate / 100m, 4, MidpointRounding.AwayFromZero);
        return Post(
            date,
            "Purchase",
            [
                new JournalPostingLine { AccountId = Expense.Id, DebitAmount = net },
                new JournalPostingLine { AccountId = InputVat.Id, DebitAmount = tax, VatBaseAmount = net, VatTaxAmount = tax, VatRatePercent = rate, VatTreatment = "standard" },
                new JournalPostingLine { AccountId = Bank.Id, CreditAmount = net + tax },
            ]);
    }

    /// <summary>
    /// Posts a journal of the harness lines on a date.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="description">The description.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> Post(DateOnly date, string description, IReadOnlyList<JournalPostingLine> lines) =>
        Journals.Posting.CreateAndPostAsync(Journals.Request(date) with { Description = description, Lines = lines }, Ledger.UserId, CancellationToken.None);

    /// <summary>
    /// Adds a monthly settlement to the repository in the given status.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <param name="status">The status: calculated, posted or paid.</param>
    /// <param name="figures">The figures, or a settlement of 100 output VAT and 40 input VAT.</param>
    /// <param name="year">The year.</param>
    /// <returns>The settlement.</returns>
    public VatSettlement AddSettlement(int month = 3, string status = VatSettlementStatuses.Calculated, VatSettlementFigures? figures = null, int year = 2026)
    {
        var first = new DateOnly(year, month, 1);
        var settlement = new VatSettlement(VatPeriodicities.Monthly, year, month, first, first.AddMonths(1).AddDays(-1), "IT", "EUR", null);
        settlement.ApplyCalculation(figures ?? new VatSettlementFigures { OutputVat = 100m, InputVat = 40m, NetVatPayable = 60m, PayableAmount = 60m, TaxableTurnover = 450m }, Ledger.UserId);
        if (!string.Equals(status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            settlement.MarkPosted(Guid.NewGuid(), Ledger.Now, Ledger.UserId);
        }

        if (string.Equals(status, VatSettlementStatuses.Paid, StringComparison.Ordinal))
        {
            settlement.MarkPaid(first.AddMonths(1).AddDays(15), Ledger.Now, Ledger.UserId, null);
        }

        Settlements.Items.Add(settlement);
        return settlement;
    }
}
