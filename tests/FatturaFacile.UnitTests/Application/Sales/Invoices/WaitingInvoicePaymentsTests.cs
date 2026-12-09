// <copyright file="WaitingInvoicePaymentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

/// <summary>
/// Tests the posting of the receipts that waited for their invoice.
/// </summary>
public sealed class WaitingInvoicePaymentsTests
{
    private readonly InMemoryRepository<InvoicePayment> _payments = new();
    private readonly Mock<IInvoicePaymentJournalPoster> _journal = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    /// <summary>
    /// The waiting receipts are posted oldest first after the invoice entry is saved.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_PostsTheWaitingReceiptsOldestFirst()
    {
        var invoice = Invoice(posted: true);
        var late = Add(invoice, new DateOnly(2026, 7, 2));
        var early = Add(invoice, new DateOnly(2026, 7, 1));
        var done = Add(invoice, new DateOnly(2026, 6, 1));
        done.LinkJournalEntry(Guid.NewGuid());
        var order = new List<Guid>();
        var entry = Guid.NewGuid();
        _journal
            .Setup(j => j.PostAsync(invoice, It.IsAny<InvoicePayment>(), null, It.IsAny<CancellationToken>()))
            .Callback<Invoice, InvoicePayment, Guid?, CancellationToken>((_, payment, _, _) => order.Add(payment.Id))
            .ReturnsAsync(entry);

        await Service().PostAsync(invoice, CancellationToken.None);

        Assert.Equal([early.Id, late.Id], order);
        Assert.Equal((entry, entry), (early.JournalEntryId, late.JournalEntryId));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Nothing happens without waiting receipts or while the invoice is not in the ledger.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_DoesNothingWithoutReceiptsOrInvoiceEntry()
    {
        var unposted = Invoice(posted: false);
        _ = Add(unposted, new DateOnly(2026, 7, 1));

        await Service().PostAsync(unposted, CancellationToken.None);
        await Service().PostAsync(Invoice(posted: true), CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _journal.VerifyNoOtherCalls();
    }

    /// <summary>
    /// The invoice is required.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task PostAsync_RejectsANullInvoice() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Service().PostAsync(null!, CancellationToken.None));

    private static Invoice Invoice(bool posted)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 6, 10), "EUR");
        if (posted)
        {
            invoice.LinkJournalEntry(Guid.NewGuid());
        }

        return invoice;
    }

    private InvoicePayment Add(Invoice invoice, DateOnly paidAt)
    {
        var payment = new InvoicePayment(invoice.Id, 10m, paidAt);
        _payments.Items.Add(payment);
        return payment;
    }

    private WaitingInvoicePayments Service() => new(_payments, _journal.Object, _unitOfWork.Object);
}
