// <copyright file="PaymentScheduleCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PaymentScheduleCalculatorTests
{
    private static readonly DateOnly BaseDate = new(2026, 1, 15);

    [Fact]
    public void Compute_WithoutInstallments_ReturnsASingleEntryForTheWholeAmount()
    {
        var term = new PaymentTerm("30", "Thirty");

        var schedule = PaymentScheduleCalculator.Compute(term, [], 100m, BaseDate);

        var entry = Assert.Single(schedule.Installments);
        Assert.Equal(1, entry.Sequence);
        Assert.Equal(new DateOnly(2026, 2, 14), entry.DueDate);
        Assert.Equal(100m, entry.Percent);
        Assert.Equal(100m, entry.Amount);
        Assert.Equal(100m, schedule.Total);
        Assert.Null(schedule.Discount);
    }

    [Fact]
    public void Compute_EndOfMonth_MovesTheDueDateToTheLastDayOfTheMonth()
    {
        var term = new PaymentTerm("30EOM", "Thirty end of month");
        term.SetEndOfMonth(true);

        var schedule = PaymentScheduleCalculator.Compute(term, [], 100m, BaseDate);

        Assert.Equal(new DateOnly(2026, 2, 28), schedule.Installments[0].DueDate);
    }

    [Fact]
    public void Compute_Installments_AreOrderedAndTheLastAbsorbsTheRounding()
    {
        var term = new PaymentTerm("3", "Three");
        var id = term.Id;
        var installments = new[]
        {
            new PaymentTermInstallment(id, null, 3, 33.34m, 90),
            new PaymentTermInstallment(id, null, 1, 33.33m, 30),
            new PaymentTermInstallment(id, null, 2, 33.33m, 60),
        };

        var schedule = PaymentScheduleCalculator.Compute(term, installments, 100m, BaseDate);

        Assert.Equal([1, 2, 3], schedule.Installments.Select(i => i.Sequence));
        Assert.Equal([33.33m, 33.33m, 33.34m], schedule.Installments.Select(i => i.Amount));
        Assert.Equal(100m, schedule.Installments.Sum(i => i.Amount));
        Assert.Equal(new DateOnly(2026, 2, 14), schedule.Installments[0].DueDate);
        Assert.Equal(new DateOnly(2026, 3, 16), schedule.Installments[1].DueDate);
        Assert.Equal(new DateOnly(2026, 4, 15), schedule.Installments[2].DueDate);
    }

    [Fact]
    public void Compute_RoundsHalfAwayFromZero()
    {
        var term = new PaymentTerm("2", "Two");
        var id = term.Id;
        var installments = new[]
        {
            new PaymentTermInstallment(id, null, 1, 50m, 0),
            new PaymentTermInstallment(id, null, 2, 50m, 30),
        };

        var schedule = PaymentScheduleCalculator.Compute(term, installments, 0.05m, BaseDate);

        Assert.Equal(0.03m, schedule.Installments[0].Amount);
        Assert.Equal(0.02m, schedule.Installments[1].Amount);
    }

    [Fact]
    public void Compute_WithDiscount_ReturnsTheEarlyPaymentDiscount()
    {
        var term = new PaymentTerm("D", "Discounted");
        term.SetDiscount(2m, 10);

        var schedule = PaymentScheduleCalculator.Compute(term, [], 250m, BaseDate);

        var discount = Assert.IsType<EarlyPaymentDiscount>(schedule.Discount);
        Assert.Equal(2m, discount.Percent);
        Assert.Equal(10, discount.Days);
        Assert.Equal(new DateOnly(2026, 1, 25), discount.Deadline);
        Assert.Equal(5m, discount.Amount);
    }

    [Fact]
    public void Compute_NullTerm_Throws() =>
        Assert.Throws<ArgumentNullException>(() => PaymentScheduleCalculator.Compute(null!, [], 1m, BaseDate));

    [Fact]
    public void Compute_NullInstallments_Throws() =>
        Assert.Throws<ArgumentNullException>(() => PaymentScheduleCalculator.Compute(new PaymentTerm("C", "N"), null!, 1m, BaseDate));
}
