// <copyright file="Us1099SupplierPaymentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099SupplierPaymentDtoTests
{
    [Fact]
    public void From_FormatsTheAmountAndTheDay()
    {
        var invoice = Guid.NewGuid();
        var payment = new SupplierPayment(invoice, 250m, new DateOnly(2026, 3, 10), SupplierPayment.PaymentType);
        payment.SetDetails("USD", "REF-1", notes: null);

        var dto = Us1099SupplierPaymentDto.From(payment, "FT-1");

        Assert.Equal((payment.Id, invoice, "FT-1", "2026-03-10", "250.00", "USD", "REF-1"), (dto.Id, dto.PassiveInvoiceId, dto.InvoiceNumber, dto.PaidAt, dto.Amount, dto.Currency, dto.Reference));
    }

    [Fact]
    public void From_LeavesTheUnknownFieldsNull()
    {
        var dto = Us1099SupplierPaymentDto.From(new SupplierPayment(Guid.NewGuid(), 1m, new DateOnly(2026, 3, 10), SupplierPayment.PaymentType), invoiceNumber: null);

        Assert.Equal((null, null, null), (dto.InvoiceNumber, dto.Currency, dto.Reference));
    }

    [Fact]
    public void From_RejectsAMissingPayment() =>
        Assert.Throws<ArgumentNullException>(() => Us1099SupplierPaymentDto.From(null!, null));
}
