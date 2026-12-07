// <copyright file="ScheduledReversalServiceAccrualTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ScheduledReversalServiceAccrualTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task ProcessDueAsync_TheReversalOfAnAccrualEntryMarksTheAccrualReversed()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft() with { CutoffDate = new DateOnly(2026, 11, 30) }, CancellationToken.None);

        var result = await _harness.Journals.Reversals.ProcessDueAsync(new DateOnly(2026, 12, 1), CancellationToken.None);

        var reversalId = Assert.Single(result.Reversed);
        Assert.Empty(result.Failed);
        Assert.Equal((reversalId, AccrualItemStatuses.Reversed), (created.Accrual.ReversalJournalEntryId, created.Accrual.Status));
        Assert.Equal(JournalStatuses.Reversed, created.Entry.Status);
    }

    [Fact]
    public async Task ProcessDueAsync_AnAccrualEntryWhoseAccrualIsGoneIsStillReversed()
    {
        var request = _harness.Journals.Request(March) with
        {
            AutoReverseOn = new DateOnly(2026, 4, 1),
            SourceDocumentType = JournalTypes.AccrualSource,
            SourceDocumentId = Guid.NewGuid(),
        };
        var posted = await _harness.Journals.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        var result = await _harness.Journals.Reversals.ProcessDueAsync(new DateOnly(2026, 4, 1), CancellationToken.None);

        Assert.Single(result.Reversed);
        Assert.Equal(JournalStatuses.Reversed, posted.Entry.Status);
    }

    [Fact]
    public async Task ProcessDueAsync_AnAccrualEntryWithoutASourceDocumentIsStillReversed()
    {
        var request = _harness.Journals.Request(March) with
        {
            AutoReverseOn = new DateOnly(2026, 4, 1),
            SourceDocumentType = JournalTypes.AccrualSource,
        };
        _ = await _harness.Journals.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        var result = await _harness.Journals.Reversals.ProcessDueAsync(new DateOnly(2026, 4, 1), CancellationToken.None);

        Assert.Single(result.Reversed);
    }

    [Fact]
    public async Task ProcessDueAsync_AnotherSourceDocumentTypeLeavesTheAccrualsAlone()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft() with { CutoffDate = new DateOnly(2026, 11, 30) }, CancellationToken.None);
        var request = _harness.Journals.Request(March) with
        {
            AutoReverseOn = new DateOnly(2026, 4, 1),
            SourceDocumentType = "sales_invoice",
            SourceDocumentId = created.Accrual.Id,
        };
        _ = await _harness.Journals.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        _ = await _harness.Journals.Reversals.ProcessDueAsync(new DateOnly(2026, 4, 1), CancellationToken.None);

        Assert.Null(created.Accrual.ReversalJournalEntryId);
        Assert.Equal(AccrualItemStatuses.Posted, created.Accrual.Status);
    }
}
