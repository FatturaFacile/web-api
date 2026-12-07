// <copyright file="SupplierPaymentJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class SupplierPaymentJournalPosterTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Post_DebitsThePayablesAndCreditsTheBank()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var payment = new SupplierPayment(invoice.Id, 50m, BankingHarness.BookingDate, SupplierPayment.PaymentType);

        var entry = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, CancellationToken.None);

        Assert.NotNull(entry);
        Assert.Equal(50m, _harness.Posting.NetDebit(_harness.Payables));
        Assert.Equal(-50m, _harness.Posting.NetDebit(_harness.Bank));
    }

    [Fact]
    public async Task Post_IsIdempotentPerPayment()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var payment = new SupplierPayment(invoice.Id, 50m, BankingHarness.BookingDate, SupplierPayment.PaymentType);

        var first = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, CancellationToken.None);
        var second = await _harness.SupplierJournal.PostAsync(invoice, payment, _harness.Bank.Id, CancellationToken.None);

        Assert.Equal(first, second);
        _ = Assert.Single(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Post_SkipsWithoutABankAccountAndForNonCashPayments()
    {
        var invoice = _harness.AddPassive(total: 122m);
        var cash = new SupplierPayment(invoice.Id, 50m, BankingHarness.BookingDate, SupplierPayment.PaymentType);
        var discount = new SupplierPayment(invoice.Id, 5m, BankingHarness.BookingDate, SupplierPayment.CashDiscountType);
        var zero = new SupplierPayment(invoice.Id, 0m, BankingHarness.BookingDate, SupplierPayment.PaymentType);

        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, cash, bankLedgerAccountId: null, CancellationToken.None));
        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, discount, _harness.Bank.Id, CancellationToken.None));
        Assert.Null(await _harness.SupplierJournal.PostAsync(invoice, zero, _harness.Bank.Id, CancellationToken.None));
        Assert.Empty(_harness.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Post_ChecksItsArguments()
    {
        var invoice = _harness.AddPassive();
        var payment = new SupplierPayment(invoice.Id, 5m, BankingHarness.BookingDate, SupplierPayment.PaymentType);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SupplierJournal.PostAsync(null!, payment, null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.SupplierJournal.PostAsync(invoice, null!, null, CancellationToken.None));
    }
}
