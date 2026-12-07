// <copyright file="AuditTrailReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AuditTrailReaderTests
{
    private static readonly DateOnly First = new(2026, 3, 10);
    private static readonly DateOnly Last = new(2026, 3, 11);

    private readonly ReportHarness _harness = new();
    private readonly Guid _author = Guid.NewGuid();
    private readonly Guid _approver = Guid.NewGuid();

    [Fact]
    public async Task RowsAsync_ListsTheEventsOfTheWindowOldestFirstAndDropsTheOthers()
    {
        var a = Entry("Journal A", 100m);
        a.StampCreated(Utc(9, 23, 59, 59), _author);
        a.Submit(Utc(10, 8, 0, 0), _author);
        a.Approve(Utc(10, 9, 0, 0), _approver);
        a.Post(Utc(11, 23, 59, 59), _approver);
        var b = Entry("Journal B", 5m);
        b.StampCreated(Utc(12, 0, 0, 0), _author);
        var c = Entry("Journal C", 7m);
        c.StampCreated(Utc(10, 10, 0, 0), _author);
        c.Reject(Utc(11, 10, 0, 0), _approver, "No support");

        var rows = await _harness.Audit.RowsAsync(First, Last, CancellationToken.None);

        Assert.Equal(
            [AuditTrailEvents.Submitted, AuditTrailEvents.Approved, AuditTrailEvents.Created, AuditTrailEvents.Rejected, AuditTrailEvents.Posted],
            rows.Select(r => r.Event));
        Assert.Equal([_author, _approver, _author, _approver, _approver], rows.Select(r => r.UserId));
        Assert.Equal("2026-03-10T08:00:00+00:00", rows[0].OccurredAt);
        Assert.Equal((a.Id, a.EntryNumber, JournalTypes.Standard, JournalStatuses.Posted), (rows[0].JournalEntryId, rows[0].EntryNumber, rows[0].JournalType, rows[0].Status));
        Assert.Null(rows[0].JournalNumber);
        Assert.Equal(("Journal A", "100.0000"), (rows[0].Description, rows[0].Amount));
        Assert.Equal(JournalStatuses.Rejected, rows[3].Status);
    }

    [Fact]
    public async Task RowsAsync_ListsPostingAndReversalInTheOrderOfALifeAndTiesByEntryNumber()
    {
        _harness.Ledger.Now = Utc(10, 12, 0, 0);
        var reversed = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 1m)], status: JournalStatuses.Reversed);
        var posted = _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: 2m)]);

        var rows = await _harness.Audit.RowsAsync(First, Last, CancellationToken.None);

        Assert.Equal([reversed.Id, reversed.Id, posted.Id], rows.Select(r => r.JournalEntryId));
        Assert.Equal([AuditTrailEvents.Posted, AuditTrailEvents.Reversed, AuditTrailEvents.Posted], rows.Select(r => r.Event));
    }

    [Fact]
    public async Task RowsAsync_IncludesBothDaysAndNothingBeforeOrAfter()
    {
        var before = Entry("Before", 1m);
        before.StampCreated(Utc(9, 23, 59, 59), _author);
        var start = Entry("Start", 1m);
        start.StampCreated(Utc(10, 0, 0, 0), _author);
        var end = Entry("End", 1m);
        end.StampCreated(Utc(11, 23, 59, 59), _author);
        var after = Entry("After", 1m);
        after.StampCreated(Utc(12, 0, 0, 0), _author);

        var rows = await _harness.Audit.RowsAsync(First, Last, CancellationToken.None);

        Assert.Equal(["Start", "End"], rows.Select(r => r.Description));
    }

    [Fact]
    public async Task RowsAsync_WithoutJournalsIsEmpty() =>
        Assert.Empty(await _harness.Audit.RowsAsync(First, Last, CancellationToken.None));

    private static DateTime Utc(int day, int hour, int minute, int second) =>
        new(2026, 3, day, hour, minute, second, DateTimeKind.Utc);

    private JournalEntry Entry(string description, decimal amount) =>
        _harness.AddEntry(new DateOnly(2026, 3, 10), [new Leg(_harness.Cash, Debit: amount)], status: JournalStatuses.Draft, description: description);
}
