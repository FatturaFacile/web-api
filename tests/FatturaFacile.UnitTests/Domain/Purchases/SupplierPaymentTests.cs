// <copyright file="SupplierPaymentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class SupplierPaymentTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void New_StoresTheMandatoryFields()
    {
        var invoice = Guid.NewGuid();

        var payment = new SupplierPayment(invoice, 50m, Day, " payment ");

        Assert.Equal((invoice, 50m, Day, SupplierPayment.PaymentType), (payment.PassiveInvoiceId, payment.Amount, payment.PaidAt, payment.Type));
        Assert.Null(payment.Currency);
        Assert.Null(payment.Reference);
        Assert.Null(payment.Notes);
        Assert.Null(payment.TenantId);
        Assert.Null(payment.BankStatementLineId);
        Assert.Null(payment.OffsetPassiveInvoiceId);
    }

    [Fact]
    public void New_RejectsANegativeAmountAndABlankType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierPayment(Guid.NewGuid(), -1m, Day, "payment"));
        Assert.Throws<ArgumentException>(() => new SupplierPayment(Guid.NewGuid(), 1m, Day, " "));
    }

    [Fact]
    public void SetDetails_TrimsTheFields()
    {
        var payment = new SupplierPayment(Guid.NewGuid(), 0m, Day, SupplierPayment.BankFeeType);
        var tenant = Guid.NewGuid();

        payment.SetDetails(" EUR ", " ref ", " note ");
        payment.AssignTenant(tenant);

        Assert.Equal(("EUR", "ref", "note", tenant), (payment.Currency, payment.Reference, payment.Notes, payment.TenantId));
        payment.SetDetails(null, " ", null);
        Assert.Null(payment.Currency);
        Assert.Null(payment.Reference);
    }
}
