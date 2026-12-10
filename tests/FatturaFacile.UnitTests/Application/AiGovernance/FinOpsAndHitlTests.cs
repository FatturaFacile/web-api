// <copyright file="FinOpsAndHitlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class FinOpsAndHitlTests
{
    private readonly AiGovernanceHarness _h = new();

    [Fact]
    public async Task Summary_AddsUpTheConsumptionOfThePeriodInTheCurrencyOfTheCompany()
    {
        var user = _h.UserId;
        var department = Guid.CreateVersion7();
        _ = _h.AddLedger(e => e with { UserId = user, DepartmentId = department, InputTokens = 600, OutputTokens = 400, UnitInputCost = 1m, UnitOutputCost = 1m });
        _ = _h.AddLedger(e => e with { FeatureCode = FeatureCodes.Ocr, ModelName = "gpt-4o", Currency = "EUR", InputTokens = 100, OutputTokens = 100, UnitInputCost = 1m, UnitOutputCost = 1m, UserId = Guid.CreateVersion7() });
        _ = _h.AddLedger(e => e with { At = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc) });
        _ = await _h.AddLogAsync(e => e with { PiiCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["IBAN"] = 3 } });
        _ = await _h.AddLogAsync(e => e with { ProviderUsed = "openai", IsSovereignRoute = false });
        _ = await _h.AddLogAsync(e => e with { ProviderUsed = null, Status = AuditStatuses.BlockedBudget });
        _ = await _h.AddLogAsync(e => e with { Status = AuditStatuses.BlockedOptOut, ProviderUsed = null });
        _ = await _h.AddLogAsync(e => e with { Status = AuditStatuses.BlockedSovereigntyPolicy, ProviderUsed = null });
        _ = await _h.AddLogAsync(e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending, ProviderUsed = null });
        _ = _h.AddBudget(b => b.MonthlyTokenLimit = 2000);
        var handler = Handler();

        var summary = await handler.Handle(new GetFinOpsSummaryQuery(null), default);

        Assert.Equal("2026-06", summary.BillingPeriod);
        Assert.Equal("EUR", summary.Currency);
        Assert.Equal(2, summary.Totals.Requests);
        Assert.Equal(1200, summary.Totals.Tokens);
        Assert.Equal(700, summary.Totals.InputTokens);
        Assert.Equal(500, summary.Totals.OutputTokens);
        Assert.Equal(3, summary.PiiEntitiesRedacted);
        Assert.Equal(new FinOpsTrafficDto(2, 1, 1, 50m, 50m), summary.Traffic);
        Assert.Equal(3, summary.BlockedRequests);
        Assert.Equal(1, summary.PendingHitl);
        string?[] features = ["copilot", "ocr"];
        string?[] featuresActual = [.. summary.ByFeature.Select(b => b.Key)];
        Assert.Equal(features, featuresActual);
        Assert.Equal(1000, summary.ByFeature[0].Tokens);
        Assert.Equal(2, summary.ByDepartment.Count);
        Assert.Contains(summary.ByDepartment, b => b.Key is null);
        Assert.Equal(department.ToString("D"), summary.ByDepartment.Single(b => b.Key is not null).Key);
        Assert.Equal("Olivia Owner", summary.ByUser.Single(b => string.Equals(b.Key, user.ToString("D"), StringComparison.Ordinal)).UserName);
        Assert.Null(summary.ByUser.First(b => !string.Equals(b.Key, user.ToString("D"), StringComparison.Ordinal)).UserName);
        string?[] models = ["llama3", "gpt-4o"];
        string?[] modelsActual = [.. summary.ByModel.Select(b => b.Key)];
        Assert.Equal(models, modelsActual);
        Assert.Equal(1.2638m, summary.Totals.Cost);
        Assert.Single(summary.Budgets);
        Assert.Equal(1200, summary.Budgets[0].Usage.Tokens);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Summary_ReportsAFullySovereignQuietPeriodWhenNothingWasRouted()
    {
        var handler = Handler();

        var summary = await handler.Handle(new GetFinOpsSummaryQuery("2026-02"), default);

        Assert.Equal("2026-02", summary.BillingPeriod);
        Assert.Equal(new FinOpsTrafficDto(0, 0, 0, 100m, 0m), summary.Traffic);
        Assert.Equal(0, summary.Totals.Requests);
        Assert.Empty(summary.ByFeature);
        Assert.Empty(summary.Budgets);
    }

    [Fact]
    public async Task Summary_FallsBackToFrancsForAnUnsupportedOrUnknownCompanyCurrency()
    {
        var usd = new AiGovernanceHarness("USD");
        var none = new AiGovernanceHarness();
        none.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);
        _ = none.AddLedger(e => e with { Currency = "EUR", UnitInputCost = 1m, UnitOutputCost = 1m });

        var usdSummary = await Handler(usd).Handle(new GetFinOpsSummaryQuery(null), default);
        var noneSummary = await Handler(none).Handle(new GetFinOpsSummaryQuery(null), default);

        Assert.Equal("CHF", usdSummary.Currency);
        Assert.Equal("CHF", noneSummary.Currency);
        Assert.Equal(0.94m, noneSummary.Totals.Cost);
    }

    [Fact]
    public async Task Approve_RecordsTheDecisionOfTheReviewer()
    {
        var log = await Pending();
        var handler = new ApproveHitlCommandHandler(_h.Hitl);

        var dto = await handler.Handle(new ApproveHitlCommand { AuditLogId = log.Id, Notes = new Optional<string?>("looks right") }, default);

        Assert.Equal(HitlStatuses.Approved, dto.HitlStatus);
        Assert.Equal(AuditStatuses.HitlApproved, dto.Status);
        Assert.Equal(_h.UserId, dto.HitlReviewedBy);
        Assert.Equal("looks right", dto.HitlNotes);
        Assert.Equal(AiGovernanceHarness.Now, dto.HitlReviewedAt);
        Assert.True(dto.ContentIntact);
        Assert.Equal(1, _h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Approve_AcceptsMissingNotes()
    {
        var log = await Pending();

        var dto = await new ApproveHitlCommandHandler(_h.Hitl).Handle(new ApproveHitlCommand { AuditLogId = log.Id }, default);

        Assert.Null(dto.HitlNotes);
    }

    [Fact]
    public async Task Reject_RequiresNotesAndRecordsTheDecision()
    {
        var log = await Pending();
        var handler = new RejectHitlCommandHandler(_h.Hitl);

        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new RejectHitlCommand { AuditLogId = log.Id, Notes = new Optional<string?>("  ") }, default));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new RejectHitlCommand { AuditLogId = log.Id }, default));
        var dto = await handler.Handle(new RejectHitlCommand { AuditLogId = log.Id, Notes = new Optional<string?>("amount is wrong") }, default);

        Assert.Equal(HitlReviewService.NotesRequiredCode, missing.Code);
        Assert.Equal(HitlStatuses.Rejected, dto.HitlStatus);
        Assert.Equal(AuditStatuses.HitlRejected, dto.Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Decide_FailsFor404AndForADecisionAlreadyTaken()
    {
        var log = await Pending();
        _ = await _h.Hitl.DecideAsync(log.Id, approve: true, null, default);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _h.Hitl.DecideAsync(Guid.NewGuid(), approve: true, null, default));
        var conflict = await Assert.ThrowsAsync<ConflictException>(() => _h.Hitl.DecideAsync(log.Id, approve: false, "late", default));
        Assert.Equal("hitl_not_pending", conflict.Code);
    }

    [Fact]
    public async Task NotesValidator_LimitsTheNotesTo2000Characters()
    {
        var approve = new ApproveHitlCommandValidator();
        var reject = new RejectHitlCommandValidator();

        Assert.True((await approve.ValidateAsync(new ApproveHitlCommand())).IsValid);
        Assert.True((await reject.ValidateAsync(new RejectHitlCommand { Notes = new Optional<string?>(new string('n', AiAuditLog.NotesMaxLength)) })).IsValid);
        var tooLong = await reject.ValidateAsync(new RejectHitlCommand { Notes = new Optional<string?>(new string('n', AiAuditLog.NotesMaxLength + 1)) });
        Assert.Equal("notes", Assert.Single(tooLong.Errors).PropertyName);
    }

    private GetFinOpsSummaryQueryHandler Handler(AiGovernanceHarness? h = null)
    {
        h ??= _h;
        return new GetFinOpsSummaryQueryHandler(h.Logs, h.Tenants, h.Catalogue, h.Calculator, h.Users.Object, h.Query, h.Tenant.Object, h.Clock.Object);
    }

    private Task<AiAuditLog> Pending() =>
        _h.AddLogAsync(e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending, Status = AuditStatuses.PendingHitlApproval, ActionCategory = ActionCategories.Accounting });
}
