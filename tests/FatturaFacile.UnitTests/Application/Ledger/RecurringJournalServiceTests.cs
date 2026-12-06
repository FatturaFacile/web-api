// <copyright file="RecurringJournalServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RecurringJournalServiceTests
{
    private static readonly DateOnly January = new(2026, 1, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task CreateAsync_NullDraft_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Recurring.CreateAsync(null!, CancellationToken.None));

    [Fact]
    public async Task CreateAsync_StoresTheTemplateWithItsLines()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);

        Assert.Single(_harness.RecurringJournals.Added);
        Assert.Equal(("Rent", "monthly", January, RecurringStatuses.Active), (template.Name, template.Frequency, template.NextRunDate, template.Status));
        Assert.Equal(new[] { "100.0000", "0.0000" }, template.Lines.Select(l => l.DebitAmount));
    }

    [Fact]
    public async Task CreateAsync_UnbalancedLinesAreRefused()
    {
        var draft = Draft() with { Lines = [new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 10m }] };

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Recurring.CreateAsync(draft, CancellationToken.None));
        Assert.Empty(_harness.RecurringJournals.Items);
    }

    [Fact]
    public async Task ChangeStatusAsync_PausesAndResumesATemplate()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);

        var paused = await _harness.Recurring.ChangeStatusAsync(template.Id, RecurringStatuses.Paused, CancellationToken.None);

        Assert.Equal(RecurringStatuses.Paused, paused.Status);
    }

    [Fact]
    public async Task ChangeStatusAsync_AnEndedTemplateCannotChangeAndAnUnknownOneIsNotFound()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);
        template.ChangeStatus(RecurringStatuses.Ended);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => _harness.Recurring.ChangeStatusAsync(template.Id, RecurringStatuses.Active, CancellationToken.None));

        Assert.Equal(JournalErrors.RecurringEnded, conflict.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Recurring.ChangeStatusAsync(Guid.NewGuid(), RecurringStatuses.Active, CancellationToken.None));
    }

    [Fact]
    public async Task RunNextAsync_PostsTheRunAndMovesTheTemplateToItsNextDate()
    {
        var template = await _harness.Recurring.CreateAsync(Draft() with { ReverseNextDay = true }, CancellationToken.None);

        var run = await _harness.Recurring.RunNextAsync(template.Id, January, CancellationToken.None);

        Assert.Equal((JournalTypes.Recurring, JournalTypes.RecurringJournalSource, template.Id, January.AddDays(1)), (run.Entry.JournalType, run.Entry.SourceDocumentType, run.Entry.RecurringJournalId, run.Entry.AutoReverseOn));
        Assert.Equal("Monthly rent (2026-01-31)", run.Entry.Description);
        Assert.Equal((new DateOnly(2026, 2, 28), January), (template.NextRunDate, template.LastRunDate));
        Assert.Equal(run.Entry.Id, Assert.Single(_harness.Runs.Items).JournalEntryId);
    }

    [Fact]
    public async Task RunNextAsync_ARunAlreadyRecordedIsNotPostedTwice()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);
        var first = await _harness.Recurring.RunNextAsync(template.Id, January, CancellationToken.None);
        _harness.Runs.Items.Clear();
        _harness.Runs.Items.Add(new RecurringJournalRun(template.Id, new DateOnly(2026, 2, 28), first.Entry.Id));

        var again = await _harness.Recurring.RunNextAsync(template.Id, new DateOnly(2026, 2, 28), CancellationToken.None);

        Assert.Same(first.Entry, again.Entry);
        Assert.Single(_harness.Entries.Items);
    }

    [Fact]
    public async Task RunNextAsync_ARecordedRunWithoutItsJournalIsReportedMissing()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);
        _harness.Runs.Items.Add(new RecurringJournalRun(template.Id, January, Guid.NewGuid()));

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Recurring.RunNextAsync(template.Id, January, CancellationToken.None));

        Assert.Equal(JournalErrors.JournalNotFound, error.Code);
    }

    [Fact]
    public async Task RunNextAsync_RefusesAPausedTemplateAnUnduePostingAndAnUnknownTemplate()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);
        var notDue = await Assert.ThrowsAsync<ConflictException>(() => _harness.Recurring.RunNextAsync(template.Id, January.AddDays(-1), CancellationToken.None));
        Assert.Equal(JournalErrors.RecurringNotDue, notDue.Code);
        template.ChangeStatus(RecurringStatuses.Paused);

        var paused = await Assert.ThrowsAsync<ConflictException>(() => _harness.Recurring.RunNextAsync(template.Id, January, CancellationToken.None));

        Assert.Equal(JournalErrors.RecurringNotActive, paused.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Recurring.RunNextAsync(Guid.NewGuid(), January, CancellationToken.None));
    }

    [Fact]
    public async Task RunDueAsync_CatchesUpEveryDueRun()
    {
        var template = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);

        var result = await _harness.Recurring.RunDueAsync(new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Equal(3, result.Posted.Count);
        Assert.Empty(result.Failed);
        Assert.Equal(new DateOnly(2026, 4, 30), template.NextRunDate);
        Assert.Equal(3, _harness.Runs.Items.Count);
    }

    [Fact]
    public async Task RunDueAsync_ReportsTheTemplatesThatCannotBePostedAndKeepsWhatWasPosted()
    {
        var broken = await _harness.Recurring.CreateAsync(Draft() with { Name = "Broken", StartDate = new DateOnly(2030, 1, 1) }, CancellationToken.None);
        var good = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);

        var result = await _harness.Recurring.RunDueAsync(new DateOnly(2030, 1, 1), CancellationToken.None);

        Assert.Contains(result.Failed, f => f.RecurringJournalId == broken.Id);
        Assert.Contains(result.Failed, f => f.RecurringJournalId == good.Id);
        Assert.Equal(12, result.Posted.Count);
    }

    [Fact]
    public async Task RunDueAsync_NothingDueDoesNothing()
    {
        _ = await _harness.Recurring.CreateAsync(Draft(), CancellationToken.None);

        var result = await _harness.Recurring.RunDueAsync(January.AddDays(-5), CancellationToken.None);

        Assert.Empty(result.Posted);
        Assert.Empty(result.Failed);
    }

    private RecurringJournalDraft Draft() =>
        new(
            "Rent",
            "Monthly rent",
            "monthly",
            January,
            EndDate: null,
            ReverseNextDay: false,
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 100m },
            ]);
}
