// <copyright file="InvoicePaymentJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

/// <summary>
/// Tests the ledger entry of a customer receipt.
/// </summary>
public sealed class InvoicePaymentJournalPosterTests
{
    private static readonly DateOnly PaidAt = new(2026, 7, 5);

    private readonly PostingHarness _harness = new();

    /// <summary>
    /// The bank is debited and the receivables are credited for the customer.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_DebitsTheBankAndCreditsTheReceivablesOfTheCustomer()
    {
        var receivables = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var bank = _harness.Ledger.AddAccount("1010");
        var invoice = Invoice();
        var payment = Payment(invoice, 60m);

        var entryId = await Poster().PostAsync(invoice, payment, bank.Id, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.CustomerPaymentSource, payment.Id, PaidAt, "INV-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal("Collection: INV-1", entry.Description);
        Assert.StartsWith("PAY-", entry.EntryNumber, StringComparison.Ordinal);
        Assert.Equal((60m, -60m), (_harness.NetDebit(bank), _harness.NetDebit(receivables)));
        Assert.Equal(invoice.ContactId, _harness.Journals.Lines.Items.Single(l => l.AccountId == receivables.Id).PartnerId);
    }

    /// <summary>
    /// The open item of the invoice entry is settled.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_SettlesTheOpenItemThatTheIssueOfTheInvoiceOpened()
    {
        var receivables = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var bank = _harness.Ledger.AddAccount("1010");
        var invoice = Invoice();
        var issue = await _harness.Poster.PostAsync(
            new SourcePosting(
                JournalTypes.SalesInvoiceSource,
                invoice.Id,
                new DateOnly(2026, 6, 10),
                "Invoice",
                [
                    new JournalPostingLine { AccountId = receivables.Id, DebitAmount = 60m, PartnerType = "customer", PartnerId = invoice.ContactId },
                    new JournalPostingLine { AccountId = _harness.Journals.Credit.Id, CreditAmount = 60m },
                ]),
            CancellationToken.None);
        invoice.LinkJournalEntry(issue.Entry.Id);

        _ = await Poster().PostAsync(invoice, Payment(invoice, 60m), bank.Id, CancellationToken.None);

        var item = _harness.Ledger.CustomerItems.Items.Single(i => i.JournalEntryId == issue.Entry.Id);
        Assert.Equal((0m, SubledgerStatuses.Settled), (item.OpenAmount, item.Status));
    }

    /// <summary>
    /// A receipt is booked once.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_BooksAReceiptOnlyOnce()
    {
        var invoice = Invoice();
        var payment = Payment(invoice, 60m);

        var first = await Poster().PostAsync(invoice, payment, null, CancellationToken.None);
        var second = await Poster().PostAsync(invoice, payment, null, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// Without configured accounts the standard ones are created once.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_UsesTheStandardAccountsWithoutAConfiguration()
    {
        var invoice = Invoice();

        _ = await Poster().PostAsync(invoice, Payment(invoice, 20m), null, CancellationToken.None);
        _ = await Poster().PostAsync(invoice, Payment(invoice, 40m), null, CancellationToken.None);

        Assert.Equal((60m, -60m), (_harness.NetDebit(_harness.Account("1020")), _harness.NetDebit(_harness.Account("1100"))));
        Assert.Equal("customer", _harness.Account("1100").ReconciliationType);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    /// <summary>
    /// The bank account of the company gives the ledger account.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_DebitsTheLedgerAccountOfTheBankOfTheCurrency()
    {
        var gl = _harness.Ledger.AddAccount("1012");
        var bank = new BankAccount("Bank", "CH9300762011623852957");
        bank.Configure("EUR", gl.Id, isDefault: true, isActive: true);
        _harness.BankAccounts.Items.Add(bank);
        var invoice = Invoice();

        _ = await Poster().PostAsync(invoice, Payment(invoice, 60m), null, CancellationToken.None);

        Assert.Equal(60m, _harness.NetDebit(gl));
    }

    /// <summary>
    /// Cash goes to the cash account.
    /// </summary>
    /// <param name="method">The payment method.</param>
    /// <returns>The task of the test.</returns>
    [Theory]
    [InlineData("cash")]
    [InlineData("contanti")]
    [InlineData("MP01")]
    public async Task PostAsync_DebitsTheCashAccountForACashMethod(string method)
    {
        var invoice = Invoice();
        var payment = Payment(invoice, 60m, method);

        _ = await Poster().PostAsync(invoice, payment, null, CancellationToken.None);

        Assert.Equal(60m, _harness.NetDebit(_harness.Account("1000")));
    }

    /// <summary>
    /// The fee a bank kept is a cost that closes the receivable.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_DebitsTheBankChargesForTheFeeTheBankKept()
    {
        var invoice = Invoice();
        var fee = Payment(invoice, 2m);
        fee.MarkAsBankFee();

        _ = await Poster().PostAsync(invoice, fee, null, CancellationToken.None);

        Assert.Equal((2m, -2m), (_harness.NetDebit(_harness.Account("6800")), _harness.NetDebit(_harness.Account("1100"))));
    }

    /// <summary>
    /// A migrated adjustment goes to the rounding account.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_DebitsTheRoundingAccountForAnAdjustment()
    {
        var rounding = _harness.AddRole(PostingAccountRoles.Rounding, "7990", LedgerAccountTypes.Expense);
        var invoice = Invoice();
        var payment = Payment(invoice, 1m);
        typeof(InvoicePayment).GetProperty(nameof(InvoicePayment.Type))!.SetValue(payment, "adjustment");

        _ = await Poster().PostAsync(invoice, payment, null, CancellationToken.None);

        Assert.Equal(1m, _harness.NetDebit(rounding));
    }

    /// <summary>
    /// The receipt waits while the invoice is not in the ledger.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_BooksNothingWhileTheInvoiceIsNotInTheLedger()
    {
        var invoice = Invoice();
        invoice.LinkJournalEntry(null);

        Assert.Null(await Poster().PostAsync(invoice, Payment(invoice, 60m), null, CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// A foreign receipt books the realised exchange difference.
    /// </summary>
    /// <param name="paymentRate">The rate of the payment day.</param>
    /// <param name="role">The role of the difference account.</param>
    /// <param name="netDebit">The net debit of the difference account.</param>
    /// <returns>The task of the test.</returns>
    [Theory]
    [InlineData(1.05, PostingAccountRoles.FxRealisedGain, -5)]
    [InlineData(0.95, PostingAccountRoles.FxRealisedLoss, 5)]
    [InlineData(1.05, PostingAccountRoles.FxUnrealisedGain, -5)]
    [InlineData(0.95, PostingAccountRoles.FxUnrealisedLoss, 5)]
    public async Task PostAsync_BooksTheExchangeDifference(double paymentRate, string role, int netDebit)
    {
        var difference = _harness.AddRole(role, "7200", LedgerAccountTypes.Expense);
        var bank = _harness.Ledger.AddAccount("1010");
        _harness.Journals.ExchangeRates.Items.Add(new ExchangeRate("CHF", "EUR", PaidAt, (decimal)paymentRate));
        var invoice = Invoice("CHF");

        _ = await Poster().PostAsync(invoice, Payment(invoice, 100m), bank.Id, CancellationToken.None);

        Assert.Equal(netDebit, _harness.NetDebit(difference));
        var lines = _harness.Journals.Lines.Items;
        Assert.Equal(3, lines.Count);
        Assert.Equal(lines.Sum(l => l.FunctionalDebit), lines.Sum(l => l.FunctionalCredit));
    }

    /// <summary>
    /// Without a rate for the day no difference arises.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_UsesTheRateOfTheInvoiceWithoutARateOfTheDay()
    {
        var invoice = Invoice("CHF");

        _ = await Poster().PostAsync(invoice, Payment(invoice, 100m), null, CancellationToken.None);

        Assert.Equal(2, _harness.Journals.Lines.Items.Count);
        Assert.All(_harness.Journals.Lines.Items, l => Assert.Equal(1m, l.ExchangeRate));
    }

    /// <summary>
    /// A difference without an account refuses the receipt.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_RefusesADifferenceWithoutAnExchangeAccount()
    {
        _harness.Journals.ExchangeRates.Items.Add(new ExchangeRate("CHF", "EUR", PaidAt, 1.05m));
        var invoice = Invoice("CHF");

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, Payment(invoice, 100m), null, CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// A date outside every fiscal period refuses the receipt.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_RefusesADateWithoutAFiscalPeriod()
    {
        var invoice = Invoice();
        var late = new InvoicePayment(invoice.Id, 5m, new DateOnly(2035, 1, 1));

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, late, null, CancellationToken.None));
    }

    /// <summary>
    /// A foreign bank account is refused.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_RefusesABankAccountThatIsNotInTheChart()
    {
        var invoice = Invoice();

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, Payment(invoice, 60m), Guid.NewGuid(), CancellationToken.None));
    }

    /// <summary>
    /// The arguments are required.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_RejectsNullArguments()
    {
        var invoice = Invoice();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, Payment(invoice, 1m), null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(invoice, null!, null, CancellationToken.None));
    }

    private static Invoice Invoice(string currency = "EUR")
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 6, 10), currency);
        invoice.SetTotals(60m, 0m, 60m, 0m, 60m);
        invoice.LinkJournalEntry(Guid.NewGuid());
        return invoice;
    }

    private static InvoicePayment Payment(Invoice invoice, decimal amount, string? method = null)
    {
        var payment = new InvoicePayment(invoice.Id, amount, PaidAt);
        payment.SetDetails(method, "BANK-1", notes: null);
        return payment;
    }

    private InvoicePaymentJournalPoster Poster() => new(_harness.Poster, _harness.DefaultAccounts, _harness.Exchange);
}
