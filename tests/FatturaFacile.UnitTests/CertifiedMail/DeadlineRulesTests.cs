// <copyright file="DeadlineRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.UnitTests.CertifiedMail;

/// <summary>
/// Tests of the terms, the holidays, the traffic light and the receipt codes.
/// </summary>
public sealed class DeadlineRulesTests
{
    /// <summary>A term ending on a weekend or a holiday moves to the next working day.</summary>
    [Fact]
    public void Compute_RollsForwardToAWorkingDay()
    {
        var italy = DeadlineCalculator.Compute(new DateOnly(2026, 4, 15), 10, CertifiedMailVocabulary.Days, "IT");
        var months = DeadlineCalculator.Compute(new DateOnly(2026, 1, 31), 1, CertifiedMailVocabulary.Months, "CH");

        Assert.Equal(new DateOnly(2026, 4, 27), italy.DueDate);
        Assert.True(italy.CalendarAdjusted);
        Assert.Equal(new DateOnly(2026, 2, 28), months.RawDueDate);
        Assert.Equal(new DateOnly(2026, 3, 2), months.DueDate);
        Assert.Equal(new DateOnly(2026, 3, 2), DeadlineCalculator.Immediate(new DateOnly(2026, 3, 2)).DueDate);
    }

    /// <summary>The holidays differ by jurisdiction.</summary>
    [Fact]
    public void Holidays_DependOnTheJurisdiction()
    {
        Assert.False(HolidayCalendar.IsWorkingDay("CH", new DateOnly(2026, 8, 3).AddDays(-2)));
        Assert.False(HolidayCalendar.IsWorkingDay("IT", new DateOnly(2026, 6, 2)));
        Assert.True(HolidayCalendar.IsWorkingDay("CH", new DateOnly(2026, 6, 2)));
    }

    /// <summary>The level follows the days left.</summary>
    /// <param name="days">Days from today.</param>
    /// <param name="immediate">Immediate effect.</param>
    /// <param name="resolved">Resolved.</param>
    /// <param name="expected">The level.</param>
    [Theory]
    [InlineData(-1, false, false, "expired_black")]
    [InlineData(-1, true, false, "critical_red")]
    [InlineData(5, false, false, "critical_red")]
    [InlineData(15, false, false, "warning_amber")]
    [InlineData(16, false, false, "normal_green")]
    [InlineData(-1, false, true, "critical_red")]
    public void Classify_ReturnsTheLevel(int days, bool immediate, bool resolved, string expected)
    {
        var now = new DateTime(2026, 5, 10, 8, 0, 0, DateTimeKind.Utc);

        Assert.Equal(expected, UrgencyLevels.Classify(now, now.AddDays(days), immediate, resolved));
    }

    /// <summary>Daticert types map to receipt codes with their stage.</summary>
    [Fact]
    public void ReceiptTypes_MapDaticert()
    {
        Assert.Equal(ReceiptTypes.Acceptance, ReceiptTypes.FromDaticert("accettazione"));
        Assert.Equal(ReceiptTypes.NotDelivered, ReceiptTypes.FromDaticert("errore-consegna"));
        Assert.Null(ReceiptTypes.FromDaticert("posta-certificata"));
        Assert.Equal(1, ReceiptTypes.Stage(ReceiptTypes.Acceptance));
        Assert.Equal(3, ReceiptTypes.Stage(ReceiptTypes.DeliveryFailure));
        Assert.Equal(2, ReceiptTypes.Stage(ReceiptTypes.ReadReceipt));
        Assert.False(ReceiptTypes.IsKnown("other"));
    }
}
