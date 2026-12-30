// <copyright file="IntercompanyReconciliationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the reconciliation, payment and signal rules.</summary>
public sealed class IntercompanyReconciliationRulesTests
{
    private static readonly DateOnly AsOf = new(2026, 3, 31);

    [Theory]
    [InlineData("2026-03-29", "timing", "in_transit")]
    [InlineData("2026-03-01", "missing_counterpart", "missing_in_counterparty")]
    public void Classify_WithoutCounterpart_DependsOnTheAge(string date, string anomaly, string reason)
    {
        var issued = Issued() with { Date = DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture) };

        var verdict = IntercompanyClassifier.Classify(issued, received: null, AsOf, 1m, 5);

        Assert.Equal(anomaly, verdict.Anomaly);
        Assert.Equal(reason, verdict.Reason);
        Assert.Equal(122m, verdict.Difference);
    }

    [Theory]
    [InlineData("CHF", 122, 100, 1, "fx", "currency_mismatch")]
    [InlineData("EUR", 100, 100, 1, "tax", "tax_difference")]
    [InlineData("EUR", 90, 90, 1, "amount", "amount_difference")]
    [InlineData("EUR", 122, 100, 1.1, "fx", "rate_difference")]
    [InlineData("EUR", 122, 100, 1, "none", null)]
    public void Classify_ComparesTheFigures(string currency, int amount, int net, double rate, string anomaly, string? reason)
    {
        var issued = Issued();
        var groupAmount = string.Equals(reason, "rate_difference", StringComparison.Ordinal) ? amount + 10 : amount;
        var received = new IntercompanyReceivedSide(amount, net, currency, issued.Date, Math.Round((decimal)rate, 8, MidpointRounding.ToEven), "unpaid", true, groupAmount);

        var verdict = IntercompanyClassifier.Classify(issued, received, AsOf, 1m, 5);

        Assert.Equal(anomaly, verdict.Anomaly);
        Assert.Equal(reason, verdict.Reason);
    }

    [Theory]
    [InlineData(false, 0, "unpaid", "mirror_draft")]
    [InlineData(true, 9, "unpaid", "booking_date_gap")]
    [InlineData(true, 0, "paid", "payment_lag")]
    public void Classify_ReportsTiming(bool booked, int days, string settlement, string reason)
    {
        var issued = Issued();
        var received = new IntercompanyReceivedSide(122m, 100m, "EUR", issued.Date.AddDays(days), 1m, settlement, booked, 122m);

        var verdict = IntercompanyClassifier.Classify(issued, received, AsOf, 1m, 5);

        Assert.Equal("timing", verdict.Anomaly);
        Assert.Equal(reason, verdict.Reason);
    }

    [Theory]
    [InlineData(100, 0, 1, 0, "unpaid", 0)]
    [InlineData(100, 50, 1, 50, "partial", 0)]
    [InlineData(100, 99.5, 1, 100, "paid", 0.5)]
    [InlineData(100, 101, 1, 100, "paid", -1)]
    [InlineData(100, 110, 1, 100, "paid", 0)]
    public void Settle_ClosesWithinTheTolerance(double gross, double paid, double tolerance, double applied, string state, double variance)
    {
        var settlement = IntercompanyPaymentRules.Settle(Math.Round((decimal)gross, 8, MidpointRounding.ToEven), Math.Round((decimal)paid, 8, MidpointRounding.ToEven), Math.Round((decimal)tolerance, 8, MidpointRounding.ToEven));

        Assert.Equal(Math.Round((decimal)applied, 8, MidpointRounding.ToEven), settlement.Applied);
        Assert.Equal(state, settlement.State);
        Assert.Equal(Math.Round((decimal)variance, 8, MidpointRounding.ToEven), settlement.Variance);
    }

    [Fact]
    public void Totals_LeaveOutClosedDifferences()
    {
        IntercompanyReconciliationItem[] rows =
        [
            new() { Status = IntercompanyVocabulary.Matched },
            new() { Status = IntercompanyVocabulary.Unmatched, AnomalyType = IntercompanyVocabulary.AmountAnomaly, DifferenceGroupCurrency = -10m },
            new() { Status = IntercompanyVocabulary.Disputed, AnomalyType = IntercompanyVocabulary.AmountAnomaly, DifferenceGroupCurrency = 5m },
            new() { Status = IntercompanyVocabulary.WrittenOff, AnomalyType = IntercompanyVocabulary.AmountAnomaly, DifferenceGroupCurrency = 7m },
            new() { Status = IntercompanyVocabulary.Adjusted, AnomalyType = IntercompanyVocabulary.TaxAnomaly, DifferenceGroupCurrency = 3m },
        ];

        var totals = IntercompanyReconciliationPresenter.TotalsOf(rows);

        Assert.Equal(5, totals.Items);
        Assert.Equal(1, totals.Matched);
        Assert.Equal(1, totals.Unmatched);
        Assert.Equal(1, totals.Disputed);
        Assert.Equal(1, totals.WrittenOff);
        Assert.Equal(1, totals.Adjusted);
        Assert.Equal("15.0000", totals.DifferenceByAnomaly["amount"]);
        Assert.Equal("0.0000", totals.DifferenceByAnomaly["tax"]);
        Assert.False(totals.DifferenceByAnomaly.ContainsKey("none"));
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("A real reason", null, false)]
    [InlineData("A real reason", 2_000_000_000d, false)]
    [InlineData("no", 1.0, false)]
    [InlineData("A real reason", -5.0, true)]
    public void Adjust_NeedsAReasonAndAnAmount(string? reason, double? amount, bool valid)
    {
        var command = new AdjustIntercompanyItemCommand(Guid.NewGuid()) { Reason = reason, AdjustmentAmount = (decimal?)amount };

        Assert.Equal(valid, new AdjustIntercompanyItemCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Signals_AreDrainedOnce_AfterTheOutermostCommand()
    {
        var signals = new IntercompanyDocumentSignals();
        signals.Enter();
        signals.Enter();
        signals.Add(new IntercompanyDocumentSignal(Guid.NewGuid(), Guid.NewGuid(), IsPayment: false));

        Assert.False(signals.Leave());
        Assert.True(signals.Leave());
        Assert.True(signals.HasPending);
        Assert.Single(signals.Drain());
        Assert.False(signals.HasPending);
    }

    private static IntercompanyIssuedSide Issued() => new(122m, 22m, "EUR", new DateOnly(2026, 3, 10), 1m, "unpaid", 122m);
}
