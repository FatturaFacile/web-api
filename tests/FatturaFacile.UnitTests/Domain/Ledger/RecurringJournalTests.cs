// <copyright file="RecurringJournalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class RecurringJournalTests
{
    [Fact]
    public void NewTemplate_IsActiveAndDueOnItsStartDate()
    {
        var template = Template("monthly", new DateOnly(2026, 1, 31), null);

        Assert.Equal((RecurringStatuses.Active, new DateOnly(2026, 1, 31)), (template.Status, template.NextRunDate));
        Assert.Null(template.LastRunDate);
    }

    [Fact]
    public void NewTemplate_RejectsAnUnknownFrequency() =>
        Assert.Throws<ArgumentException>(() => Template("weekly", new DateOnly(2026, 1, 1), null));

    [Fact]
    public void Lines_RoundTripThroughTheJson()
    {
        var account = Guid.NewGuid();
        var json = RecurringJournal.SerializeLines([new RecurringJournalLine(account, "10.0000", "0.0000", "Rent", null, null)]);
        var template = new RecurringJournal("Rent", "Monthly rent", "monthly", new DateOnly(2026, 1, 1), null, reverseNextDay: false, json);

        var line = Assert.Single(template.Lines);

        Assert.Equal((account, "10.0000", "Rent"), (line.AccountId, line.DebitAmount, line.Description));
        Assert.Contains("\"account_id\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void SerializeLines_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => RecurringJournal.SerializeLines(null!));

    [Fact]
    public void AssignTenant_StampsTheOwner()
    {
        var template = Template("monthly", new DateOnly(2026, 1, 1), null);
        var tenant = Guid.NewGuid();

        template.AssignTenant(tenant);

        Assert.Equal(tenant, template.TenantId);
    }

    [Fact]
    public void ChangeStatus_AcceptsAKnownStatusOnly()
    {
        var template = Template("monthly", new DateOnly(2026, 1, 1), null);

        template.ChangeStatus(RecurringStatuses.Paused);

        Assert.Equal(RecurringStatuses.Paused, template.Status);
        Assert.Throws<ArgumentException>(() => template.ChangeStatus("stopped"));
    }

    [Theory]
    [InlineData("monthly", 1, 2026, 2, 28)]
    [InlineData("quarterly", 1, 2026, 4, 30)]
    [InlineData("semiannual", 1, 2026, 7, 31)]
    [InlineData("yearly", 1, 2027, 1, 31)]
    public void Advance_CountsFromTheStartDateSoMonthEndsDoNotDrift(string frequency, int runs, int year, int month, int day)
    {
        var template = Template(frequency, new DateOnly(2026, 1, 31), null);

        template.Advance(new DateOnly(2026, 1, 31), runs);

        Assert.Equal(new DateOnly(year, month, day), template.NextRunDate);
        Assert.Equal(new DateOnly(2026, 1, 31), template.LastRunDate);
        Assert.Equal(RecurringStatuses.Active, template.Status);
    }

    [Fact]
    public void Advance_MovesPastALateRun()
    {
        var template = Template("monthly", new DateOnly(2026, 1, 1), null);

        template.Advance(new DateOnly(2026, 6, 15), runsDone: 1);

        Assert.Equal(new DateOnly(2026, 7, 15), template.NextRunDate);
    }

    [Fact]
    public void Advance_EndsTheTemplateAfterItsEndDate()
    {
        var template = Template("monthly", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

        template.Advance(new DateOnly(2026, 1, 1), runsDone: 1);

        Assert.Equal(RecurringStatuses.Ended, template.Status);
    }

    [Fact]
    public void MonthsBetweenRuns_KnowsTheFrequencies()
    {
        Assert.Equal(new[] { 1, 3, 6, 12 }, RecurringStatuses.Frequencies.Select(RecurringStatuses.MonthsBetweenRuns));
        Assert.Equal(12, RecurringStatuses.MonthsBetweenRuns(null));
    }

    [Fact]
    public void RecurringJournalRun_KeepsItsFields()
    {
        var template = Guid.NewGuid();
        var entry = Guid.NewGuid();
        var run = new RecurringJournalRun(template, new DateOnly(2026, 1, 1), entry);
        var tenant = Guid.NewGuid();

        run.AssignTenant(tenant);

        Assert.Equal((template, new DateOnly(2026, 1, 1), entry, tenant), (run.RecurringJournalId, run.RunDate, run.JournalEntryId, run.TenantId));
    }

    [Fact]
    public void JournalNumberSequence_CountsFromOne()
    {
        var year = Guid.NewGuid();
        var sequence = new JournalNumberSequence(year);
        var tenant = Guid.NewGuid();

        sequence.AssignTenant(tenant);

        Assert.Equal((year, tenant), (sequence.FiscalYearId, sequence.TenantId));
        var numbers = new[] { sequence.Next(), sequence.Next(), sequence.Next() };
        int[] expected = [1, 2, 3];
        Assert.Equal(expected, numbers);
        Assert.Equal(3, sequence.LastNumber);
    }

    [Fact]
    public void Statuses_ListTheirValues()
    {
        Assert.True(JournalStatuses.IsValid(JournalStatuses.Posted));
        Assert.False(JournalStatuses.IsValid("other"));
        Assert.False(JournalStatuses.IsValid(null));
        Assert.True(JournalStatuses.IsLedgerStatus(JournalStatuses.Reversed));
        Assert.False(JournalStatuses.IsLedgerStatus(JournalStatuses.Draft));
        Assert.False(JournalStatuses.IsLedgerStatus(null));
        Assert.Contains(JournalTypes.AccountingTemplateSource, JournalTypes.SystemSources);
        Assert.DoesNotContain(JournalTypes.Closing, JournalTypes.Manual);
    }

    private static RecurringJournal Template(string frequency, DateOnly start, DateOnly? end) =>
        new("Rent", "Monthly rent", frequency, start, end, reverseNextDay: false, "[]");
}
