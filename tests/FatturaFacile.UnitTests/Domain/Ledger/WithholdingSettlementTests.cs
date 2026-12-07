// <copyright file="WithholdingSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class WithholdingSettlementTests
{
    [Fact]
    public void Constructor_StartsCalculatedWithTheDueDateOfTheNextMonth()
    {
        var settlement = new WithholdingSettlement(2026, 3, "eur");

        Assert.Equal((2026, 3, "EUR", "calculated", new DateOnly(2026, 4, 16), "2026-03"), (settlement.Year, settlement.Month, settlement.Currency, settlement.Status, settlement.DueDate, settlement.PeriodLabel));
        Assert.Equal((0m, 0m), (settlement.TotalWithheld, settlement.TotalF24));
    }

    [Fact]
    public void Constructor_DecemberIsDueInJanuaryOfTheNextYear() =>
        Assert.Equal(new DateOnly(2027, 1, 16), new WithholdingSettlement(2026, 12, "EUR").DueDate);

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Constructor_RejectsAMonthOutsideTheYear(int month) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new WithholdingSettlement(2026, month, "EUR"));

    [Fact]
    public void Constructor_RejectsACurrencyThatIsNotThreeCharacters() =>
        Assert.ThrowsAny<ArgumentException>(() => new WithholdingSettlement(2026, 3, "EURO"));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var settlement = new WithholdingSettlement(2026, 3, "EUR");
        var tenant = Guid.NewGuid();

        settlement.AssignTenant(tenant);

        Assert.Equal(tenant, settlement.TenantId);
    }

    [Fact]
    public void ApplyCalculation_StoresTheTotalsAndTheUser()
    {
        var settlement = new WithholdingSettlement(2026, 3, "EUR");
        var user = Guid.NewGuid();

        settlement.ApplyCalculation(300m, 200m, user);

        Assert.Equal((300m, 200m, user), (settlement.TotalWithheld, settlement.TotalF24, settlement.CalculatedBy));
    }

    [Fact]
    public void ApplyCalculation_RefusesAPaidSettlement()
    {
        var settlement = new WithholdingSettlement(2026, 3, "EUR");
        settlement.MarkPaid(new DateOnly(2026, 4, 16), null, null);

        _ = Assert.Throws<InvalidOperationException>(() => settlement.ApplyCalculation(1m, 1m, null));
    }

    [Fact]
    public void MarkPaid_StoresThePaymentAndRefusesASecondPayment()
    {
        var settlement = new WithholdingSettlement(2026, 3, "EUR");
        var (user, journal) = (Guid.NewGuid(), Guid.NewGuid());

        settlement.MarkPaid(new DateOnly(2026, 4, 16), user, journal);

        Assert.Equal(("paid", new DateOnly(2026, 4, 16), user, journal), (settlement.Status, settlement.PaymentDate, settlement.PaidBy, settlement.PaymentJournalId));
        _ = Assert.Throws<InvalidOperationException>(() => settlement.MarkPaid(new DateOnly(2026, 4, 17), null, null));
    }
}
