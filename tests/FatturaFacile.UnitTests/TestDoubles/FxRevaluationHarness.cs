// <copyright file="FxRevaluationHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The real open item revaluation services on in-memory repositories, built on the <see cref="JournalHarness"/>: the accounting
/// currency is the euro, the open items are made by posting journals in dollars on a customer or supplier account.
/// </summary>
public sealed class FxRevaluationHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FxRevaluationHarness"/> class.
    /// </summary>
    public FxRevaluationHarness()
    {
        Receivable = Ledger.AddAccount("1200");
        Payable = Ledger.AddAccount("2000", type: LedgerAccountTypes.Liability);
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Gain = Ledger.AddAccount("7900", type: LedgerAccountTypes.Revenue);
        Loss = Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        Reader = new FxOpenItemReader(Ledger.CustomerItems, Ledger.SupplierItems, Journals.Lines);
        Policy = new UnrealisedGainPolicy(Ledger.LedgerSettings, Ledger.Tenants, Ledger.TenantProvider.Object);
        Control = new ControlAccountReader(Journals.Lines, Journals.Entries, Ledger.CustomerItems, Ledger.SupplierItems, Journals.Currency, Ledger.Executor);
        Reconciliation = new AccountingReconciliationService(Runs, RunItems, Ledger.FiscalPeriods, Ledger.Accounts, Control, Ledger.ActorService);
        Service = new OpenItemFxRevaluationService(Reader, Policy, Revaluations, Journals.ExchangeRates, Journals.Currency, Journals.PostingAccounts, Journals.Posting, Journals.Periods, Ledger.ActorService);
    }

    /// <summary>
    /// Gets the journal harness.
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the revaluations.
    /// </summary>
    public InMemoryRepository<FxRevaluation> Revaluations { get; } = new();

    /// <summary>
    /// Gets the reconciliation runs.
    /// </summary>
    public InMemoryRepository<ReconciliationRun> Runs { get; } = new();

    /// <summary>
    /// Gets the reconciliation items.
    /// </summary>
    public InMemoryRepository<ReconciliationItem> RunItems { get; } = new();

    /// <summary>
    /// Gets the receivables account 1200.
    /// </summary>
    public LedgerAccount Receivable { get; }

    /// <summary>
    /// Gets the payables account 2000.
    /// </summary>
    public LedgerAccount Payable { get; }

    /// <summary>
    /// Gets the expense account 6000.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the unrealised gain account 7900.
    /// </summary>
    public LedgerAccount Gain { get; }

    /// <summary>
    /// Gets the unrealised loss account 6900.
    /// </summary>
    public LedgerAccount Loss { get; }

    /// <summary>
    /// Gets the open item reader.
    /// </summary>
    public FxOpenItemReader Reader { get; }

    /// <summary>
    /// Gets the unrealised gain policy.
    /// </summary>
    public UnrealisedGainPolicy Policy { get; }

    /// <summary>
    /// Gets the control account reader.
    /// </summary>
    public ControlAccountReader Control { get; }

    /// <summary>
    /// Gets the accounting reconciliation service.
    /// </summary>
    public AccountingReconciliationService Reconciliation { get; }

    /// <summary>
    /// Gets the revaluation service.
    /// </summary>
    public OpenItemFxRevaluationService Service { get; }

    /// <summary>
    /// Registers the default accounts of the unrealised gain and the unrealised loss.
    /// </summary>
    public void AddDefaults()
    {
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.FxUnrealisedGain, Gain.Id));
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.FxUnrealisedLoss, Loss.Id));
    }

    /// <summary>
    /// Adds an exchange rate from the euro to a currency.
    /// </summary>
    /// <param name="currency">The target currency.</param>
    /// <param name="rate">The units of the currency per euro.</param>
    /// <param name="effective">The first day the rate is valid.</param>
    public void AddRate(string currency, decimal rate, DateOnly effective) =>
        Journals.ExchangeRates.Items.Add(new ExchangeRate("EUR", currency, effective, rate));

    /// <summary>
    /// Makes the tenant of the harness a tenant of a country.
    /// </summary>
    /// <param name="country">The country code.</param>
    /// <returns>The tenant.</returns>
    public Tenant UseCountry(string country)
    {
        var tenant = new Tenant("Acme", "Acme AG", country);
        Ledger.Tenants.Items.Add(tenant);
        Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns(tenant.Id);
        return tenant;
    }

    /// <summary>
    /// Posts an invoice in a foreign currency: a debit on the receivables account for the customer, in the currency, and the
    /// revenue credit in euro.
    /// </summary>
    /// <param name="amount">The amount in the foreign currency.</param>
    /// <param name="bookRate">The euro per unit of the foreign currency the invoice is booked at.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="date">The posting date.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostReceivableAsync(decimal amount, decimal bookRate, string currency = "USD", Guid? customer = null, DateOnly? date = null) =>
        Post(
            date,
            new JournalPostingLine { AccountId = Receivable.Id, DebitAmount = amount, Currency = currency, ExchangeRate = bookRate, PartnerType = "customer", PartnerId = customer ?? Guid.NewGuid() },
            new JournalPostingLine { AccountId = Journals.Credit.Id, CreditAmount = amount * bookRate });

    /// <summary>
    /// Posts a supplier invoice in a foreign currency: the expense debit in euro and a credit on the payables account for the
    /// supplier, in the currency.
    /// </summary>
    /// <param name="amount">The amount in the foreign currency.</param>
    /// <param name="bookRate">The euro per unit of the foreign currency the invoice is booked at.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="date">The posting date.</param>
    /// <returns>The journal.</returns>
    public Task<PostedJournal> PostPayableAsync(decimal amount, decimal bookRate, string currency = "USD", Guid? supplier = null, DateOnly? date = null) =>
        Post(
            date,
            new JournalPostingLine { AccountId = Expense.Id, DebitAmount = amount * bookRate },
            new JournalPostingLine { AccountId = Payable.Id, CreditAmount = amount, Currency = currency, ExchangeRate = bookRate, PartnerType = "supplier", PartnerId = supplier ?? Guid.NewGuid() });

    private Task<PostedJournal> Post(DateOnly? date, JournalPostingLine first, JournalPostingLine second)
    {
        var request = Journals.Request(date ?? new DateOnly(2026, 3, 15)) with { Lines = [first, second] };
        return Journals.Posting.CreateAndPostAsync(request, Ledger.UserId, CancellationToken.None);
    }
}
