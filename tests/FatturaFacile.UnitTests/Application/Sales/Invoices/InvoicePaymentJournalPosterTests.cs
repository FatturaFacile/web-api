// <copyright file="InvoicePaymentJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoicePaymentJournalPosterTests
{
    private static readonly DateOnly PaidAt = new(2026, 7, 5);

    private readonly PostingHarness _harness = new();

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
        Assert.Equal((JournalTypes.CustomerPaymentSource, payment.Id, PaidAt, "BANK-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((60m, -60m), (_harness.NetDebit(bank), _harness.NetDebit(receivables)));
        Assert.Equal(invoice.ContactId, _harness.Journals.Lines.Items.Single(l => l.AccountId == receivables.Id).PartnerId);
    }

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

    [Fact]
    public async Task PostAsync_BooksAReceiptOnlyOnce()
    {
        _ = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var bank = _harness.Ledger.AddAccount("1010");
        var invoice = Invoice();
        var payment = Payment(invoice, 60m);

        var first = await Poster().PostAsync(invoice, payment, bank.Id, CancellationToken.None);
        var second = await Poster().PostAsync(invoice, payment, bank.Id, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksNothingWithoutABankAccount()
    {
        _ = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var invoice = Invoice();

        Assert.Null(await Poster().PostAsync(invoice, Payment(invoice, 60m), bankAccountId: null, CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksNothingForTheFeeTheBankKept()
    {
        _ = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var bank = _harness.Ledger.AddAccount("1010");
        var invoice = Invoice();
        var fee = Payment(invoice, 2m);
        fee.MarkAsBankFee();

        Assert.Null(await Poster().PostAsync(invoice, fee, bank.Id, CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesWithoutTheReceivablesRole()
    {
        var bank = _harness.Ledger.AddAccount("1010");
        var invoice = Invoice();

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, Payment(invoice, 60m), bank.Id, CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RefusesABankAccountThatIsNotInTheChart()
    {
        _ = _harness.AddRole(PostingAccountRoles.Receivables, "1200");
        var invoice = Invoice();

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, Payment(invoice, 60m), Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsNullArguments()
    {
        var invoice = Invoice();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, Payment(invoice, 1m), null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(invoice, null!, null, CancellationToken.None));
    }

    private static Invoice Invoice()
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 6, 10), "EUR");
        invoice.SetTotals(60m, 0m, 60m, 0m, 60m);
        return invoice;
    }

    private static InvoicePayment Payment(Invoice invoice, decimal amount)
    {
        var payment = new InvoicePayment(invoice.Id, amount, PaidAt);
        payment.SetDetails(paymentMethod: null, "BANK-1", notes: null);
        return payment;
    }

    private InvoicePaymentJournalPoster Poster() => new(_harness.Poster, _harness.Journals.PostingAccounts);
}
