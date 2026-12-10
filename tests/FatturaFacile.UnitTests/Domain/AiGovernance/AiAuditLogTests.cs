// <copyright file="AiAuditLogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class AiAuditLogTests
{
    private static readonly DateTime At = new(2026, 6, 15, 9, 0, 0, 123, DateTimeKind.Utc);

    [Fact]
    public void Create_ChainsTheRecordAndComputesItsHash()
    {
        var tenant = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();
        var entry = new AiAuditEntry
        {
            CorrelationId = "corr-1",
            UserId = user,
            FeatureCode = FeatureCodes.Ocr,
            DataSensitivityClass = DataSensitivityClasses.Confidential,
            ActionCategory = ActionCategories.Accounting,
            ProviderUsed = "ollama",
            ModelUsed = "llama3",
            RegionCode = "CH",
            IsSovereignRoute = true,
            PiiCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["IBAN"] = 2, ["CF"] = 1 },
            PromptPreview = new string('p', 500),
            ResponsePreview = "short",
            Status = AuditStatuses.PendingHitlApproval,
            RequiresHitl = true,
            HitlStatus = HitlStatuses.Pending,
            LatencyMs = 250,
        };

        var log = AiAuditLog.Create(tenant, 2, new string('a', 64), entry, At);

        Assert.NotEqual(Guid.Empty, log.Id);
        Assert.Equal(tenant, log.TenantId);
        Assert.Equal(2, log.ChainSequence);
        Assert.Equal(new string('a', 64), log.PreviousHash);
        Assert.Equal(3, log.PiiEntitiesDetectedCount);
        Assert.Equal(AiAuditLog.PreviewMaxLength, log.PromptSanitizedPreview!.Length);
        Assert.Equal("short", log.ResponseSanitizedPreview);
        Assert.Equal(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc), log.CreatedAt);
        Assert.Equal(log.ExpectedHash(), log.PayloadHash);
        string[] types = ["CF", "IBAN"];
        string[] typesActual = [.. log.PiiEntityTypesSummary().Keys];
        Assert.Equal(types, typesActual);
        Assert.Equal(HitlStatuses.Pending, log.HitlStatus);
        Assert.Equal(user, log.UserId);
    }

    [Fact]
    public void Create_WithoutCountsOrPreviewsStoresAnEmptySummary()
    {
        var log = AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c" }, At);

        Assert.Equal(0, log.PiiEntitiesDetectedCount);
        Assert.Empty(log.PiiEntityTypesSummary());
        Assert.Null(log.PromptSanitizedPreview);
        Assert.Null(log.TenantId);
        Assert.Equal(log.ExpectedHash(), log.PayloadHash);
    }

    [Fact]
    public void Create_RefusesAnInvalidEntry()
    {
        Assert.Throws<ArgumentNullException>(() => AiAuditLog.Create(null, 1, AuditHashChain.Genesis, null!, At));
        Assert.Throws<ArgumentNullException>(() => AiAuditLog.Create(null, 1, null!, new AiAuditEntry { CorrelationId = "c" }, At));
        Assert.Throws<ArgumentException>(() => AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry(), At));
        Assert.Throws<ArgumentOutOfRangeException>(() => AiAuditLog.Create(null, 0, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c" }, At));
    }

    [Fact]
    public void ExpectedHash_DetectsATamperedChainLink()
    {
        var first = AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c1" }, At);
        var forged = AiAuditLog.Create(null, 2, new string('f', 64), new AiAuditEntry { CorrelationId = "c2" }, At);

        Assert.NotEqual(first.PayloadHash, forged.PayloadHash);
        Assert.NotEqual(AuditHashChain.Genesis, forged.PreviousHash);
    }

    [Fact]
    public void PiiEntityTypesSummary_IsEmptyForABlankColumn()
    {
        var log = AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c" }, At);
        var type = typeof(AiAuditLog).GetProperty(nameof(AiAuditLog.PiiEntityTypesSummaryJson))!;
        type.SetValue(log, null);

        Assert.Empty(log.PiiEntityTypesSummary());
    }

    [Fact]
    public void Decide_ApprovesAPendingRecordOnceWithoutTouchingTheHash()
    {
        var log = Pending();
        var hash = log.PayloadHash;
        var reviewer = Guid.CreateVersion7();

        log.Decide(approve: true, reviewer, At.AddMinutes(5), "ok");

        Assert.Equal(HitlStatuses.Approved, log.HitlStatus);
        Assert.Equal(AuditStatuses.HitlApproved, log.Status);
        Assert.Equal(reviewer, log.HitlReviewedBy);
        Assert.Equal(At.AddMinutes(5), log.HitlReviewedAt);
        Assert.Equal("ok", log.HitlNotes);
        Assert.Equal(At.AddMinutes(5), log.UpdatedAt);
        Assert.Equal(hash, log.PayloadHash);
        Assert.Equal(hash, log.ExpectedHash());
        Assert.Throws<ConflictException>(() => log.Decide(approve: false, reviewer, At, "again"));
    }

    [Fact]
    public void Decide_RejectsAPendingRecord()
    {
        var log = Pending();

        log.Decide(approve: false, reviewer: null, At, "wrong amount");

        Assert.Equal(HitlStatuses.Rejected, log.HitlStatus);
        Assert.Equal(AuditStatuses.HitlRejected, log.Status);
        Assert.Null(log.HitlReviewedBy);
    }

    [Fact]
    public void Decide_RefusesARecordThatNeedsNoReview()
    {
        var log = AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c" }, At);

        var error = Assert.Throws<ConflictException>(() => log.Decide(approve: true, null, At, null));

        Assert.Equal("hitl_not_pending", error.Code);
    }

    [Fact]
    public void AssignTenantAndEnsureIdentity_KeepAnExistingKey()
    {
        var log = Pending();
        var id = log.Id;
        var tenant = Guid.CreateVersion7();

        log.AssignTenant(tenant);
        log.EnsureIdentity();

        Assert.Equal(tenant, log.TenantId);
        Assert.Equal(id, log.Id);
    }

    [Fact]
    public void EnsureIdentity_GivesAnEmptyKeyAValue()
    {
        var log = Pending();
        typeof(AiAuditLog).GetProperty(nameof(AiAuditLog.Id))!.SetValue(log, Guid.Empty);

        log.EnsureIdentity();

        Assert.NotEqual(Guid.Empty, log.Id);
    }

    private static AiAuditLog Pending() =>
        AiAuditLog.Create(null, 1, AuditHashChain.Genesis, new AiAuditEntry { CorrelationId = "c", RequiresHitl = true, HitlStatus = HitlStatuses.Pending, Status = AuditStatuses.PendingHitlApproval }, At);
}
