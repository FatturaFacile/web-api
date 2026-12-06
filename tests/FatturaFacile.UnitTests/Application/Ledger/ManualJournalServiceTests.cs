// <copyright file="ManualJournalServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ManualJournalServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task CreateAsync_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Manual.CreateAsync(null!, CancellationToken.None));

    [Fact]
    public async Task CreateAsync_PostsTheJournalWithAGeneratedEntryNumber()
    {
        var posted = await _harness.Manual.CreateAsync(new ManualJournalRequest(_harness.Request(March), []), CancellationToken.None);

        Assert.Equal(JournalStatuses.Posted, posted.Entry.Status);
        Assert.StartsWith("JE-", posted.Entry.EntryNumber, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CreateAsync_WritesTheOtherBooksAndAnswersTheOwnOne()
    {
        var request = new ManualJournalRequest(_harness.Request(March) with { EntryNumber = "MAN-1" }, ["tax", "statutory", "tax"]);

        var posted = await _harness.Manual.CreateAsync(request, CancellationToken.None);

        Assert.Equal(JournalTypes.StatutoryLedger, posted.Entry.LedgerType);
        Assert.Equal(2, _harness.Entries.Items.Count);
        var sibling = _harness.Entries.Items.Single(e => string.Equals(e.LedgerType, JournalTypes.TaxLedger, StringComparison.Ordinal));
        Assert.StartsWith("MAN-1-L", sibling.EntryNumber, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CreateAsync_WhenTheTenantRequiresApproval_WaitsForASecondPerson()
    {
        RequireApproval(threshold: null);

        var posted = await _harness.Manual.CreateAsync(new ManualJournalRequest(_harness.Request(March), []), CancellationToken.None);

        Assert.Equal((JournalStatuses.PendingApproval, _harness.Ledger.UserId), (posted.Entry.Status, posted.Entry.SubmittedBy));
        Assert.Null(posted.Entry.JournalNumber);
        Assert.Equal(_harness.Ledger.Now, posted.Entry.SubmittedAt);
    }

    [Fact]
    public async Task CreateAsync_BelowTheApprovalThreshold_PostsAtOnce()
    {
        RequireApproval(threshold: 500m);

        var posted = await _harness.Manual.CreateAsync(new ManualJournalRequest(_harness.Request(March, 100m), []), CancellationToken.None);

        Assert.Equal(JournalStatuses.Posted, posted.Entry.Status);
    }

    [Fact]
    public async Task CreateAsync_ADraftNeverNeedsApproval()
    {
        RequireApproval(threshold: null);

        var posted = await _harness.Manual.CreateAsync(new ManualJournalRequest(_harness.Request(March, status: JournalStatuses.Draft), []), CancellationToken.None);

        Assert.Equal(JournalStatuses.Draft, posted.Entry.Status);
    }

    [Fact]
    public async Task CreateAsync_FillsTheDefaultCostCenterOfTheAccount()
    {
        var costCenter = Guid.NewGuid();
        _harness.Debit.SetDefaultCostCenter(costCenter);

        var posted = await _harness.Manual.CreateAsync(new ManualJournalRequest(_harness.Request(March), []), CancellationToken.None);

        Assert.Equal(costCenter, posted.Lines[0].CostCenterId);
        Assert.Null(posted.Lines[1].CostCenterId);
    }

    [Fact]
    public async Task AssertManualLinesAsync_ReportsEveryBrokenRuleUnderItsLine()
    {
        var inactive = _harness.Ledger.AddAccount("9000");
        inactive.SetActive(active: false);
        var group = _harness.Ledger.AddAccount("9100");
        group.SetPostable(postable: false);
        var automatic = _harness.Ledger.AddAccount("9200");
        automatic.SetAllowsManualPosting(allowed: false);
        var costed = _harness.Ledger.AddAccount("9300");
        costed.SetCostCenterMandatory(mandatory: true);
        var euroOnly = _harness.Ledger.AddAccount("9400");
        euroOnly.SetAllowedCurrencies(["CHF"]);
        JournalPostingLine[] lines =
        [
            new() { AccountId = inactive.Id },
            new() { AccountId = group.Id },
            new() { AccountId = automatic.Id },
            new() { AccountId = costed.Id },
            new() { AccountId = euroOnly.Id },
            new() { AccountId = Guid.NewGuid() },
        ];

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Manual.AssertManualLinesAsync(lines, currency: "EUR", CancellationToken.None));

        Assert.Equal(
            new[] { "lines.0.account_id", "lines.1.account_id", "lines.2.account_id", "lines.3.cost_center_id", "lines.4.account_id", "lines.5.account_id" },
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AssertManualLinesAsync_AcceptsAnAllowedCurrencyAndNullLinesThrow()
    {
        var swiss = _harness.Ledger.AddAccount("9500");
        swiss.SetAllowedCurrencies(["CHF"]);

        await _harness.Manual.AssertManualLinesAsync([new JournalPostingLine { AccountId = swiss.Id }], currency: "CHF", CancellationToken.None);

        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Manual.AssertManualLinesAsync(null!, currency: null, CancellationToken.None));
    }

    [Fact]
    public async Task SubmitAsync_SendsADraftToApproval()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);

        var submitted = await _harness.Manual.SubmitAsync(draft.Entry.Id, CancellationToken.None);

        Assert.Equal((JournalStatuses.PendingApproval, _harness.Ledger.UserId), (submitted.Entry.Status, submitted.Entry.SubmittedBy));
        Assert.Equal(2, submitted.Lines.Count);
    }

    [Fact]
    public async Task SubmitAsync_RefusesAJournalThatIsNotADraftOrDoesNotExist()
    {
        var posted = await _harness.PostAsync(March);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => _harness.Manual.SubmitAsync(posted.Entry.Id, CancellationToken.None));

        Assert.Equal(JournalErrors.SubmitOnlyDraft, conflict.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Manual.SubmitAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task ApproveAsync_AnotherPersonApprovesAndPostsTheJournal()
    {
        var waiting = await WaitingAsync();
        _harness.Ledger.CurrentUser.SetupGet(u => u.UserId).Returns(Guid.NewGuid());

        var approved = await _harness.Manual.ApproveAsync(waiting.Id, CancellationToken.None);

        Assert.Equal((JournalStatuses.Posted, 1), (approved.Entry.Status, approved.Entry.JournalNumber));
        Assert.NotNull(approved.Entry.ApprovedBy);
        Assert.NotEqual(_harness.Ledger.UserId, approved.Entry.ApprovedBy);
    }

    [Fact]
    public async Task ApproveAsync_TheSubmitterCannotApproveHisOwnJournal()
    {
        var waiting = await WaitingAsync();

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Manual.ApproveAsync(waiting.Id, CancellationToken.None));

        Assert.Equal(JournalErrors.FourEyes, error.Code);
    }

    [Fact]
    public async Task ApproveAsync_RefusesAJournalThatDoesNotWaitAndAnUnknownOne()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => _harness.Manual.ApproveAsync(draft.Entry.Id, CancellationToken.None));

        Assert.Equal(JournalErrors.ApproveOnlyPending, conflict.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Manual.ApproveAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task RejectAsync_KeepsTheJournalAsRejectedWithItsReason()
    {
        var waiting = await WaitingAsync();

        var rejected = await _harness.Manual.RejectAsync(waiting.Id, "Wrong period", CancellationToken.None);

        Assert.Equal((JournalStatuses.Rejected, "Wrong period"), (rejected.Entry.Status, rejected.Entry.RejectionReason));
    }

    [Fact]
    public async Task RejectAsync_RefusesAJournalThatDoesNotWaitAndAnUnknownOne()
    {
        var posted = await _harness.PostAsync(March);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => _harness.Manual.RejectAsync(posted.Entry.Id, "No", CancellationToken.None));

        Assert.Equal(JournalErrors.RejectOnlyPending, conflict.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Manual.RejectAsync(Guid.NewGuid(), "No", CancellationToken.None));
    }

    [Fact]
    public async Task PostDraftAsync_PostsADraftWhenNoApprovalIsRequired()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);

        var posted = await _harness.Manual.PostDraftAsync(draft.Entry.Id, CancellationToken.None);

        Assert.Equal(JournalStatuses.Posted, posted.Entry.Status);
    }

    [Fact]
    public async Task PostDraftAsync_APendingJournalAndADraftThatNeedsApprovalAreRefused()
    {
        var waiting = await WaitingAsync();
        var pending = await Assert.ThrowsAsync<ConflictException>(() => _harness.Manual.PostDraftAsync(waiting.Id, CancellationToken.None));
        Assert.Equal(JournalErrors.NeedsSecondApproval, pending.Code);
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        RequireApproval(threshold: null);

        var needs = await Assert.ThrowsAsync<ConflictException>(() => _harness.Manual.PostDraftAsync(draft.Entry.Id, CancellationToken.None));

        Assert.Equal(JournalErrors.NeedsSecondApproval, needs.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Manual.PostDraftAsync(Guid.NewGuid(), CancellationToken.None));
    }

    private void RequireApproval(decimal? threshold)
    {
        var setting = new LedgerSetting();
        setting.SetApprovalRequired(required: true);
        setting.SetApprovalThreshold(threshold);
        _harness.Ledger.LedgerSettings.Items.Add(setting);
    }

    private async Task<JournalEntry> WaitingAsync()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        return (await _harness.Manual.SubmitAsync(draft.Entry.Id, CancellationToken.None)).Entry;
    }
}
