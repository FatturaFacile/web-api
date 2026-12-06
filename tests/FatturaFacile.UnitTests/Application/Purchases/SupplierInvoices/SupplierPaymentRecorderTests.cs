// <copyright file="SupplierPaymentRecorderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class SupplierPaymentRecorderTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Record_PayingTheWholeBalanceMarksTheDocumentPaid()
    {
        var invoice = _harness.AddInvoice();

        var payment = await _harness.Recorder.RecordAsync(invoice, 122m, SalesFixtures.Today, SupplierPayment.PaymentType, "Wire", CancellationToken.None);

        Assert.Equal(PassiveInvoiceStatuses.Paid, invoice.PaymentStatus);
        Assert.True(invoice.IsReconciled);
        Assert.Equal(122m, invoice.TotalPaid);
        Assert.Equal(invoice.TenantId, payment.TenantId);
        Assert.Equal("EUR", payment.Currency);
        Assert.Equal("Wire", payment.Notes);
        Assert.Same(payment, Assert.Single(_harness.AddedPayments));
    }

    [Fact]
    public async Task Record_RoundsTheAmountAndKeepsAPartialPaymentOpen()
    {
        var invoice = _harness.AddInvoice();

        var payment = await _harness.Recorder.RecordAsync(invoice, 50.004m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None);

        Assert.Equal(50m, payment.Amount);
        Assert.Equal(PassiveInvoiceStatuses.PartiallyPaid, invoice.PaymentStatus);
        Assert.Equal(72m, invoice.OpenAmount);
    }

    [Fact]
    public async Task Record_AddsTheSavedPaymentsButNotTheBankFees()
    {
        var invoice = _harness.AddInvoice();
        _harness.StoredPayments.Add(new SupplierPayment(invoice.Id, 40m, SalesFixtures.Today, SupplierPayment.PaymentType));
        _harness.StoredPayments.Add(new SupplierPayment(invoice.Id, 10m, SalesFixtures.Today, SupplierPayment.BankFeeType));
        _harness.StoredPayments.Add(new SupplierPayment(Guid.NewGuid(), 99m, SalesFixtures.Today, SupplierPayment.PaymentType));

        _ = await _harness.Recorder.RecordAsync(invoice, 30m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None);

        Assert.Equal(70m, invoice.TotalPaid);
    }

    [Fact]
    public async Task Record_ABankFeeDoesNotReduceTheDebtNorTheBalanceCheck()
    {
        var invoice = _harness.AddInvoice();

        _ = await _harness.Recorder.RecordAsync(invoice, 500m, SalesFixtures.Today, SupplierPayment.BankFeeType, null, CancellationToken.None);

        Assert.Equal(0m, invoice.TotalPaid);
        Assert.Equal(PassiveInvoiceStatuses.Unpaid, invoice.PaymentStatus);
    }

    [Fact]
    public async Task Record_UsesTheActiveTenantWhenTheDocumentHasNone()
    {
        var invoice = _harness.AddInvoice();
        invoice.AssignTenant(null);

        var payment = await _harness.Recorder.RecordAsync(invoice, 10m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None);

        Assert.Equal(_harness.TenantId, payment.TenantId);
    }

    [Fact]
    public async Task Record_RefusesAPaymentAboveTheBalance()
    {
        var invoice = _harness.AddInvoice();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.Recorder.RecordAsync(invoice, 122.01m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("amount"));
        Assert.Empty(_harness.AddedPayments);
    }

    [Fact]
    public async Task Record_RefusesACreditNote()
    {
        var invoice = _harness.AddInvoice(documentType: PassiveInvoiceStatuses.CreditNoteDocumentType);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.Recorder.RecordAsync(invoice, 10m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("invoice"));
    }

    [Theory]
    [InlineData(PassiveInvoiceStatuses.ApprovalPending)]
    [InlineData(PassiveInvoiceStatuses.ApprovalInApproval)]
    [InlineData(PassiveInvoiceStatuses.ApprovalRejected)]
    [InlineData(PassiveInvoiceStatuses.ApprovalMatchBlocked)]
    public async Task Record_RefusesADocumentBlockedForPayment(string approval)
    {
        var invoice = _harness.AddInvoice(number: "F-77");
        PassiveInvoicesHarness.ForceApprovalStatus(invoice, approval);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.Recorder.RecordAsync(invoice, 10m, SalesFixtures.Today, SupplierPayment.PaymentType, null, CancellationToken.None));

        Assert.Contains("F-77", Assert.Single(exception.Errors["invoice"]), StringComparison.Ordinal);
    }

    [Fact]
    public void AssertPayable_AcceptsAnApprovedInvoice()
    {
        var invoice = _harness.AddInvoice();
        PassiveInvoicesHarness.ForceApprovalStatus(invoice, PassiveInvoiceStatuses.ApprovalApproved);

        SupplierPaymentRecorder.AssertPayable(invoice);

        Assert.False(invoice.IsPaymentBlocked);
    }

    [Fact]
    public async Task NullArguments_Throw()
    {
        var invoice = _harness.AddInvoice();

        Assert.Throws<ArgumentNullException>(() => SupplierPaymentRecorder.AssertNotCreditNote(null!));
        Assert.Throws<ArgumentNullException>(() => SupplierPaymentRecorder.AssertNotBlocked(null!));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Recorder.RecordAsync(null!, 1m, SalesFixtures.Today, "payment", null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Recorder.RecordAsync(invoice, 1m, SalesFixtures.Today, null!, null, CancellationToken.None));
    }
}
