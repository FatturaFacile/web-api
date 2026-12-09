// <copyright file="JournalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalHandlersTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly Mock<IAcademyErpEventPublisher> _academy = new();
    private readonly Mock<ITenantCalendar> _calendar = new();

    public JournalHandlersTests()
    {
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2026, 3, 31));
    }

    [Fact]
    public async Task CreateJournal_PostsTheJournalAndFindsThePeriodOfTheDate()
    {
        var handler = new CreateJournalCommandHandler(_harness.Manual, _harness.Periods);
        var command = new CreateJournalCommand
        {
            PostingDate = March,
            Description = "Sale",
            Status = JournalStatuses.Posted,
            Lines =
            [
                new JournalLineRequest(_harness.Debit.Id, 100m, null, null, null, null, null, null, null, null, null),
                new JournalLineRequest(_harness.Credit.Id, null, 100m, "Revenue", null, null, null, null, null, null, null),
            ],
        };

        var dto = await handler.Handle(command, CancellationToken.None);

        Assert.Equal((JournalStatuses.Posted, "statutory", "standard", 2), (dto.Status, dto.LedgerType, dto.JournalType, dto.Lines.Count));
        Assert.Equal(_harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3).Id, dto.FiscalPeriodId);
        Assert.Equal("100.0000", dto.TotalAmount);
    }

    [Fact]
    public async Task CreateJournal_KeepsTheGivenPeriodTheBookAndTheSource()
    {
        var handler = new CreateJournalCommandHandler(_harness.Manual, _harness.Periods);
        var period = _harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3);
        var source = Guid.NewGuid();

        var dto = await handler.Handle(
            new CreateJournalCommand
            {
                FiscalPeriodId = period.Id,
                PostingDate = March,
                DocumentDate = March.AddDays(-1),
                Description = "Adjustment",
                LedgerType = JournalTypes.TaxLedger,
                JournalType = JournalTypes.Adjusting,
                SourceDocumentType = "invoice",
                SourceDocumentId = source,
                Status = JournalStatuses.Draft,
                Lines =
                [
                    new JournalLineRequest(_harness.Debit.Id, 5m, null, null, null, null, null, null, null, null, null),
                    new JournalLineRequest(_harness.Credit.Id, null, 5m, null, null, null, null, null, null, null, null),
                ],
            },
            CancellationToken.None);

        Assert.Equal((period.Id, "tax", "adjusting", "invoice", source, JournalStatuses.Draft), (dto.FiscalPeriodId, dto.LedgerType, dto.JournalType, dto.SourceDocumentType, dto.SourceDocumentId, dto.Status));
    }

    [Fact]
    public async Task SubmitApproveAndRejectHandlers_RunTheWorkflow()
    {
        var submitted = await new SubmitJournalCommandHandler(_harness.Manual).Handle(new SubmitJournalCommand((await Draft()).Id), CancellationToken.None);
        Assert.Equal(JournalStatuses.PendingApproval, submitted.Status);
        var rejected = await new RejectJournalCommandHandler(_harness.Manual).Handle(new RejectJournalCommand(submitted.Id) { Reason = "No" }, CancellationToken.None);
        Assert.Equal((JournalStatuses.Rejected, "No"), (rejected.Status, rejected.RejectionReason));
        var second = await new SubmitJournalCommandHandler(_harness.Manual).Handle(new SubmitJournalCommand((await Draft()).Id), CancellationToken.None);
        _harness.Ledger.CurrentUser.SetupGet(u => u.UserId).Returns(Guid.NewGuid());

        var approved = await new ApproveJournalCommandHandler(_harness.Manual).Handle(new ApproveJournalCommand(second.Id), CancellationToken.None);

        Assert.Equal(JournalStatuses.Posted, approved.Status);
        Assert.NotNull(approved.ApprovedBy);
    }

    [Fact]
    public async Task PostJournal_PostsADraft()
    {
        var draft = await Draft();

        var posted = await new PostJournalCommandHandler(_harness.Manual, _academy.Object).Handle(new PostJournalCommand(draft.Id), CancellationToken.None);

        _academy.Verify(a => a.PublishAsync(AcademyErpEvents.JournalPosted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal((JournalStatuses.Posted, 1), (posted.Status, posted.JournalNumber));
    }

    [Fact]
    public async Task ReverseJournal_ReversesAPostedJournal()
    {
        var posted = await _harness.PostAsync(March);

        var dto = await new ReverseJournalCommandHandler(_harness.Posting, _harness.Ledger.ActorService)
            .Handle(new ReverseJournalCommand(posted.Entry.Id) { ReversalDate = March.AddDays(1), Reason = "Wrong" }, CancellationToken.None);

        Assert.Equal((JournalTypes.Reversing, posted.Entry.Id), (dto.JournalType, dto.ReversalJournalEntryId));
    }

    [Fact]
    public async Task GetJournal_ReturnsTheJournalWithItsLinesOrIsNotFound()
    {
        var posted = await _harness.PostAsync(March);
        var handler = new GetJournalQueryHandler(_harness.Entries, _harness.Lines);

        var dto = await handler.Handle(new GetJournalQuery(posted.Entry.Id), CancellationToken.None);

        Assert.Equal((posted.Entry.Id, 2), (dto.Id, dto.Lines.Count));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetJournalQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ValidateJournalBalance_ChecksTheLines()
    {
        var handler = new ValidateJournalBalanceQueryHandler();

        Assert.True(await handler.Handle(new ValidateJournalBalanceQuery([new(5m, 0m, null, null), new(0m, 5m, null, null)]), CancellationToken.None));
        Assert.False(await handler.Handle(new ValidateJournalBalanceQuery([new(5m, 0m, null, null)]), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RecurringHandlers_CreateChangeRunAndShowATemplate()
    {
        var create = new CreateRecurringJournalCommandHandler(_harness.Recurring);
        var created = await create.Handle(
            new CreateRecurringJournalCommand
            {
                Name = "Rent",
                Description = "Monthly rent",
                Frequency = "monthly",
                StartDate = March,
                Lines =
                [
                    new JournalLineRequest(_harness.Debit.Id, 10m, null, null, null, null, null, null, null, null, null),
                    new JournalLineRequest(_harness.Credit.Id, null, 10m, null, null, null, null, null, null, null, null),
                ],
            },
            CancellationToken.None);
        var run = await new RunRecurringJournalCommandHandler(_harness.Recurring, _calendar.Object).Handle(new RunRecurringJournalCommand(created.Id), CancellationToken.None);
        var shown = await new GetRecurringJournalQueryHandler(_harness.RecurringJournals, _harness.Runs).Handle(new GetRecurringJournalQuery(created.Id), CancellationToken.None);
        var paused = await new ChangeRecurringJournalStatusCommandHandler(_harness.Recurring).Handle(new ChangeRecurringJournalStatusCommand(created.Id) { Status = RecurringStatuses.Paused }, CancellationToken.None);

        Assert.Equal((RecurringStatuses.Active, false), (created.Status, created.ReverseNextDay));
        Assert.Equal(JournalStatuses.Posted, run.Status);
        Assert.Equal(1, shown.Runs?.Count);
        Assert.Equal(RecurringStatuses.Paused, paused.Status);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetRecurringJournalQueryHandler(_harness.RecurringJournals, _harness.Runs).Handle(new GetRecurringJournalQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task RunRecurringJournal_UsesTheGivenDateInsteadOfToday()
    {
        var template = await _harness.Recurring.CreateAsync(
            new RecurringJournalDraft(
                "Rent",
                "Rent",
                "monthly",
                new DateOnly(2026, 6, 30),
                EndDate: null,
                ReverseNextDay: false,
                [new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 1m }, new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 1m }]),
            CancellationToken.None);
        var handler = new RunRecurringJournalCommandHandler(_harness.Recurring, _calendar.Object);

        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new RunRecurringJournalCommand(template.Id), CancellationToken.None));
        var dto = await handler.Handle(new RunRecurringJournalCommand(template.Id) { AsOf = new DateOnly(2026, 6, 30) }, CancellationToken.None);

        Assert.Equal("2026-06-30", dto.PostingDate);
    }

    [Fact]
    public async Task RunScheduledJournals_RunsTheRecurringTemplatesAndTheReversals()
    {
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { AutoReverseOn = March }, actor: null, CancellationToken.None);
        var handler = new RunScheduledJournalsCommandHandler(_harness.Recurring, _harness.Reversals, _calendar.Object);

        var today = await handler.Handle(new RunScheduledJournalsCommand(), CancellationToken.None);
        var explicitDate = await handler.Handle(new RunScheduledJournalsCommand { AsOf = new DateOnly(2026, 5, 1) }, CancellationToken.None);

        Assert.Equal(("2026-03-31", 1), (today.AsOf, today.Reversals.Reversed.Count));
        Assert.Equal("2026-05-01", explicitDate.AsOf);
        Assert.Empty(explicitDate.Recurring.Posted);
    }

    private async Task<JournalEntry> Draft() => (await _harness.PostAsync(March, status: JournalStatuses.Draft)).Entry;
}
