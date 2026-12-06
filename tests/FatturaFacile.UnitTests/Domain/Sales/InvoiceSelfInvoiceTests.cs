// <copyright file="InvoiceSelfInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoiceSelfInvoiceTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_IsNotASelfInvoice()
    {
        var invoice = Create();

        Assert.False(invoice.IsSelfInvoice);
        Assert.Null(invoice.DocumentType);
        Assert.Null(invoice.SourcePassiveInvoiceId);
        Assert.Null(invoice.VatNature);
    }

    [Fact]
    public void MarkSelfInvoice_StoresTheTypeTheSourceAndTheNature()
    {
        var invoice = Create();
        var source = Guid.NewGuid();

        invoice.MarkSelfInvoice("TD17", source, "N6.9");

        Assert.Equal(("TD17", source, "N6.9", true), (invoice.DocumentType, invoice.SourcePassiveInvoiceId, invoice.VatNature, invoice.IsSelfInvoice));
    }

    [Fact]
    public void MarkSelfInvoice_AcceptsNoNature()
    {
        var invoice = Create();

        invoice.MarkSelfInvoice("TD16", Guid.NewGuid(), vatNature: null);

        Assert.Null(invoice.VatNature);
    }

    [Fact]
    public void MarkSelfInvoice_RejectsInvalidArguments()
    {
        var invoice = Create();

        Assert.Throws<ArgumentNullException>(() => invoice.MarkSelfInvoice(null!, Guid.NewGuid(), null));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.MarkSelfInvoice("TD99", Guid.NewGuid(), null));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.MarkSelfInvoice("TD16", Guid.NewGuid(), "N2"));
    }

    [Fact]
    public void IsSelfInvoice_IsFalseForANonSelfInvoiceType()
    {
        var invoice = Create();

        invoice.MarkSelfInvoice("TD01", Guid.NewGuid(), null);

        Assert.False(invoice.IsSelfInvoice);
    }

    [Fact]
    public void Issue_ASelfInvoice_HasNothingToCollect()
    {
        var invoice = Create();
        invoice.MarkSelfInvoice("TD17", Guid.NewGuid(), "N6.9");

        invoice.Issue(Now, by: null);

        Assert.Equal((InvoiceStatuses.Posted, 0m), (invoice.Status, invoice.ReceivableAmount));
    }

    [Fact]
    public void Issue_AStandardInvoice_KeepsTheReceivable()
    {
        var invoice = Create();

        invoice.Issue(Now, by: null);

        Assert.Equal(122m, invoice.ReceivableAmount);
    }

    private static Invoice Create()
    {
        var invoice = new Invoice(Guid.CreateVersion7(), "INV-2026-0001", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "EUR");
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        return invoice;
    }
}
