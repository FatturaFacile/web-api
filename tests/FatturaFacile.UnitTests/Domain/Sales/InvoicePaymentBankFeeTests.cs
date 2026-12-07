// <copyright file="InvoicePaymentBankFeeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoicePaymentBankFeeTests
{
    [Fact]
    public void MarkAsBankFee_ChangesTheTypeOfThePayment()
    {
        var payment = new InvoicePayment(Guid.NewGuid(), 5m, new DateOnly(2026, 3, 1));
        Assert.Equal(InvoicePayment.TypePayment, payment.Type);

        payment.MarkAsBankFee();

        Assert.Equal(InvoicePayment.TypeBankFee, payment.Type);
    }

    [Fact]
    public void SetBankAccount_AndLinkJournalEntry_KeepTheLedgerSideOfTheReceipt()
    {
        var payment = new InvoicePayment(Guid.NewGuid(), 5m, new DateOnly(2026, 3, 1));
        var bank = Guid.NewGuid();
        var entry = Guid.NewGuid();

        payment.SetBankAccount(bank);
        payment.LinkJournalEntry(entry);

        Assert.Equal((bank, entry), (payment.BankAccountId, payment.JournalEntryId));
    }
}
