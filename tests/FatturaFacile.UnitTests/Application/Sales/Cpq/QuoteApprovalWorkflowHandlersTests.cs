// <copyright file="QuoteApprovalWorkflowHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteApprovalWorkflowHandlersTests
{
    private readonly CpqHarness _cpq = new();

    private ListQuoteApprovalsQueryHandler Lister => new(_cpq.Sales.Quotes, _cpq.Approvals, _cpq.Evaluator, _cpq.Sales.Visibility);

    private SubmitQuoteApprovalCommandHandler Submitter => new(_cpq.Sales.Quotes, _cpq.Approvals, _cpq.Tiers, _cpq.Evaluator, _cpq.Sales.Events.Object, _cpq.Sales.User.Object, _cpq.Sales.UnitOfWork.Object);

    private ApproveQuoteApprovalCommandHandler Approver => new(_cpq.Sales.Quotes, _cpq.Gate, new QuoteApprovalLadder(_cpq.Approvals), _cpq.Sales.Events.Object, _cpq.Sales.User.Object, _cpq.Sales.Clock.Object, _cpq.Sales.UnitOfWork.Object);

    private RejectQuoteApprovalCommandHandler Rejecter => new(_cpq.Sales.Quotes, _cpq.Gate, new QuoteApprovalLadder(_cpq.Approvals), _cpq.Sales.Events.Object, _cpq.Sales.User.Object, _cpq.Sales.Clock.Object, _cpq.Sales.UnitOfWork.Object);

    [Fact]
    public async Task List_ShowsTheEvaluationTheClearanceAndTheRequestsByLevel()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m, cost: 50m);
        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddTier(2, maxLine: 12m);
        _ = _cpq.AddApproval(quote, 2, approved: false);
        _ = _cpq.AddApproval(quote, 1, approved: true);

        var result = await Lister.Handle(new ListQuoteApprovalsQuery(quote.Id), CancellationToken.None);

        Assert.Equal(2, result.Evaluation.RequiredLevel);
        Assert.Equal(2, result.Evaluation.Breaches.Count);
        Assert.NotNull(result.Evaluation.Figures);
        Assert.False(result.Cleared);
        Assert.Equal([1, 2], result.Requests.Select(r => r.Level));
        Assert.Equal(QuoteApprovalStatuses.Approved, result.Requests[0].Status);
    }

    [Fact]
    public async Task List_LeavesTheFiguresOutForTheRolesThatDoNotSeeCosts()
    {
        _cpq.Sales.GrantRole(TenantRoles.Member);
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m, cost: 50m);
        _ = _cpq.AddTier(1, maxLine: 10m);

        var result = await Lister.Handle(new ListQuoteApprovalsQuery(quote.Id), CancellationToken.None);

        Assert.Null(result.Evaluation.Figures);
        Assert.Equal(1, result.Evaluation.RequiredLevel);
        Assert.Empty(result.Requests);
    }

    [Fact]
    public async Task List_RefusesAnUnknownQuoteAndANullRequest()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Lister.Handle(new ListQuoteApprovalsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Lister.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Submit_OpensOneRequestPerLevelUpToTheHighestBreachAndReplacesThePendingOnes()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 15m);
        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddTier(2, role: "admin", maxLine: 12m);
        _ = _cpq.AddTier(3, maxLine: 90m);
        _ = _cpq.AddTier(4, maxLine: 0m, active: false);
        var stale = _cpq.AddApproval(quote, 1, approved: false);
        var kept = _cpq.AddApproval(quote, 2, approved: true);

        var opened = await Submitter.Handle(new SubmitQuoteApprovalCommand(quote.Id), CancellationToken.None);

        Assert.Equal([1, 2], opened.Select(r => r.Level));
        Assert.Equal(["sales_manager", "admin"], opened.Select(r => r.RequiredRole));
        Assert.All(opened, r => Assert.Equal(QuoteApprovalStatuses.Pending, r.Status));
        Assert.All(opened, r => Assert.Equal(_cpq.Sales.UserId, r.RequestedBy));
        var trigger = Assert.Single(opened[0].Triggers);
        Assert.Equal(new QuoteApprovalTrigger(QuoteApprovalTrigger.MaxLineDiscount, "10.00", "15.00"), trigger);
        Assert.Equal(QuoteStatus.PendingApproval, quote.Status);
        Assert.DoesNotContain(stale, _cpq.Approvals.Items);
        Assert.Contains(kept, _cpq.Approvals.Items);
        Assert.Equal(2, _cpq.Approvals.Added.Count);
        Assert.All(_cpq.Approvals.Added, r => Assert.Equal(_cpq.Sales.TenantId, r.TenantId));
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "approval_requested", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Submit_LeavesAQuoteWithinStandardTermsAsItIs()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 100m, discount: 5m);
        _ = _cpq.AddTier(1, maxLine: 10m);

        var opened = await Submitter.Handle(new SubmitQuoteApprovalCommand(quote.Id), CancellationToken.None);

        Assert.Empty(opened);
        Assert.Equal(QuoteStatus.Draft, quote.Status);
        Assert.Empty(_cpq.Approvals.Added);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Submit_RefusesUnknownLockedAndNotSubmittableQuotes()
    {
        var locked = _cpq.Sales.AddQuote("QT-1", QuoteStatus.Accepted);
        var approved = _cpq.Sales.AddQuote("QT-2", QuoteStatus.Approved);
        _ = _cpq.AddLine(approved, unitPrice: 100m, discount: 15m);
        _ = _cpq.AddTier(1, maxLine: 10m);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Submitter.Handle(new SubmitQuoteApprovalCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Submitter.Handle(new SubmitQuoteApprovalCommand(locked.Id), CancellationToken.None));
        var refused = await Assert.ThrowsAsync<RequestValidationException>(() => Submitter.Handle(new SubmitQuoteApprovalCommand(approved.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Submitter.Handle(null!, CancellationToken.None));

        Assert.True(refused.Errors.ContainsKey("status"));
        Assert.Equal(QuoteStatus.Approved, approved.Status);
    }

    [Fact]
    public async Task Approve_TheLastLevelApprovesTheQuote()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.PendingApproval);
        var second = _cpq.AddApproval(quote, 2, approved: false);
        var first = _cpq.AddApproval(quote, 1, approved: false);

        var level1 = await Approver.Handle(new ApproveQuoteApprovalCommand(quote.Id), CancellationToken.None);
        Assert.Equal(QuoteStatus.PendingApproval, quote.Status);
        var level2 = await Approver.Handle(new ApproveQuoteApprovalCommand(quote.Id), CancellationToken.None);

        Assert.Equal((1, QuoteApprovalStatuses.Approved, _cpq.Sales.UserId), (level1.Level, level1.Status, level1.ApprovedBy));
        Assert.Equal(2, level2.Level);
        Assert.Equal(SalesFixtures.Now, first.DecidedAt);
        Assert.Equal(QuoteApprovalStatuses.Approved, second.Status);
        Assert.Equal(QuoteStatus.Approved, quote.Status);
        Assert.Equal(_cpq.Sales.UserId, quote.ApprovedBy);
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "approval_level_approved", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "approved", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Approve_ARoleDecidesOnlyTheLevelOfItsRole()
    {
        _cpq.Sales.GrantRole("sales_manager");
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.PendingApproval);
        var admin = new QuoteApprovalRequest(quote.Id, 1, "admin");
        admin.AssignTenant(_cpq.Sales.TenantId);
        _cpq.Approvals.Items.Add(admin);
        _ = _cpq.AddApproval(quote, 2, approved: false);

        var refused = await Assert.ThrowsAsync<RequestValidationException>(() => Approver.Handle(new ApproveQuoteApprovalCommand(quote.Id), CancellationToken.None));

        Assert.True(refused.Errors.ContainsKey("quote"));
        Assert.Equal(QuoteApprovalStatuses.Pending, admin.Status);
        Assert.Equal(QuoteStatus.PendingApproval, quote.Status);
    }

    [Fact]
    public async Task Approve_RefusesWhenNothingIsPendingTheCallerCannotDecideOrTheQuoteIsUnknown()
    {
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.PendingApproval);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Approver.Handle(new ApproveQuoteApprovalCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Approver.Handle(new ApproveQuoteApprovalCommand(quote.Id), CancellationToken.None));
        _cpq.Sales.GrantRole(TenantRoles.Admin);
        var nothing = await Assert.ThrowsAsync<RequestValidationException>(() => Approver.Handle(new ApproveQuoteApprovalCommand(quote.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Approver.Handle(null!, CancellationToken.None));

        Assert.True(nothing.Errors.ContainsKey("quote"));
    }

    [Fact]
    public async Task Reject_RejectsTheLevelClosesTheOthersAndRejectsTheQuote()
    {
        _cpq.Sales.GrantRole("sales_manager");
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.PendingApproval);
        var first = _cpq.AddApproval(quote, 1, approved: false);
        var second = _cpq.AddApproval(quote, 2, approved: false);
        var decided = _cpq.AddApproval(quote, 3, approved: true);

        var result = await Rejecter.Handle(new RejectQuoteApprovalCommand(quote.Id, "Too cheap"), CancellationToken.None);

        Assert.Equal((1, QuoteApprovalStatuses.Rejected, "Too cheap", _cpq.Sales.UserId), (result.Level, result.Status, result.RejectionReason, result.RejectedBy));
        Assert.Equal(QuoteApprovalStatuses.Rejected, second.Status);
        Assert.Equal("Too cheap", second.RejectionReason);
        Assert.Equal(QuoteApprovalStatuses.Approved, decided.Status);
        Assert.Equal(SalesFixtures.Now, first.DecidedAt);
        Assert.Equal(QuoteStatus.Rejected, quote.Status);
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "rejected", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Reject_RefusesUnknownQuotesCallersAndNothingPending()
    {
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.PendingApproval);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Rejecter.Handle(new RejectQuoteApprovalCommand(Guid.NewGuid(), "No"), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Rejecter.Handle(new RejectQuoteApprovalCommand(quote.Id, "No"), CancellationToken.None));
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        await Assert.ThrowsAsync<RequestValidationException>(() => Rejecter.Handle(new RejectQuoteApprovalCommand(quote.Id, "No"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Rejecter.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Ladder_RefusesANullRole()
    {
        var ladder = new QuoteApprovalLadder(_cpq.Approvals);

        await Assert.ThrowsAsync<ArgumentNullException>(() => ladder.NextAsync(Guid.NewGuid(), null!, CancellationToken.None));
    }

    [Fact]
    public void Dto_ReadsTheStoredTriggersAndToleratesGarbage()
    {
        var quote = _cpq.Sales.AddQuote();
        var request = _cpq.AddApproval(quote, 1, approved: false);
        request.Open(null, QuoteApprovalTriggers.Serialize([new QuoteApprovalTrigger("min_margin_percent", "20.00", "10.00")]));
        var broken = _cpq.AddApproval(quote, 2, approved: false);
        broken.Open(null, "not json");

        Assert.Equal("10.00", Assert.Single(QuoteApprovalRequestDto.From(request).Triggers).Actual);
        Assert.Empty(QuoteApprovalRequestDto.From(broken).Triggers);
        Assert.Empty(QuoteApprovalTriggers.Parse(null));
        Assert.Empty(QuoteApprovalTriggers.Parse("null"));
        Assert.Throws<ArgumentNullException>(() => QuoteApprovalRequestDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => QuoteApprovalTriggers.Serialize(null!));
    }

    [Fact]
    public async Task RoleGate_AllowsOnlyTheApproverRoles()
    {
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _cpq.Gate.EnsureApproverAsync(CancellationToken.None));
        _cpq.Sales.Memberships.Items.Add(new TenantMembership(_cpq.Sales.TenantId, _cpq.Sales.UserId, TenantRoles.Member));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _cpq.Gate.EnsureApproverAsync(CancellationToken.None));
        _cpq.Sales.Memberships.Items.Clear();
        _cpq.Sales.GrantRole("sales_manager");

        Assert.Equal("sales_manager", await _cpq.Gate.EnsureApproverAsync(CancellationToken.None));
    }
}
