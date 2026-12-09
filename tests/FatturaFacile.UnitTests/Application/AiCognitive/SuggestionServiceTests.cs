// <copyright file="SuggestionServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class SuggestionServiceTests
{
    [Fact]
    public async Task Propose_StoresAnOpenSuggestionAndAuditsIt()
    {
        var (h, executor) = Arrange();

        var suggestion = await h.Service.ProposeAsync(Proposal(confidence: 0.8449m), default);

        Assert.Equal(SuggestionStatuses.Pending, suggestion.Status);
        Assert.Equal(0.84m, suggestion.Confidence);
        Assert.Equal(h.Clock.Object.UtcNow.AddDays(SuggestionService.TimeToLiveDays), suggestion.ExpiresAt);
        Assert.Equal(64, suggestion.Fingerprint!.Length);
        Assert.Equal("{}", suggestion.FieldConfidencesJson);
        Assert.Equal("[]", suggestion.CitationsJson);
        Assert.Single(h.Suggestions.Added);
        Assert.Equal(AiAuditEvents.SuggestionCreated, h.Trails.Added.Single().EventType);
        Assert.Empty(executor.Payloads);
        Assert.True(h.Saves > 0);
    }

    [Fact]
    public async Task Propose_ReturnsTheOpenSuggestionOfTheSameSource()
    {
        var (h, _) = Arrange();

        var first = await h.Service.ProposeAsync(Proposal(), default);
        var second = await h.Service.ProposeAsync(Proposal(), default);
        var other = await h.Service.ProposeAsync(Proposal(reference: "mail-2"), default);

        Assert.Same(first, second);
        Assert.NotSame(first, other);
        Assert.Equal(2, h.Suggestions.Added.Count);
    }

    [Fact]
    public async Task Propose_FingerprintsTheTextWhenThereIsNoReference()
    {
        var (h, _) = Arrange();
        var withText = Proposal(reference: null) with { SourceText = "hello" };

        var first = await h.Service.ProposeAsync(withText, default);
        var again = await h.Service.ProposeAsync(withText, default);
        var bare = await h.Service.ProposeAsync(Proposal(reference: null), default);

        Assert.Same(first, again);
        Assert.NotEqual(first.Fingerprint, bare.Fingerprint);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => h.Service.ProposeAsync(null!, default));
    }

    [Fact]
    public async Task Propose_ApprovesAtOnceWhenThePolicyAllowsIt()
    {
        var (h, executor) = Arrange();
        _ = h.AddRule("extraction_contact", r =>
        {
            r.AutoApproveEnabled = true;
            r.AutoApproveMinConfidence = 0.7m;
        });

        var suggestion = await h.Service.ProposeAsync(Proposal(), default);

        Assert.Equal(SuggestionStatuses.AutoApproved, suggestion.Status);
        Assert.Single(executor.Payloads);
        Assert.Equal("things", suggestion.ResultingEntityType);
        Assert.Null(suggestion.DecidedBy);
        Assert.Contains(h.Trails.Added, t => string.Equals(t.EventType, AiAuditEvents.SuggestionDecided("auto_approved"), StringComparison.Ordinal));
        Assert.Equal(1, h.Transactions);
        h.Transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Propose_LeavesAnIncompleteProposalToAPerson()
    {
        var (h, executor) = Arrange();
        executor.Failure = AiCognitiveErrors.Incomplete("the country field is required.");
        _ = h.AddRule("extraction_contact", r =>
        {
            r.AutoApproveEnabled = true;
            r.AutoApproveMinConfidence = 0.7m;
        });

        var suggestion = await h.Service.ProposeAsync(Proposal(), default);

        Assert.Equal(SuggestionStatuses.Pending, suggestion.Status);
        Assert.Contains("Auto approval not possible", suggestion.Reasoning, StringComparison.Ordinal);
        Assert.Contains(h.Trails.Added, t => string.Equals(t.EventType, AiAuditEvents.AutoApprovalFailed, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Approve_ExecutesTheProposalAsProposed()
    {
        var (h, executor) = Arrange();
        var suggestion = h.AddSuggestion();

        var approved = await h.Service.ApproveAsync(suggestion.Id, h.UserId, editedPayload: null, "ok", default);

        Assert.Equal(SuggestionStatuses.Approved, approved.Status);
        Assert.Equal(h.UserId, approved.DecidedBy);
        Assert.Equal("ok", approved.DecisionFeedback);
        Assert.Single(executor.Payloads);
        Assert.Equal(executor.Outcome.EntityId, approved.ResultingEntityId);
        Assert.Equal(AiAuditEvents.SuggestionDecided("approved"), h.Trails.Added[^1].EventType);
    }

    [Fact]
    public async Task Approve_MarksACorrectedPayloadAsEdited()
    {
        var (h, executor) = Arrange();
        var suggestion = h.AddSuggestion();
        var same = new JsonObject { ["company_name"] = "Rossi" };
        var changed = new JsonObject { ["company_name"] = "Bianchi", ["email"] = "a@b.ch" };

        var asIs = await h.Service.ApproveAsync(suggestion.Id, h.UserId, same, feedback: null, default);
        var second = h.AddSuggestion();
        var edited = await h.Service.ApproveAsync(second.Id, h.UserId, changed, feedback: null, default);

        Assert.Equal(SuggestionStatuses.Approved, asIs.Status);
        Assert.Equal(SuggestionStatuses.EditedApproved, edited.Status);
        Assert.Equal("Bianchi", executor.Payloads[^1]["company_name"]!.GetValue<string>());
        Assert.Contains("email", h.Trails.Added[^1].PayloadJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Approve_JoinsTheTransactionOfTheCaller()
    {
        var (h, _) = Arrange();
        _ = h.UnitOfWork.SetupGet(u => u.HasActiveTransaction).Returns(true);
        var suggestion = h.AddSuggestion();

        _ = await h.Service.ApproveAsync(suggestion.Id, h.UserId, editedPayload: null, feedback: null, default);

        Assert.Equal(0, h.Transactions);
    }

    [Fact]
    public async Task Approve_RefusesWhatIsMissingClosedOrUnhandled()
    {
        var (h, executor) = Arrange();
        var closed = h.AddSuggestion(configure: s => s.Reject(decidedBy: null, AiCognitiveHarness.Now, "no"));
        var alert = h.AddSuggestion(SuggestionKinds.Reorder, "{}");
        h.Executors.Remove(h.Acknowledge);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => h.Service.ApproveAsync(Guid.CreateVersion7(), h.UserId, null, null, default));
        _ = await Assert.ThrowsAsync<ConflictException>(() => h.Service.ApproveAsync(closed.Id, h.UserId, null, null, default));
        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => h.Service.ApproveAsync(alert.Id, h.UserId, null, null, default));
        Assert.Equal(AiCognitiveErrors.NoExecutor, missing.Code);
        Assert.Empty(executor.Payloads);
        Assert.Equal(SuggestionStatuses.Pending, alert.Status);
    }

    [Fact]
    public async Task Approve_KeepsTheSuggestionOpenWhenTheExecutorRefuses()
    {
        var (h, executor) = Arrange();
        executor.Failure = AiCognitiveErrors.Incomplete("nope");
        var suggestion = h.AddSuggestion();

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => h.Service.ApproveAsync(suggestion.Id, h.UserId, null, null, default));

        Assert.Equal(SuggestionStatuses.Pending, suggestion.Status);
    }

    [Fact]
    public async Task Reject_ClosesTheSuggestionAndKeepsTheReason()
    {
        var (h, executor) = Arrange();
        var suggestion = h.AddSuggestion();

        var rejected = await h.Service.RejectAsync(suggestion.Id, h.UserId, "wrong supplier", default);

        Assert.Equal(SuggestionStatuses.Rejected, rejected.Status);
        Assert.Equal("wrong supplier", rejected.DecisionFeedback);
        Assert.Empty(executor.Payloads);
        Assert.Equal(AiAuditEvents.SuggestionRejected, h.Trails.Added[^1].EventType);
        _ = await Assert.ThrowsAsync<ConflictException>(() => h.Service.RejectAsync(suggestion.Id, h.UserId, "again", default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => h.Service.RejectAsync(Guid.CreateVersion7(), h.UserId, "x", default));
    }

    private static SuggestionProposal Proposal(string kind = SuggestionKinds.Contact, string? reference = "mail-1", decimal confidence = 0.8m, decimal? amount = null) =>
        new(kind, "email", new JsonObject { ["company_name"] = "Rossi" }, confidence, SourceReference: reference, Amount: amount, UserId: Guid.CreateVersion7());

    private static (AiCognitiveHarness Harness, RecordingSuggestionExecutor Executor) Arrange()
    {
        var h = new AiCognitiveHarness();
        var executor = new RecordingSuggestionExecutor(SuggestionKinds.Contact);
        h.Executors.Insert(0, executor);
        return (h, executor);
    }
}
