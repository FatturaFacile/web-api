// <copyright file="CommissionStatementHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class CommissionStatementHandlersTests
{
    private static readonly DateOnly Day = new(2026, 1, 15);

    private readonly CommissionsHarness _kit = new();

    [Fact]
    public async Task Create_GathersTheAccruedCommissionsOfTheRepresentativeForThePeriod()
    {
        var rita = _kit.AddRepresentative();
        var other = _kit.AddRepresentative();
        var first = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 1000m, rita.Id, number: "INV-1"), 1000m, 10m);
        var second = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 333.33m, rita.Id, number: "INV-2"), 333.33m, 3.33m);
        var outside = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day.AddMonths(-2), 500m, rita.Id, number: "INV-3"));
        var foreign = _kit.AddCommission(other.Id, _kit.AddInvoice(Day, 700m, other.Id, number: "INV-4"));
        var held = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 90m, rita.Id, number: "INV-5"), statement: Guid.NewGuid());

        var dto = await CreateHandler().Handle(Create(rita.Id), CancellationToken.None);

        var statement = Assert.Single(_kit.Statements.Added);
        Assert.Equal((rita.Id, "EUR", 1333.33m, 111.10m, SalesCommissionStatement.StatusDraft, _kit.TenantId), (statement.SalesRepresentativeId, statement.Currency, statement.TotalBase, statement.TotalCommission, statement.Status, statement.TenantId));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)), (statement.PeriodStart, statement.PeriodEnd));
        Assert.Equal(statement.Id, first.CommissionStatementId);
        Assert.Equal(statement.Id, second.CommissionStatementId);
        Assert.Null(outside.CommissionStatementId);
        Assert.Null(foreign.CommissionStatementId);
        Assert.NotEqual(statement.Id, held.CommissionStatementId);
        Assert.Equal(2, dto.Commissions!.Count);
        Assert.Equal(statement.Id, dto.Id);
    }

    [Fact]
    public async Task Create_WithoutAccruedCommissions_IsRefused()
    {
        var rita = _kit.AddRepresentative();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateHandler().Handle(Create(rita.Id), CancellationToken.None));

        Assert.Equal(CreateCommissionStatementCommandHandler.EmptyCode, error.Code);
        Assert.Empty(_kit.Statements.Added);
    }

    [Fact]
    public async Task Create_WithoutARepresentative_IsNotFound_LikeFindOrFailOfNull()
    {
        var command = Create(Guid.NewGuid()) with { SalesRepresentativeId = default };

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(Create(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Create_NeedsACommissionManager()
    {
        var kit = new CommissionsHarness("sales_agent");

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler(kit).Handle(Create(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Approve_ApprovesTheStatementAndItsCommissions_AndPostsIt()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id);
        var commission = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 1000m, rita.Id), statement: statement.Id);
        var entry = Guid.NewGuid();
        _kit.Poster.Setup(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(CommissionPostingResult.Booked(entry));
        var expense = Guid.NewGuid();
        var payable = Guid.NewGuid();
        _ = _kit.AddSettings(expense, payable);

        var dto = await ApproveHandler().Handle(new ApproveCommissionStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal((SalesCommissionStatement.StatusApproved, _kit.UserId, _kit.Now, SalesCommissionStatement.LedgerPosted, entry), (statement.Status, statement.ApprovedBy, statement.ApprovedAt, statement.LedgerStatus, statement.JournalEntryId));
        Assert.Equal(SalesCommission.StatusApproved, commission.Status);
        Assert.Equal((statement.Id, "approved", "posted"), (dto.Id, dto.Status, dto.LedgerStatus));
        _kit.Poster.Verify(
            p => p.PostAsync(
                It.Is<CommissionJournalRequest>(r => IsExpectedApprovalRequest(r, statement.Id, expense, payable)),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _kit.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Approve_WhenTheLedgerRefuses_KeepsTheApprovalAndTheReason()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id);
        _kit.Poster.Setup(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(CommissionPostingResult.Refuse("Commission posting refused: configure the commission expense account."));

        var dto = await ApproveHandler().Handle(new ApproveCommissionStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal((SalesCommissionStatement.StatusApproved, SalesCommissionStatement.LedgerPending, "Commission posting refused: configure the commission expense account."), (statement.Status, statement.LedgerStatus, statement.LedgerError));
        Assert.Equal(("approved", "pending"), (dto.Status, dto.LedgerStatus));
    }

    [Fact]
    public async Task Approve_RefusesAStatementThatIsNotADraft_AndAnUnknownOne()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id, s => s.Approve(null, DateTime.UtcNow));

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => ApproveHandler().Handle(new ApproveCommissionStatementCommand(statement.Id), CancellationToken.None));

        Assert.Equal(SalesCommissionStatement.NotDraftCode, error.Code);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => ApproveHandler().Handle(new ApproveCommissionStatementCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ApproveHandler().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ApproveHandler(new CommissionsHarness("member")).Handle(new ApproveCommissionStatementCommand(statement.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Post_AccruesAStatementThatWaitsForTheLedger()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id, s => s.Approve(null, DateTime.UtcNow));
        var entry = Guid.NewGuid();
        _kit.Poster.Setup(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(CommissionPostingResult.Booked(entry));

        var dto = await PostHandler().Handle(new PostCommissionStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal((SalesCommissionStatement.LedgerPosted, entry), (statement.LedgerStatus, statement.JournalEntryId));
        Assert.Equal("posted", dto.LedgerStatus);
    }

    [Fact]
    public async Task Post_WhenTheLedgerRefuses_StoresTheReasonAndFails()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id, s => s.Approve(null, DateTime.UtcNow));
        _kit.Poster.Setup(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(CommissionPostingResult.Refuse("Ledger closed"));

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => PostHandler().Handle(new PostCommissionStatementCommand(statement.Id), CancellationToken.None));

        Assert.Equal((SalesCommissionStatement.PostingRefusedCode, "Ledger closed"), (error.Code, error.Message));
        Assert.Equal(("Ledger closed", SalesCommissionStatement.LedgerPending), (statement.LedgerError, statement.LedgerStatus));
        _kit.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_RefusesAStatementThatIsNotWaiting_AndAnUnknownOne()
    {
        var rita = _kit.AddRepresentative();
        var draft = _kit.AddStatement(rita.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => PostHandler().Handle(new PostCommissionStatementCommand(draft.Id), CancellationToken.None));

        Assert.Equal(SalesCommissionStatement.NotPendingCode, error.Code);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => PostHandler().Handle(new PostCommissionStatementCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => PostHandler().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => PostHandler(new CommissionsHarness("member")).Handle(new PostCommissionStatementCommand(draft.Id), CancellationToken.None));
    }

    [Fact]
    public async Task MarkPaid_PaysTheApprovedStatementAndItsCommissions()
    {
        var rita = _kit.AddRepresentative();
        var statement = _kit.AddStatement(rita.Id, s => s.Approve(null, DateTime.UtcNow));
        var commission = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 1000m, rita.Id), statement: statement.Id);
        var unrelated = _kit.AddCommission(rita.Id, _kit.AddInvoice(Day, 100m, rita.Id, number: "INV-2"));

        var dto = await PaidHandler().Handle(new MarkCommissionStatementPaidCommand(statement.Id), CancellationToken.None);

        Assert.Equal((SalesCommissionStatement.StatusPaid, _kit.Now), (statement.Status, statement.PaidAt));
        Assert.Equal((SalesCommission.StatusPaid, _kit.Now), (commission.Status, commission.PaidAt));
        Assert.Equal(SalesCommission.StatusAccrued, unrelated.Status);
        Assert.Equal("paid", dto.Status);
    }

    [Fact]
    public async Task MarkPaid_RefusesADraft_AndAnUnknownStatement()
    {
        var rita = _kit.AddRepresentative();
        var draft = _kit.AddStatement(rita.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => PaidHandler().Handle(new MarkCommissionStatementPaidCommand(draft.Id), CancellationToken.None));

        Assert.Equal(SalesCommissionStatement.NotApprovedCode, error.Code);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => PaidHandler().Handle(new MarkCommissionStatementPaidCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => PaidHandler().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => PaidHandler(new CommissionsHarness("member")).Handle(new MarkCommissionStatementPaidCommand(draft.Id), CancellationToken.None));
    }

    [Fact]
    public async Task List_ShowsEveryStatementToAManager_LatestPeriodFirst()
    {
        var rita = _kit.AddRepresentative();
        var bruno = _kit.AddRepresentative();
        var older = _kit.AddStatement(rita.Id, s => s.Approve(null, DateTime.UtcNow));
        var newer = _kit.AddStatement(bruno.Id);
        SetPeriod(older, new DateOnly(2025, 12, 1));

        var all = await ListHandler().Handle(new ListCommissionStatementsQuery(GridRequest.Default), CancellationToken.None);
        var byStatus = await ListHandler().Handle(new ListCommissionStatementsQuery(GridRequest.Default, Status: " approved "), CancellationToken.None);
        var byRepresentative = await ListHandler().Handle(new ListCommissionStatementsQuery(GridRequest.Default, SalesRepresentativeId: bruno.Id), CancellationToken.None);
        var blank = await ListHandler().Handle(new ListCommissionStatementsQuery(GridRequest.Default, Status: " "), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], all.Page!.Items.Select(s => s.Id));
        Assert.Equal([older.Id], byStatus.Page!.Items.Select(s => s.Id));
        Assert.Equal([newer.Id], byRepresentative.Page!.Items.Select(s => s.Id));
        Assert.Equal(2, blank.Page!.Total);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ListHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ShowsAnAgentOnlyTheOwnStatements()
    {
        var kit = new CommissionsHarness("member");
        var own = kit.AddRepresentative(user: kit.UserId);
        var other = kit.AddRepresentative();
        var mine = kit.AddStatement(own.Id);
        _ = kit.AddStatement(other.Id);

        var result = await ListHandler(kit).Handle(new ListCommissionStatementsQuery(GridRequest.Default), CancellationToken.None);
        var foreign = await ListHandler(kit).Handle(new ListCommissionStatementsQuery(GridRequest.Default, SalesRepresentativeId: other.Id), CancellationToken.None);

        Assert.Equal([mine.Id], result.Page!.Items.Select(s => s.Id));
        Assert.Empty(foreign.Page!.Items);
    }

    [Fact]
    public async Task List_ShowsNothingToAMemberWithoutARepresentative()
    {
        var kit = new CommissionsHarness("member");
        _ = kit.AddStatement(kit.AddRepresentative().Id);

        var result = await ListHandler(kit).Handle(new ListCommissionStatementsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Empty(result.Page!.Items);
    }

    [Fact]
    public async Task List_AnswersTheColumnValuesWithoutPaging()
    {
        _ = _kit.AddStatement(_kit.AddRepresentative().Id);

        var result = await ListHandler().Handle(new ListCommissionStatementsQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Null(result.Page);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static bool IsExpectedApprovalRequest(CommissionJournalRequest request, Guid statementId, Guid expense, Guid payable) =>
        (request.StatementId, request.PostingDate, request.Amount, request.Currency, request.ExpenseAccountId, request.PayableAccountId)
        == (statementId, new DateOnly(2026, 1, 31), 100m, "EUR", expense, payable);

    private static void SetPeriod(SalesCommissionStatement statement, DateOnly start) =>
        typeof(SalesCommissionStatement).GetField("<PeriodStart>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(statement, start);

    private static CreateCommissionStatementCommand Create(Guid representative) => new()
    {
        SalesRepresentativeId = Set<Guid?>(representative),
        From = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
        To = Set<DateOnly?>(new DateOnly(2026, 1, 31)),
    };

    private CreateCommissionStatementCommandHandler CreateHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.InvoiceReader, kit.Representatives, kit.Commissions, kit.Statements, kit.ReceivablesSettings, kit.Tenants.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private ApproveCommissionStatementCommandHandler ApproveHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Statements, kit.Commissions, kit.StatementPoster, kit.User.Object, kit.Clock.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private PostCommissionStatementCommandHandler PostHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Statements, kit.StatementPoster, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private MarkCommissionStatementPaidCommandHandler PaidHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Statements, kit.Commissions, kit.Clock.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private ListCommissionStatementsQueryHandler ListHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Statements, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
    }
}
