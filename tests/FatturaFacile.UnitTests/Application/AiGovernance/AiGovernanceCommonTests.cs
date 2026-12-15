// <copyright file="AiGovernanceCommonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class AiGovernanceCommonTests
{
    [Theory]
    [InlineData("2026-03", "2026-03")]
    [InlineData("2026-13", "2026-06")]
    [InlineData("2026-3", "2026-06")]
    [InlineData("junk", "2026-06")]
    [InlineData(null, "2026-06")]
    public void ResolvePeriod_KeepsAWellFormedMonthAndFallsBackToTheCurrentOne(string? period, string expected) =>
        Assert.Equal(expected, AiGovernanceDefaults.ResolvePeriod(period, AiGovernanceHarness.Now));

    [Fact]
    public void IsPeriodAndPeriodStart_ReadAMonth()
    {
        Assert.True(AiGovernanceDefaults.IsPeriod("2026-12"));
        Assert.False(AiGovernanceDefaults.IsPeriod("2026-00"));
        Assert.False(AiGovernanceDefaults.IsPeriod(null));
        Assert.Equal(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), AiGovernanceDefaults.PeriodStart("2026-02"));
        Assert.Throws<ArgumentNullException>(() => AiGovernanceDefaults.PeriodStart(null!));
    }

    [Fact]
    public void Convert_UsesTheReferenceRateBothWays()
    {
        Assert.Equal(100m, AiGovernanceDefaults.Convert(100m, "CHF", "chf"));
        Assert.Equal(94m, AiGovernanceDefaults.Convert(100m, "EUR", "CHF"));
        Assert.Equal(100m, decimal.Round(AiGovernanceDefaults.Convert(94m, "CHF", "EUR"), 6, MidpointRounding.AwayFromZero));
    }

    [Fact]
    public async Task Logger_ChainsTheRecordsOfTheTenant()
    {
        var h = new AiGovernanceHarness();

        var first = await h.AddLogAsync();
        var second = await h.AddLogAsync();

        Assert.Equal(1, first.ChainSequence);
        Assert.Equal(AuditHashChain.Genesis, first.PreviousHash);
        Assert.Equal(2, second.ChainSequence);
        Assert.Equal(first.PayloadHash, second.PreviousHash);
        Assert.Equal(h.TenantId, first.TenantId);
        Assert.Equal(AiGovernanceHarness.Now, first.CreatedAt);
    }

    [Fact]
    public async Task Logger_ContinuesAChainThatAlreadyHasRecords()
    {
        var h = new AiGovernanceHarness();
        var existing = AiAuditLog.Create(h.TenantId, 7, new string('b', 64), new AiAuditEntry { CorrelationId = "old" }, AiGovernanceHarness.Now);
        h.Logs.Items.Add(existing);

        var next = await h.AddLogAsync();

        Assert.Equal(8, next.ChainSequence);
        Assert.Equal(existing.PayloadHash, next.PreviousHash);
        await Assert.ThrowsAsync<ArgumentNullException>(() => h.Logger.RecordAsync(null!, default));
    }

    [Fact]
    public async Task Verify_AcceptsAnEmptyAndAnIntactChain()
    {
        var h = new AiGovernanceHarness();
        var empty = await h.Logger.VerifyAsync(default);
        _ = await h.AddLogAsync();
        _ = await h.AddLogAsync();

        var chain = await h.Logger.VerifyAsync(default);

        Assert.Equal(new AuditChainDto(Valid: true, 0, BrokenAt: null), empty);
        Assert.Equal(new AuditChainDto(Valid: true, 2, BrokenAt: null), chain);
    }

    [Fact]
    public async Task Verify_FindsAWrongLinkAGapAndATamperedRecord()
    {
        var wrongLink = new AiGovernanceHarness();
        _ = await wrongLink.AddLogAsync();
        wrongLink.Logs.Items.Add(AiAuditLog.Create(wrongLink.TenantId, 2, new string('f', 64), new AiAuditEntry { CorrelationId = "forged" }, AiGovernanceHarness.Now));

        var gap = new AiGovernanceHarness();
        _ = await gap.AddLogAsync();
        gap.Logs.Items.Add(AiAuditLog.Create(gap.TenantId, 3, gap.Logs.Items[0].PayloadHash, new AiAuditEntry { CorrelationId = "skipped" }, AiGovernanceHarness.Now));

        var tampered = new AiGovernanceHarness();
        var log = await tampered.AddLogAsync();
        typeof(AiAuditLog).GetProperty(nameof(AiAuditLog.LatencyMs))!.SetValue(log, 999);

        Assert.Equal(new AuditChainDto(Valid: false, 2, 2), await wrongLink.Logger.VerifyAsync(default));
        Assert.Equal(new AuditChainDto(Valid: false, 2, 3), await gap.Logger.VerifyAsync(default));
        Assert.Equal(new AuditChainDto(Valid: false, 1, 1), await tampered.Logger.VerifyAsync(default));
        Assert.False(AuditLogDto.From(log).ContentIntact);
    }

    [Fact]
    public void AddAiGovernance_RegistersTheServices()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddAiGovernance());
        Assert.Throws<ArgumentNullException>(() => AiGovernanceRegistration.AddAiGovernance(null!));
        Assert.Equal(11, services.Count);
    }

    [Fact]
    public void Modules_AreNamedLikeTheLaravelPermissions()
    {
        Assert.Equal("ai_governance", AiGovernanceModule.Name);
        Assert.Equal("ai_governance_self", AiGovernanceModule.SelfService);
    }
}
