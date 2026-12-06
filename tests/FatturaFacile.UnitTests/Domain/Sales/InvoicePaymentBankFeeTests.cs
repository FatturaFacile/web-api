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
}
