// <copyright file="QuoteApprovalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class QuoteApprovalHandlersTests
{
    private readonly SalesHarness _sales = new();
    private readonly PricingEngineHarness _pricing = new();

    [Fact]
    public async Task Submit_MovesADraftToPendingApprovalInManualMode()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Draft);

        var result = await CreateSubmitHandler().Handle(new SubmitQuoteForApprovalCommand(quote.Id), CancellationToken.None);

        Assert.Equal(QuoteStatus.PendingApproval, quote.Status);
        Assert.Equal(QuoteStatus.PendingApproval, result.Quote.Status);
        Assert.Equal("manual", result.ApprovalMode);
        Assert.Null(result.WorkflowInstanceId);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "submitted_for_approval", null, It.IsAny<CancellationToken>()), Times.Once);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Submit_RefusesAClosedQuoteAnUnknownQuoteAndANullRequest()
    {
        var accepted = _sales.AddQuote(status: QuoteStatus.Accepted);
        var handler = CreateSubmitHandler();

        var invalid = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SubmitQuoteForApprovalCommand(accepted.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SubmitQuoteForApprovalCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(invalid.Errors.ContainsKey("status"));
    }

    [Fact]
    public async Task Approve_StoresTheApproverAndTheTimeOfAManager()
    {
        _sales.GrantRole(TenantRoles.Owner);
        var quote = _sales.AddQuote(status: QuoteStatus.PendingApproval);

        var result = await CreateApproveHandler().Handle(new ApproveQuoteCommand(quote.Id), CancellationToken.None);

        Assert.Equal(QuoteStatus.Approved, quote.Status);
        Assert.Equal(_sales.UserId, quote.ApprovedBy);
        Assert.Equal(SalesFixtures.Now, quote.ApprovedAt);
        Assert.Equal(QuoteStatus.Approved, result.Status);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "approved", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Approve_RefusesANonManagerAQuoteNotPendingAnUnknownQuoteAndANullRequest()
    {
        var pending = _sales.AddQuote("QT-1", QuoteStatus.PendingApproval);
        var draft = _sales.AddQuote("QT-2", QuoteStatus.Draft);
        var handler = CreateApproveHandler();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ApproveQuoteCommand(pending.Id), CancellationToken.None));
        _sales.GrantRole(SalesManagerGuard.SalesManagerRole);
        var notPending = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ApproveQuoteCommand(draft.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ApproveQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(notPending.Errors.ContainsKey("status"));
        Assert.Equal(QuoteStatus.PendingApproval, pending.Status);
    }

    [Fact]
    public async Task Reject_AppendsTheReasonToTheNotes()
    {
        _sales.GrantRole(TenantRoles.Admin);
        var quote = _sales.AddQuote(status: QuoteStatus.PendingApproval);

        var result = await CreateRejectHandler().Handle(new RejectQuoteCommand(quote.Id, "Too expensive"), CancellationToken.None);

        Assert.Equal(QuoteStatus.Rejected, quote.Status);
        Assert.EndsWith("Rejection reason: Too expensive", quote.Notes, StringComparison.Ordinal);
        Assert.Equal(QuoteStatus.Rejected, result.Status);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "rejected", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Reject_WithoutAReasonLeavesTheNotesAlone()
    {
        _sales.GrantRole(TenantRoles.Owner);
        var quote = _sales.AddQuote(status: QuoteStatus.PendingApproval);

        _ = await CreateRejectHandler().Handle(new RejectQuoteCommand(quote.Id, null), CancellationToken.None);

        Assert.Equal(QuoteStatus.Rejected, quote.Status);
        Assert.DoesNotContain("Rejection reason", quote.Notes ?? string.Empty, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reject_RefusesANonManagerAQuoteNotPendingAnUnknownQuoteAndANullRequest()
    {
        var pending = _sales.AddQuote("QT-1", QuoteStatus.PendingApproval);
        var sent = _sales.AddQuote("QT-2", QuoteStatus.Sent);
        var handler = CreateRejectHandler();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new RejectQuoteCommand(pending.Id, null), CancellationToken.None));
        _sales.GrantRole(TenantRoles.Owner);
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new RejectQuoteCommand(sent.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RejectQuoteCommand(Guid.NewGuid(), null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Accept_SetsTheSignatureTimeWhenAbsentAndKeepsAnEarlierOne()
    {
        var fresh = _sales.AddQuote("QT-1", QuoteStatus.Sent);
        var signedBefore = _sales.AddQuote("QT-2", QuoteStatus.Approved);
        var earlier = SalesFixtures.Now.AddDays(-3);
        signedBefore.Sign("Jane", "png", earlier);
        var handler = CreateAcceptHandler();

        var result = await handler.Handle(new AcceptQuoteCommand(fresh.Id), CancellationToken.None);
        _ = await handler.Handle(new AcceptQuoteCommand(signedBefore.Id), CancellationToken.None);

        Assert.Equal(QuoteStatus.Accepted, result.Status);
        Assert.Equal(SalesFixtures.Now, fresh.SignedAt);
        Assert.Equal(earlier, signedBefore.SignedAt);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, fresh.Id, "accepted", null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Accept_RefusesAPendingQuoteAnExpiredValidityAnUnknownQuoteAndANullRequest()
    {
        var pending = _sales.AddQuote("QT-1", QuoteStatus.PendingApproval);
        var overdue = _sales.AddQuote("QT-2", QuoteStatus.Sent, SalesFixtures.Today.AddDays(-1));
        var handler = CreateAcceptHandler();

        var status = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AcceptQuoteCommand(pending.Id), CancellationToken.None));
        var validity = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AcceptQuoteCommand(overdue.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new AcceptQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(status.Errors.ContainsKey("status"));
        Assert.True(validity.Errors.ContainsKey("quote"));
    }

    [Fact]
    public void RejectValidator_LimitsTheReasonTo1000Characters()
    {
        var validator = new RejectQuoteCommandValidator();

        Assert.True(validator.Validate(new RejectQuoteCommand(Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new RejectQuoteCommand(Guid.NewGuid(), new string('x', RejectQuoteCommandValidator.ReasonMaxLength))).IsValid);
        var invalid = validator.Validate(new RejectQuoteCommand(Guid.NewGuid(), new string('x', RejectQuoteCommandValidator.ReasonMaxLength + 1)));
        Assert.Equal("reason", Assert.Single(invalid.Errors).PropertyName);
    }

    [Fact]
    public void AssertPendingApproval_RefusesNullAndOtherStatuses()
    {
        Assert.Throws<ArgumentNullException>(() => QuoteLifecycleRules.AssertPendingApproval(null!));
        QuoteLifecycleRules.AssertPendingApproval(_sales.AddQuote(status: QuoteStatus.PendingApproval));
        Assert.Throws<RequestValidationException>(() => QuoteLifecycleRules.AssertPendingApproval(_sales.AddQuote("QT-2", QuoteStatus.Draft)));
    }

    private SubmitQuoteForApprovalCommandHandler CreateSubmitHandler() =>
        new(_sales.Quotes, _sales.Events.Object, _sales.Assembler, _sales.UnitOfWork.Object);

    private ApproveQuoteCommandHandler CreateApproveHandler() =>
        new(_sales.Quotes, CreateGuard(), _sales.Events.Object, _sales.User.Object, _sales.Clock.Object, _sales.Assembler, _sales.UnitOfWork.Object);

    private RejectQuoteCommandHandler CreateRejectHandler() =>
        new(_sales.Quotes, CreateGuard(), _sales.Events.Object, _sales.Assembler, _sales.UnitOfWork.Object);

    private AcceptQuoteCommandHandler CreateAcceptHandler() =>
        new(_sales.Quotes, _sales.Rules, _pricing.Documents, _pricing.Guardrail, _sales.Events.Object, _sales.Clock.Object, _sales.Assembler, _sales.UnitOfWork.Object);

    private SalesManagerGuard CreateGuard() => new(_sales.Memberships, _sales.User.Object, _sales.Tenants.Object);
}
