// <copyright file="Us1099PaymentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class Us1099PaymentTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);

    [Fact]
    public void Constructor_KeepsTheFields()
    {
        var recipient = Guid.NewGuid();
        var supplierPayment = Guid.NewGuid();

        var payment = new Us1099Payment(recipient, supplierPayment, Day, 125.5m, "1099-NEC", "1");

        Assert.Equal((recipient, supplierPayment, Day, 125.5m, "USD", "1099-NEC", "1"), (payment.RecipientId, payment.SupplierPaymentId, payment.PaidOn, payment.Amount, payment.Currency, payment.FormType, payment.Box));
        Assert.Null(payment.PaymentMethod);
        Assert.Null(payment.Reference);
    }

    [Fact]
    public void Constructor_RejectsAnUnknownForm() =>
        Assert.Throws<ArgumentException>(() => new Us1099Payment(Guid.NewGuid(), null, Day, 1m, "1099-K", "1"));

    [Fact]
    public void Constructor_RejectsABoxOfAnotherForm() =>
        Assert.Throws<ArgumentException>(() => new Us1099Payment(Guid.NewGuid(), null, Day, 1m, "1099-NEC", "2"));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_RejectsAnAmountThatIsNotPositive(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Us1099Payment(Guid.NewGuid(), null, Day, amount, "1099-NEC", "1"));

    [Fact]
    public void Revise_ReplacesTheAttributes()
    {
        var payment = new Us1099Payment(Guid.NewGuid(), null, Day, 1m, "1099-NEC", "1");

        payment.Revise(Day.AddDays(1), 50m, "1099-MISC", "10", " check ", " REF ");

        Assert.Equal((Day.AddDays(1), 50m, "1099-MISC", "10", "check", "REF"), (payment.PaidOn, payment.Amount, payment.FormType, payment.Box, payment.PaymentMethod, payment.Reference));
    }

    [Fact]
    public void Revise_RejectsATextThatIsTooLong()
    {
        var payment = new Us1099Payment(Guid.NewGuid(), null, Day, 1m, "1099-NEC", "1");

        Assert.Throws<ArgumentOutOfRangeException>(() => payment.Revise(Day, 1m, "1099-NEC", "1", new string('m', 21), null));
        Assert.Throws<ArgumentOutOfRangeException>(() => payment.Revise(Day, 1m, "1099-NEC", "1", null, new string('r', 121)));
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var payment = new Us1099Payment(Guid.NewGuid(), null, Day, 1m, "1099-NEC", "1");
        var tenant = Guid.NewGuid();

        payment.AssignTenant(tenant);

        Assert.Equal(tenant, payment.TenantId);
    }
}
