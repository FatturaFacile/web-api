// <copyright file="MarkSupplierInvoicePaidCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class MarkSupplierInvoicePaidCommandHandlerTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task MarkPaid_RecordsAPaymentOfTheOpenBalanceDatedToday()
    {
        var supplier = _harness.AddSupplier("Fornitore SRL");
        var invoice = _harness.AddInvoice(supplier.Id, total: 122m, withholding: 20m);
        _harness.StoredPayments.Add(new SupplierPayment(invoice.Id, 22m, SalesFixtures.Today, SupplierPayment.PaymentType));
        invoice.ApplyPaid(22m);

        var dto = await _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None);

        var payment = Assert.Single(_harness.AddedPayments);
        Assert.Equal(80m, payment.Amount);
        Assert.Equal(SalesFixtures.Today, payment.PaidAt);
        Assert.Equal(MarkSupplierInvoicePaidCommandHandler.PaymentNote, payment.Notes);
        Assert.Equal(PassiveInvoiceStatuses.Paid, dto.PaymentStatus);
        Assert.Equal("Fornitore SRL", dto.SupplierName);
        _harness.Events.Verify(e => e.RecordAsync(DocumentTypes.PassiveInvoice, invoice.Id, "marked_paid", null, It.IsAny<CancellationToken>()), Times.Once);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkPaid_PostsThePaymentToTheDefaultBankLedgerAccount()
    {
        var bank = Guid.NewGuid();
        _harness.BankAccounts.Setup(b => b.DefaultLedgerAccountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(bank);
        var invoice = _harness.AddInvoice(total: 122m);

        _ = await _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None);

        var payment = Assert.Single(_harness.AddedPayments);
        _harness.PaymentJournal.Verify(j => j.PostAsync(invoice, payment, bank, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkPaid_WithoutABankLedgerAccountPassesNoAccountToThePoster()
    {
        _harness.BankAccounts.Setup(b => b.DefaultLedgerAccountAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Guid?)null);
        var invoice = _harness.AddInvoice(total: 122m);

        _ = await _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None);

        _harness.PaymentJournal.Verify(j => j.PostAsync(invoice, It.IsAny<SupplierPayment>(), null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkPaid_WithNothingOpenOnlyFlagsTheDocument()
    {
        var invoice = _harness.AddInvoice(total: 100m, withholding: 100m);

        var dto = await _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None);

        Assert.Empty(_harness.AddedPayments);
        Assert.Equal(PassiveInvoiceStatuses.Paid, dto.PaymentStatus);
    }

    [Fact]
    public async Task MarkPaid_RefusesAnUnknownDocument()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task MarkPaid_RefusesACreditNote()
    {
        var invoice = _harness.AddInvoice(documentType: PassiveInvoiceStatuses.CreditNoteDocumentType);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("invoice"));
    }

    [Fact]
    public async Task MarkPaid_RefusesADocumentThatIsAlreadyPaid()
    {
        var invoice = _harness.AddInvoice();
        invoice.ApplyPaid(122m);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None));

        Assert.Equal("This supplier invoice is already paid.", Assert.Single(exception.Errors["invoice"]));
    }

    [Fact]
    public async Task MarkPaid_RefusesADocumentBlockedForPayment()
    {
        var invoice = _harness.AddInvoice();
        PassiveInvoicesHarness.ForceApprovalStatus(invoice, PassiveInvoiceStatuses.ApprovalPending);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.MarkPaidHandler().Handle(new MarkSupplierInvoicePaidCommand(invoice.Id), CancellationToken.None));
    }

    [Fact]
    public async Task MarkPaid_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.MarkPaidHandler().Handle(null!, CancellationToken.None));
}
