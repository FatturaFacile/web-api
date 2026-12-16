// <copyright file="FxHamburgCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The Hamburg scalar method: the divisor, the day count and the credit and debit numbers of a period.</summary>
public sealed class FxHamburgCalculatorTests
{
    private static readonly DateOnly January = new(2030, 1, 1);

    [Fact]
    public void Divisor_Is365_OnlyForAct365()
    {
        Assert.Equal(365m, FxHamburgCalculator.Divisor(FxDayCountConventions.Act365));
        Assert.Equal(360m, FxHamburgCalculator.Divisor(FxDayCountConventions.Act360));
        Assert.Equal(360m, FxHamburgCalculator.Divisor(FxDayCountConventions.Thirty360));
    }

    [Fact]
    public void Days_CountTheCalendar_OrThe30360Month_AndNeverGoNegative()
    {
        Assert.Equal(30, FxHamburgCalculator.Days(FxDayCountConventions.Act360, January, new DateOnly(2030, 1, 31)));
        Assert.Equal(0, FxHamburgCalculator.Days(FxDayCountConventions.Act365, new DateOnly(2030, 2, 1), January));
        Assert.Equal(31, FxHamburgCalculator.Days(FxDayCountConventions.Thirty360, new DateOnly(2030, 1, 31), new DateOnly(2030, 3, 1)));
        Assert.Equal(60, FxHamburgCalculator.Days(FxDayCountConventions.Thirty360, new DateOnly(2030, 1, 30), new DateOnly(2030, 3, 31)));
        Assert.Equal(90, FxHamburgCalculator.Days(FxDayCountConventions.Thirty360, new DateOnly(2030, 1, 1), new DateOnly(2030, 3, 31)));
        Assert.Equal(0, FxHamburgCalculator.Days(FxDayCountConventions.Thirty360, new DateOnly(2030, 3, 1), January));
    }

    [Fact]
    public void Statement_SplitsThePeriodAtEveryMovement_AndPricesTheCreditAndTheDebitNumbers()
    {
        var statement = FxHamburgCalculator.Statement(
            [new FxScalarMovement(new DateOnly(2030, 1, 11), 1_000m), new FxScalarMovement(new DateOnly(2030, 1, 21), -500m)],
            openingBalance: 0m,
            January,
            new DateOnly(2030, 1, 31),
            FxDayCountConventions.Act360,
            creditRatePercent: 3m,
            debitRatePercent: 5m);

        Assert.Equal(3, statement.Intervals.Count);
        Assert.Equal((January, new DateOnly(2030, 1, 10), 10, 0m, 0m, "none"), Shape(statement.Intervals[0]));
        Assert.Equal((new DateOnly(2030, 1, 11), new DateOnly(2030, 1, 20), 10, 1_000m, 100m, "credit"), Shape(statement.Intervals[1]));
        Assert.Equal((new DateOnly(2030, 1, 21), new DateOnly(2030, 1, 31), 11, -500m, -55m, "debit"), Shape(statement.Intervals[2]));
        Assert.Equal((100m, 55m), (statement.CreditorNumbers, statement.DebtorNumbers));
        Assert.Equal((0.83m, 0.76m, 0.07m, -500m), (statement.CreditInterest, statement.DebitInterest, statement.NetInterest, statement.ClosingBalance));
    }

    [Fact]
    public void Statement_StartsFromTheOpeningBalance_TheLastMovementOfTheFirstDay_AndIgnoresLaterMovements()
    {
        var statement = FxHamburgCalculator.Statement(
            [
                new FxScalarMovement(January, 300m),
                new FxScalarMovement(January, 400m),
                new FxScalarMovement(new DateOnly(2030, 1, 5), 900m),
                new FxScalarMovement(new DateOnly(2030, 1, 5), 800m),
                new FxScalarMovement(new DateOnly(2030, 2, 5), 5_000m),
            ],
            openingBalance: 100m,
            January,
            new DateOnly(2030, 1, 10),
            FxDayCountConventions.Act360,
            creditRatePercent: 3.6m,
            debitRatePercent: 0m);

        Assert.Equal(2, statement.Intervals.Count);
        Assert.Equal((400m, 4, 16m), (statement.Intervals[0].Balance, statement.Intervals[0].Days, statement.Intervals[0].Numbers));
        Assert.Equal((800m, 6, 48m), (statement.Intervals[1].Balance, statement.Intervals[1].Days, statement.Intervals[1].Numbers));
        Assert.Equal((64m, 0m, 0.64m, 800m), (statement.CreditorNumbers, statement.DebtorNumbers, statement.CreditInterest, statement.ClosingBalance));
    }

    [Fact]
    public void Statement_UsesTheConventionOfThePool()
    {
        var thirty = FxHamburgCalculator.Statement([], 1_000m, January, new DateOnly(2030, 1, 31), FxDayCountConventions.Thirty360, 3m, 0m);
        var year = FxHamburgCalculator.Statement([], 10_000m, January, January, FxDayCountConventions.Act365, 3.65m, 0m);
        var empty = FxHamburgCalculator.Statement([], 0m, January, January, FxDayCountConventions.Act360, 3m, 5m);

        Assert.Equal((30, 300m, 2.5m), (thirty.Intervals[0].Days, thirty.CreditorNumbers, thirty.CreditInterest));
        Assert.Equal((100m, 1m), (year.CreditorNumbers, year.CreditInterest));
        Assert.Equal((0m, 0m, 0m, 0m), (empty.CreditorNumbers, empty.DebtorNumbers, empty.NetInterest, empty.ClosingBalance));
        _ = Assert.Throws<ArgumentNullException>(() => FxHamburgCalculator.Statement(null!, 0m, January, January, FxDayCountConventions.Act360, 0m, 0m));
    }

    private static (DateOnly From, DateOnly To, int Days, decimal Balance, decimal Numbers, string Side) Shape(FxScalarInterval interval) =>
        (interval.From, interval.To, interval.Days, interval.Balance, interval.Numbers, interval.Side);
}
