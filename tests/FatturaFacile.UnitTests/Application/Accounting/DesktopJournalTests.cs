// <copyright file="DesktopJournalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The desktop prima nota on the module journal: manual entries, posting, reversal and the readers of the trial balance.
/// </summary>
public sealed class DesktopJournalTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Unspecified);

    private readonly DesktopStore _store = new();

    private JournalHarness Journals => _store.Posting.Journals;

    [Fact]
    public Task Create_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _store.Journal.CreateAsync(null!, CancellationToken.None));

    [Fact]
    public async Task Create_PostsTheEntryAtOnceAndKeepsTheNumber()
    {
        var created = await _store.Journal.CreateAsync(Request(post: true) with { EntryNumber = "PN-2026-0001", ReferenceId = Guid.NewGuid() }, CancellationToken.None);

        Assert.True(created.IsLocked);
        Assert.True(created.IsPosted);
        Assert.Equal(("PN-2026-0001", LedgerBook.Statutory, "manual"), (created.EntryNumber, created.LedgerType, created.SourceDocumentType));
        Assert.Equal((100m, 100m), (created.TotalDebit, created.TotalCredit));
        Assert.Equal(["1100", "4000"], created.Lines.Select(l => l.AccountCode));
        Assert.Equal(Day.Date, created.PostingDate);
        Assert.Equal(Day.Date, created.DocumentDate);
    }

    [Fact]
    public async Task Create_WithoutNumber_UsesTheJournalNumbering()
    {
        var created = await _store.Journal.CreateAsync(Request(post: true) with { EntryNumber = " " }, CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(created.EntryNumber));
    }

    [Fact]
    public async Task Create_DropsTheLinesWithoutAmountAndFallsBackToTheEntryDescription()
    {
        IReadOnlyList<JournalLineInput> lines =
        [
            new(Journals.Debit.Id, 100m, 0m),
            new(Journals.Credit.Id, 0m, 100m, "Own text"),
            new(Journals.Credit.Id, 0m, 0m),
        ];

        var created = await _store.Journal.CreateAsync(Request(post: true) with { Lines = lines, DocumentDate = Day.AddDays(-3) }, CancellationToken.None);

        Assert.Equal(2, created.Lines.Count);
        Assert.Equal(["Sale", "Own text"], created.Lines.Select(l => l.Description));
        Assert.Equal(Day.AddDays(-3), created.DocumentDate);
    }

    [Fact]
    public async Task Create_AsDraft_LeavesTheEntryUnposted_AndPostAsyncPostsIt()
    {
        var draft = await _store.Journal.CreateAsync(Request(post: false), CancellationToken.None);
        var posted = await _store.Journal.PostAsync(draft.Id, CancellationToken.None);

        Assert.False(draft.IsLocked);
        Assert.True(posted.IsLocked);
        Assert.Equal(draft.Id, posted.Id);
    }

    [Fact]
    public async Task Create_OpensTheFiscalYearOfTheDateWhenNoneExists()
    {
        var created = await _store.Journal.CreateAsync(Request(post: true) with { PostingDate = new DateTime(2027, 2, 10, 0, 0, 0, DateTimeKind.Unspecified) }, CancellationToken.None);

        Assert.True(created.IsLocked);
        Assert.Contains(_store.Posting.Ledger.FiscalYears.Items, y => string.Equals(y.YearCode, "FY2027", StringComparison.Ordinal));
        Assert.Equal(12, _store.Posting.Ledger.FiscalPeriods.Items.Count(p => p.StartDate.Year == 2027));
    }

    [Fact]
    public Task Post_UnknownEntry_Throws() =>
        Assert.ThrowsAsync<KeyNotFoundException>(() => _store.Journal.PostAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public Task Reverse_UnknownEntry_Throws() =>
        Assert.ThrowsAsync<KeyNotFoundException>(() => _store.Journal.ReverseAsync(Guid.NewGuid(), Day, "wrong", CancellationToken.None));

    [Fact]
    public async Task Reverse_BooksTheOppositeEntryAndMarksTheOriginalReversed()
    {
        var original = await _store.Journal.CreateAsync(Request(post: true), CancellationToken.None);

        var reversal = await _store.Journal.ReverseAsync(original.Id, Day.AddDays(1), "mistake", CancellationToken.None);
        var listed = await _store.Journal.ListAsync(CancellationToken.None);

        Assert.Equal(original.Id, reversal.ReversalOfEntryId);
        Assert.True(reversal.IsLocked);
        Assert.Equal(Day.AddDays(1), reversal.PostingDate);
        Assert.Equal((100m, 100m), (reversal.TotalDebit, reversal.TotalCredit));
        Assert.True(listed.Single(e => e.Id == original.Id).IsReversed);
        Assert.False(listed.Single(e => e.Id == reversal.Id).IsReversed);
        Assert.True(listed.Single(e => e.Id == original.Id).IsLocked);
    }

    [Fact]
    public async Task List_OrdersTheLatestFirstAndNamesTheAccounts()
    {
        var first = await _store.Journal.CreateAsync(Request(post: true), CancellationToken.None);
        var second = await _store.Journal.CreateAsync(Request(post: true) with { PostingDate = Day.AddDays(5) }, CancellationToken.None);

        var listed = await _store.Journal.ListAsync(CancellationToken.None);

        Assert.Equal([second.Id, first.Id], listed.Select(e => e.Id));
        Assert.All(listed.SelectMany(e => e.Lines), l => Assert.False(string.IsNullOrEmpty(l.AccountName)));
        Assert.Equal([1, 2], listed[0].Lines.Select(l => l.LineNumber));
    }

    [Fact]
    public async Task Facts_SumThePostedEntriesOfTheBookUpToTheDate()
    {
        _ = await _store.Journal.CreateAsync(Request(post: true), CancellationToken.None);
        _ = await _store.Journal.CreateAsync(Request(post: false), CancellationToken.None);
        _ = await _store.Journal.CreateAsync(Request(post: true) with { Book = LedgerBook.Tax }, CancellationToken.None);
        _ = await _store.Journal.CreateAsync(Request(post: true) with { PostingDate = Day.AddMonths(2) }, CancellationToken.None);

        var facts = _store.Journal.Facts(LedgerBook.Statutory, Day.AddDays(1), costCenterId: null);

        Assert.Equal(2, facts.Count);
        Assert.Equal((100m, 100m), (facts.Sum(f => f.Debit), facts.Sum(f => f.Credit)));
        Assert.Equal(Day.Date, facts[0].PostingDate);
        Assert.Equal(2, _store.Journal.Facts(LedgerBook.Tax, Day, costCenterId: null).Count);
    }

    [Fact]
    public async Task Facts_RestrictToTheCostCenter()
    {
        var costCenter = Guid.NewGuid();
        IReadOnlyList<JournalLineInput> lines = [new(Journals.Debit.Id, 100m, 0m, CostCenterId: costCenter), new(Journals.Credit.Id, 0m, 100m)];
        _ = await _store.Journal.CreateAsync(Request(post: true) with { Lines = lines }, CancellationToken.None);

        var facts = _store.Journal.Facts(LedgerBook.Statutory, Day, costCenter);

        Assert.Equal(Journals.Debit.Id, Assert.Single(facts).AccountId);
    }

    [Fact]
    public async Task Movements_ListTheAccountLinesWithTheLineOrTheEntryDescription()
    {
        IReadOnlyList<JournalLineInput> lines = [new(Journals.Debit.Id, 100m, 0m, "Line text"), new(Journals.Credit.Id, 0m, 100m)];
        var entry = await _store.Journal.CreateAsync(Request(post: true) with { Lines = lines, EntryNumber = "PN-1" }, CancellationToken.None);

        var debit = Assert.Single(_store.Journal.Movements(Journals.Debit.Id, LedgerBook.Statutory, Day));
        var credit = Assert.Single(_store.Journal.Movements(Journals.Credit.Id, LedgerBook.Statutory, Day));

        Assert.Equal((entry.Id, "PN-1", "Line text", 100m, 0m), (debit.JournalEntryId, debit.EntryNumber, debit.Description, debit.Debit, debit.Credit));
        Assert.Equal(("Sale", 0m, 100m), (credit.Description, credit.Debit, credit.Credit));
        Assert.Empty(_store.Journal.Movements(Journals.Debit.Id, LedgerBook.Ifrs, Day));
        Assert.Empty(_store.Journal.Movements(Journals.Debit.Id, LedgerBook.Statutory, Day.AddDays(-1)));
    }

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();

    private DesktopJournalRequest Request(bool post) =>
        new(
            Day,
            "Sale",
            LedgerBook.Statutory,
            [new JournalLineInput(Journals.Debit.Id, 100m, 0m), new JournalLineInput(Journals.Credit.Id, 0m, 100m)],
            post,
            "manual");
}
