// <copyright file="Us1099PaymentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099PaymentDtoTests
{
    [Fact]
    public void From_FormatsTheAmountAndTheDay()
    {
        var recipient = Guid.NewGuid();
        var supplierPayment = Guid.NewGuid();
        var payment = new Us1099Payment(recipient, supplierPayment, new DateOnly(2026, 3, 10), 125.5m, "1099-MISC", "10");
        payment.Revise(payment.PaidOn, 125.5m, "1099-MISC", "10", "check", "REF");

        var dto = Us1099PaymentDto.From(payment);

        Assert.Equal((payment.Id, recipient, supplierPayment, "2026-03-10", "125.50", "USD"), (dto.Id, dto.RecipientId, dto.SupplierPaymentId, dto.PaidOn, dto.Amount, dto.Currency));
        Assert.Equal(("1099-MISC", "10", "check", "REF"), (dto.FormType, dto.Box, dto.PaymentMethod, dto.Reference));
    }

    [Fact]
    public void From_LeavesTheUnsetFieldsNull()
    {
        var dto = Us1099PaymentDto.From(new Us1099Payment(Guid.NewGuid(), null, new DateOnly(2026, 3, 10), 1m, "1099-NEC", "1"));

        Assert.Equal((null, null, null), (dto.SupplierPaymentId, dto.PaymentMethod, dto.Reference));
    }

    [Fact]
    public void From_RejectsAMissingPayment() =>
        Assert.Throws<ArgumentNullException>(() => Us1099PaymentDto.From(null!));
}
