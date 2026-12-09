// <copyright file="SupplierPaymentJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

/// <summary>
/// Tests the ledger entry of a supplier payment.
/// </summary>
public sealed class SupplierPaymentJournalPosterTests
{
    private readonly BankingHarness _harness = new();

    /// <summary>
    /// The payables are debited and the bank is credited.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_DebitsThePayablesAndCreditsTheBank()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var payment = Payment(invoice, 50m);

        var entry = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, null, CancellationToken.None);

        var booked = Assert.Single(_harness.Posting.Journals.Entries.Items);
        Assert.Equal(booked.Id, entry);
        Assert.Equal((JournalTypes.SupplierPaymentSource, payment.Id, "F-77", "Supplier payment: F-77"), (booked.SourceDocumentType, booked.SourceDocumentId, booked.DocumentNumber, booked.Description));
        Assert.Equal(50m, _harness.Posting.NetDebit(_harness.Payables));
        Assert.Equal(-50m, _harness.Posting.NetDebit(_harness.Bank));
        Assert.Equal(invoice.SupplierId, _harness.Posting.Journals.Lines.Items.Single(l => l.AccountId == _harness.Payables.Id).PartnerId);
    }

    /// <summary>
    /// The IBAN picks the bank account.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_CreditsTheBankAccountOfTheIban()
    {
        var gl = _harness.Posting.Ledger.AddAccount("1013");
        var bank = new BankAccount("Second", "IT60X0542811101000000123456");
        bank.Configure("EUR", gl.Id, isDefault: false, isActive: true);
        _harness.Accounts.Items.Add(bank);
        _harness.Posting.BankAccounts.Items.Add(bank);
        var invoice = _harness.AddPassive();

        _ = await _harness.SupplierJournal.PostAsync(invoice, Payment(invoice, 50m), null, "IT60 X054 2811 1010 0000 0123 456", CancellationToken.None);

        Assert.Equal(-50m, _harness.Posting.NetDebit(gl));
    }

    /// <summary>
    /// A payment is booked once.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_IsIdempotentPerPayment()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var payment = Payment(invoice, 50m);

        var first = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, null, CancellationToken.None);
        var second = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, null, CancellationToken.None);

        Assert.Equal(first, second);
        _ = Assert.Single(_harness.Posting.Journals.Entries.Items);
    }

    /// <summary>
    /// The consumed credit, a zero amount and an unposted document book nothing.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_SkipsConsumedCreditZeroAmountAndUnpostedDocuments()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var unposted = new PassiveInvoice(Guid.NewGuid(), "F-0", BankingHarness.BookingDate);

        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, Payment(invoice, 5m, SupplierPayment.CreditUsedType), null, null, CancellationToken.None));
        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, Payment(invoice, 0m), null, null, CancellationToken.None));
        Assert.Null(await _harness.SupplierJournal.PostAsync(unposted, Payment(unposted, 5m), null, null, CancellationToken.None));
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    /// <summary>
    /// A cash discount and an adjustment credit their own accounts.
    /// </summary>
    /// <param name="type">The payment type.</param>
    /// <param name="code">The credited standard account.</param>
    /// <returns>The task of the test.</returns>
    [Theory]
    [InlineData(SupplierPayment.CashDiscountType, "4090")]
    [InlineData("adjustment", "6960")]
    public async Task Post_CreditsTheCounterAccountOfTheType(string type, string code)
    {
        var invoice = _harness.AddPassive();

        _ = await _harness.SupplierJournal.PostAsync(invoice, Payment(invoice, 5m, type), null, null, CancellationToken.None);

        Assert.Equal((5m, -5m), (_harness.Posting.NetDebit(_harness.Payables), _harness.Posting.NetDebit(_harness.Posting.Account(code))));
    }

    /// <summary>
    /// A bank fee is a cost of the company and leaves the payables alone.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_BooksABankFeeAgainstTheBankCharges()
    {
        var invoice = _harness.AddPassive();

        _ = await _harness.SupplierJournal.PostAsync(invoice, Payment(invoice, 3m, SupplierPayment.BankFeeType), _harness.Bank.Id, null, CancellationToken.None);

        Assert.Equal((3m, -3m), (_harness.Posting.NetDebit(_harness.Posting.Account("6800")), _harness.Posting.NetDebit(_harness.Bank)));
        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Payables));
    }

    /// <summary>
    /// A credit note offset clears both documents on the payables.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_ClearsBothDocumentsOfACreditOffset()
    {
        var invoice = _harness.AddPassive("F-1");
        var credit = _harness.AddPassive("NC-1", documentType: PassiveInvoiceStatuses.CreditNoteDocumentType);
        var payment = Payment(invoice, 20m, SupplierPayment.CreditOffsetType);
        payment.SetOffset(credit.Id);

        _ = await _harness.SupplierJournal.PostAsync(invoice, payment, null, null, CancellationToken.None);

        var lines = _harness.Posting.Journals.Lines.Items;
        Assert.Equal(2, lines.Count);
        Assert.All(lines, l => Assert.Equal(_harness.Payables.Id, l.AccountId));
        Assert.Equal(0m, _harness.Posting.NetDebit(_harness.Payables));
        Assert.Equal("Credit note offset: Invoice F-1 / NC-1", lines.Single(l => l.CreditAmount > 0m).Description);
    }

    /// <summary>
    /// An offset waits for the credit note to reach the ledger.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_SkipsAnOffsetWithoutAPostedCreditNote()
    {
        var invoice = _harness.AddPassive();
        var without = Payment(invoice, 20m, SupplierPayment.CreditOffsetType);
        var unknown = Payment(invoice, 20m, SupplierPayment.CreditOffsetType);
        unknown.SetOffset(Guid.NewGuid());

        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, without, null, null, CancellationToken.None));
        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, unknown, null, null, CancellationToken.None));
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    /// <summary>
    /// The arguments are required.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Post_ChecksItsArguments()
    {
        var invoice = _harness.AddPassive();
        var payment = Payment(invoice, 5m);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SupplierJournal.PostAsync(null!, payment, null, null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SupplierJournal.PostAsync(invoice, null!, null, null, CancellationToken.None));
    }

    private static SupplierPayment Payment(PassiveInvoice invoice, decimal amount, string type = SupplierPayment.PaymentType) =>
        new(invoice.Id, amount, BankingHarness.BookingDate, type);
}
