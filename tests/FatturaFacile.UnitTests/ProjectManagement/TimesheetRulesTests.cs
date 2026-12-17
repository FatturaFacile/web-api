// <copyright file="TimesheetRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>ISO weeks, row identities and the format rules of timesheets.</summary>
public sealed class TimesheetRulesTests
{
    /// <summary>Weeks are read, written and compared.</summary>
    [Fact]
    public void IsoWeek_ReadsAndWrites()
    {
        var week = IsoWeek.Parse("2026-W01");

        Assert.Equal(new DateOnly(2025, 12, 29), week.Start);
        Assert.Equal(new DateOnly(2026, 1, 4), week.End);
        Assert.Equal("2026-W01", week.ToString());
        Assert.Equal("2025-W52", week.Previous().ToString());
        Assert.Equal(week, IsoWeek.From(new DateOnly(2026, 1, 4)));
        Assert.Equal(7, week.Dates().Count);
        Assert.True(week.Contains(week.End));
        Assert.False(week.Contains(week.End.AddDays(1)));
    }

    /// <summary>Texts that name no week are refused.</summary>
    /// <param name="value">The text.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("2026-12")]
    [InlineData("2026-X12")]
    [InlineData("abcd-W12")]
    [InlineData("2026-Wxx")]
    [InlineData("2026-W00")]
    [InlineData("2027-W53")]
    [InlineData("1800-W01")]
    public void IsoWeek_RefusesOtherTexts(string? value)
    {
        Assert.False(IsoWeek.TryParse(value, out _));
        _ = Assert.Throws<FormatException>(() => IsoWeek.Parse(value));
    }

    /// <summary>Only drafts and returned sheets change.</summary>
    [Fact]
    public void Status_TellsWhatIsEditable()
    {
        Assert.True(PrjTimesheetVocabulary.IsEditable("Draft"));
        Assert.True(PrjTimesheetVocabulary.IsEditable("rejected"));
        Assert.False(PrjTimesheetVocabulary.IsEditable("Submitted"));
    }

    /// <summary>Requests name the faulty fields.</summary>
    [Fact]
    public void Rules_NameTheFaultyFields()
    {
        var failures = new List<ValidationFailure>();
        var id = Guid.NewGuid();
        var cell = new MatrixCellInput { Date = "today", Hours = new Optional<decimal?>(25m) };

        TimesheetRules.Matrix(failures, new SaveMatrixCommand { Rows = [new MatrixRowInput { Cells = [cell] }] });
        TimesheetRules.Range(failures, "x", "y");
        TimesheetRules.Range(failures, "2026-01-02", "2026-01-01");
        TimesheetRules.Selection(failures, "period_ids", [id, id], 5);
        TimesheetRules.RejectionReason(failures, new Optional<string?>("no"));
        TimesheetRules.OptionalDate(failures, "up_to", value: null);

        var fields = failures.Select(f => f.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Superset(
            new HashSet<string>(StringComparer.Ordinal) { "week_iso", "rows", "rows.0.project_id", "rows.0.is_billable", "rows.0.cells", "rows.0.cells.today.hours", "from", "to", "period_ids", "reason" },
            fields);
    }
}
