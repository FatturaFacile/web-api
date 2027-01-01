// <copyright file="SupplierInvoiceApprovalFlaggerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierInvoiceApprovalFlaggerTests
{
    private readonly InMemoryRepository<ApprovalMatrix> _matrices = new();

    [Fact]
    public async Task Flag_WithoutAnInvoiceMatrix_LeavesTheInvoicePayable()
    {
        _matrices.Items.Add(new ApprovalMatrix("PO", "Orders", ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseOrder)));
        var invoice = Invoice("TD01");

        await new SupplierInvoiceApprovalFlagger(_matrices).FlagAsync(invoice, CancellationToken.None);

        Assert.Equal(PassiveInvoiceStatuses.ApprovalNotRequired, invoice.ApprovalStatus);
        Assert.False(invoice.IsPaymentBlocked);
    }

    [Fact]
    public async Task Flag_WithAnInvoiceMatrix_MakesTheInvoiceWaitForASubmission()
    {
        AddInvoiceMatrix();
        var invoice = Invoice("TD01");

        await new SupplierInvoiceApprovalFlagger(_matrices).FlagAsync(invoice, CancellationToken.None);

        Assert.Equal(PassiveInvoiceStatuses.ApprovalPending, invoice.ApprovalStatus);
        Assert.True(invoice.IsPaymentBlocked);
    }

    [Fact]
    public async Task Flag_ACreditNote_IsLeftOut()
    {
        AddInvoiceMatrix();
        var invoice = Invoice(PassiveInvoiceStatuses.CreditNoteDocumentType);

        await new SupplierInvoiceApprovalFlagger(_matrices).FlagAsync(invoice, CancellationToken.None);

        Assert.Equal(PassiveInvoiceStatuses.ApprovalNotRequired, invoice.ApprovalStatus);
    }

    private static PassiveInvoice Invoice(string documentType)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", new DateOnly(2027, 1, 1));
        invoice.SetKind(documentType, "EUR");
        return invoice;
    }

    private void AddInvoiceMatrix() =>
        _matrices.Items.Add(new ApprovalMatrix("PI", "Invoices", ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice)));
}
