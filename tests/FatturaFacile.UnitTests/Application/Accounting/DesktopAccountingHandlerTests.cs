// <copyright file="DesktopAccountingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Application.Features.Accounting.Commands;
using FatturaFacile.Application.Features.Accounting.Queries;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The prima nota commands and queries of the desktop work on the module journal and chart.
/// </summary>
public sealed class DesktopAccountingHandlerTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Unspecified);

    private readonly DesktopStore _store = new();

    private JournalHarness Journals => _store.Posting.Journals;

    private LedgerAccount Debit => Journals.Debit;

    private LedgerAccount Credit => Journals.Credit;

    [Fact]
    public async Task CreateJournalEntry_BooksTheEntryAndSaves()
    {
        var handler = new CreateJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.Accounts, _store.Posting.Ledger.UnitOfWork.Object);

        var created = await handler.Handle(Create(post: true), CancellationToken.None);

        Assert.True(created.IsLocked);
        Assert.Equal("Sale", created.Description);
        Assert.Single(Journals.Entries.Items);
        _store.Posting.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task CreateJournalEntry_RefusesAnUnknownAccount()
    {
        var handler = new CreateJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.Accounts, _store.Posting.Ledger.UnitOfWork.Object);
        var command = Create(post: true) with { Lines = [new JournalLineInput(Guid.NewGuid(), 100m, 0m), new JournalLineInput(Credit.Id, 0m, 100m)] };

        var error = await Assert.ThrowsAsync<JournalValidationException>(() => handler.Handle(command, CancellationToken.None));

        Assert.Contains(JournalViolation.MissingAccount, error.Violations);
        Assert.Empty(Journals.Entries.Items);
    }

    [Fact]
    public Task CreateJournalEntry_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new CreateJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.Accounts, _store.Posting.Ledger.UnitOfWork.Object).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task CreateGeneralLedgerEntry_StoresADraftWithTheGivenNumber()
    {
        var handler = new CreateGeneralLedgerEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object);
        var reference = Guid.NewGuid();
        var command = new CreateGeneralLedgerEntryCommand
        {
            EntryNumber = "PN-77",
            PostingDate = Day,
            DocumentDate = Day.AddDays(-1),
            Description = "Manual",
            ReferenceId = reference,
            Lines =
            [
                new GeneralLedgerLineDto { AccountId = Debit.Id, Debit = 40m },
                new GeneralLedgerLineDto { AccountId = Credit.Id, Credit = 40m, Description = "Credit side" },
            ],
        };

        var created = await handler.Handle(command, CancellationToken.None);

        Assert.False(created.IsLocked);
        Assert.Equal(("PN-77", "manual", reference), (created.EntryNumber, created.SourceDocumentType, created.ReferenceId));
        Assert.Equal(Day.AddDays(-1), created.DocumentDate);
        Assert.Equal(["Manual", "Credit side"], created.Lines.Select(l => l.Description));
        Assert.Equal(JournalStatuses.Draft, Assert.Single(Journals.Entries.Items).Status);
    }

    [Fact]
    public Task CreateGeneralLedgerEntry_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new CreateGeneralLedgerEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task PostAndReverse_GoThroughTheModuleJournal()
    {
        var draft = await CreateHandler().Handle(Create(post: false), CancellationToken.None);
        var post = new PostJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object);
        var reverse = new ReverseJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object);

        var posted = await post.Handle(new PostJournalEntryCommand(draft.Id), CancellationToken.None);
        var reversal = await reverse.Handle(new ReverseJournalEntryCommand(draft.Id, Day.AddDays(2), "typo"), CancellationToken.None);

        Assert.True(posted.IsLocked);
        Assert.Equal(posted.Id, reversal.ReversalOfEntryId);
        Assert.Equal(2, Journals.Entries.Items.Count);
    }

    [Fact]
    public Task PostAndReverse_NullRequest_Throws() =>
        Task.WhenAll(
            Assert.ThrowsAsync<ArgumentNullException>(() => new PostJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object).Handle(null!, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => new ReverseJournalEntryCommandHandler(_store.Journal, _store.Posting.Ledger.UnitOfWork.Object).Handle(null!, CancellationToken.None)));

    [Fact]
    public async Task TrialBalance_SumsTheModuleJournal()
    {
        _ = await CreateHandler().Handle(Create(post: true), CancellationToken.None);
        var handler = new GetTrialBalanceQueryHandler(_store.Journal, _store.Posting.Ledger.Accounts);

        var balance = await handler.Handle(new GetTrialBalanceQuery(Day.AddMonths(-1), Day.AddDays(1), LedgerBook.Statutory), CancellationToken.None);

        Assert.Equal(["1100", "4000"], balance.Rows.Select(r => r.AccountCode));
        Assert.Equal((100m, 100m), (balance.TotalDebit, balance.TotalCredit));
        Assert.True(balance.IsBalanced);
    }

    [Fact]
    public Task TrialBalance_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetTrialBalanceQueryHandler(_store.Journal, _store.Posting.Ledger.Accounts).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task AccountLedger_ListsTheMovementsOfTheAccount()
    {
        _ = await CreateHandler().Handle(Create(post: true), CancellationToken.None);
        var handler = new GetAccountLedgerQueryHandler(_store.Journal, _store.Posting.Ledger.Accounts);

        var ledger = await handler.Handle(new GetAccountLedgerQuery(Debit.Id, Day.AddMonths(-1), Day.AddDays(1), LedgerBook.Statutory), CancellationToken.None);

        Assert.NotNull(ledger);
        Assert.Equal(("1100", 100m), (ledger.Account.Code, ledger.ClosingBalance));
        Assert.Single(ledger.Lines);
    }

    [Fact]
    public async Task AccountLedger_UnknownAccount_ReturnsNull()
    {
        var handler = new GetAccountLedgerQueryHandler(_store.Journal, _store.Posting.Ledger.Accounts);

        Assert.Null(await handler.Handle(new GetAccountLedgerQuery(Guid.NewGuid(), Day, Day, LedgerBook.Statutory), CancellationToken.None));
    }

    [Fact]
    public Task AccountLedger_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetAccountLedgerQueryHandler(_store.Journal, _store.Posting.Ledger.Accounts).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task ChartOfAccounts_ListsTheActiveAccountsByCode()
    {
        var inactive = _store.Posting.Ledger.AddAccount("9999");
        inactive.SetActive(active: false);
        var handler = new GetChartOfAccountsQueryHandler(_store.Posting.Ledger.Accounts);

        var chart = await handler.Handle(new GetChartOfAccountsQuery(), CancellationToken.None);

        Assert.Equal(["1100", "4000"], chart.Select(a => a.Code));
        Assert.All(chart, a => Assert.True(a.IsActive));
        Assert.Equal("1100 - " + Debit.Name, chart[0].DisplayText);
    }

    [Fact]
    public async Task GeneralLedgerEntries_ListTheModuleJournal()
    {
        _ = await CreateHandler().Handle(Create(post: true), CancellationToken.None);
        var handler = new GetGeneralLedgerEntriesQueryHandler(_store.Journal);

        var entries = await handler.Handle(new GetGeneralLedgerEntriesQuery(), CancellationToken.None);

        Assert.Equal(2, Assert.Single(entries).Lines.Count);
    }

    [Fact]
    public async Task Template_PreviewAndPostUseTheModuleChart()
    {
        var template = new TemplateDefinition(
            Guid.NewGuid(),
            "SALE",
            "Sale",
            LedgerBook.Statutory,
            [],
            [new TemplateLineDefinition("1100", "debit", "amount", Description: null), new TemplateLineDefinition("4000", "credit", "amount", Description: null)]);
        var input = new TemplateInput(250m, TaxRate: null, new Dictionary<string, string>(StringComparer.Ordinal));
        var preview = await new PreviewAccountingTemplateQueryHandler(_store.Posting.Ledger.Accounts).Handle(new PreviewAccountingTemplateQuery(template, input), CancellationToken.None);
        var sender = new Mock<ISender>();
        sender
            .Setup(s => s.Send(It.IsAny<CreateJournalEntryCommand>(), It.IsAny<CancellationToken>()))
            .Returns<CreateJournalEntryCommand, CancellationToken>((command, token) => CreateHandler().Handle(command, token));

        var posted = await new PostAccountingTemplateCommandHandler(sender.Object, _store.Posting.Ledger.Accounts)
            .Handle(new PostAccountingTemplateCommand(template, input, Day, Description: null), CancellationToken.None);

        Assert.True(preview.IsBalanced);
        Assert.Equal("Sale", posted.Description);
        Assert.Equal((250m, 250m), (posted.TotalDebit, posted.TotalCredit));
        Assert.Equal("accounting_template", Assert.Single(Journals.Entries.Items).SourceDocumentType);
    }

    [Fact]
    public async Task Template_PostRefusesAnUnbalancedTemplate()
    {
        var template = new TemplateDefinition(Guid.NewGuid(), "ONE", "One sided", LedgerBook.Statutory, [], [new TemplateLineDefinition("1100", "debit", "amount", Description: null)]);
        var handler = new PostAccountingTemplateCommandHandler(new Mock<ISender>().Object, _store.Posting.Ledger.Accounts);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new PostAccountingTemplateCommand(template, new TemplateInput(10m, TaxRate: null, new Dictionary<string, string>(StringComparer.Ordinal)), Day, "x"), CancellationToken.None));
    }

    [Fact]
    public Task Template_NullRequests_Throw() =>
        Task.WhenAll(
            Assert.ThrowsAsync<ArgumentNullException>(() => new PostAccountingTemplateCommandHandler(new Mock<ISender>().Object, _store.Posting.Ledger.Accounts).Handle(null!, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => new PreviewAccountingTemplateQueryHandler(_store.Posting.Ledger.Accounts).Handle(null!, CancellationToken.None)));

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();

    private CreateJournalEntryCommand Create(bool post) =>
        new(Day, " Sale ", LedgerBook.Statutory, [new JournalLineInput(Debit.Id, 100m, 0m), new JournalLineInput(Credit.Id, 0m, 100m)], post);

    private CreateJournalEntryCommandHandler CreateHandler() =>
        new(_store.Journal, _store.Posting.Ledger.Accounts, _store.Posting.Ledger.UnitOfWork.Object);
}
