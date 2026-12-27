// <copyright file="GovernanceCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.UnitTests.Governance;

/// <summary>The recurrence and templates of the compliance calendar.</summary>
public sealed class GovernanceCalendarTests
{
    /// <summary>The next due date is the first whole period after the completion, clamped to the end of the month.</summary>
    /// <param name="due">The current due date.</param>
    /// <param name="recurrence">The recurrence.</param>
    /// <param name="completed">The completion day.</param>
    /// <param name="expected">The next due date.</param>
    [Theory]
    [InlineData("2026-01-31", "monthly", "2026-01-01", "2026-02-28")]
    [InlineData("2026-01-15", "quarterly", "2026-08-01", "2026-10-15")]
    [InlineData("2026-03-01", "semiannual", "2026-09-01", "2027-03-01")]
    [InlineData("2026-03-01", "annual", "2026-02-01", "2027-03-01")]
    public void NextDueDate_SkipsThePeriodsAlreadyGone(string due, string recurrence, string completed, string expected) =>
        Assert.Equal(Day(expected), GovObligationRecurrences.NextDueDate(Day(due), recurrence, Day(completed)));

    /// <summary>A one-off obligation has no next date.</summary>
    [Fact]
    public void NextDueDate_RefusesAOneOff() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => GovObligationRecurrences.NextDueDate(Day("2026-01-01"), GovObligationRecurrences.Once, Day("2026-01-01")));

    /// <summary>Every template is unique and uses supported values.</summary>
    [Fact]
    public void Templates_AreUniqueAndSupported()
    {
        Assert.Equal(27, GovObligationTemplates.All.Count);
        Assert.Equal(27, GovObligationTemplates.All.Select(t => t.Key).Distinct(StringComparer.Ordinal).Count());
        Assert.All(GovObligationTemplates.All, t =>
        {
            Assert.Contains(t.Framework, GovObligationFrameworks.All);
            Assert.Contains(t.Jurisdiction, GovObligationFrameworks.Jurisdictions);
            Assert.Contains(t.Recurrence, GovObligationRecurrences.All);
        });
    }

    private static DateOnly Day(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
