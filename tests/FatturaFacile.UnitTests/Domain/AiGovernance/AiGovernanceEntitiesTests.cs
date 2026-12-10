// <copyright file="AiGovernanceEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class AiGovernanceEntitiesTests
{
    private static readonly DateTime At = new(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Budget_LevelIsTheMostSpecificScope()
    {
        Assert.Equal(AiTokenBudget.LevelUser, new AiTokenBudget { UserId = Guid.CreateVersion7(), DepartmentId = Guid.CreateVersion7(), FeatureCode = FeatureCodes.Ocr }.Level);
        Assert.Equal(AiTokenBudget.LevelDepartment, new AiTokenBudget { DepartmentId = Guid.CreateVersion7(), FeatureCode = FeatureCodes.Ocr }.Level);
        Assert.Equal(AiTokenBudget.LevelFeature, new AiTokenBudget { FeatureCode = FeatureCodes.Ocr }.Level);
        Assert.Equal(AiTokenBudget.LevelTenant, new AiTokenBudget().Level);
    }

    [Fact]
    public void Budget_StartsMonthlyHardCappedAtEightyPercent()
    {
        var budget = new AiTokenBudget();
        var tenant = Guid.CreateVersion7();

        budget.AssignTenant(tenant);

        Assert.Equal(AiTokenBudget.PeriodMonthly, budget.PeriodType);
        Assert.Equal(80, budget.AlertThresholdPercent);
        Assert.True(budget.HardCapEnabled);
        Assert.Equal("CHF", budget.Currency);
        Assert.Equal(tenant, budget.TenantId);
        Assert.Equal(["CHF", "EUR"], AiTokenBudget.Currencies);
    }

    [Fact]
    public void Ledger_ComputesTheCostAndTheBillingPeriod()
    {
        var tenant = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();

        var row = AiTokenLedger.Create(tenant, new AiTokenLedgerEntry
        {
            FeatureCode = FeatureCodes.Rag,
            Provider = "openai",
            ModelName = "gpt-4o",
            RegionCode = "EU",
            InputTokens = 1500,
            OutputTokens = 500,
            UnitInputCost = 0.002m,
            UnitOutputCost = 0.01m,
            Currency = "eur",
            At = At,
            UserId = user,
            DepartmentId = Guid.CreateVersion7(),
            AuditLogId = Guid.CreateVersion7(),
        });

        Assert.Equal(2000, row.TotalTokens);
        Assert.Equal(0.008m, row.EstimatedCost);
        Assert.Equal("EUR", row.Currency);
        Assert.Equal("2026-06", row.BillingPeriod);
        Assert.Equal(tenant, row.TenantId);
        Assert.Equal(user, row.UserId);
        Assert.NotEqual(Guid.Empty, row.Id);
    }

    [Fact]
    public void Ledger_RefusesAnInvalidEntry()
    {
        Assert.Throws<ArgumentNullException>(() => AiTokenLedger.Create(null, null!));
        Assert.Throws<ArgumentException>(() => AiTokenLedger.Create(null, Valid() with { FeatureCode = " " }));
        Assert.Throws<ArgumentException>(() => AiTokenLedger.Create(null, Valid() with { Provider = string.Empty }));
        Assert.Throws<ArgumentException>(() => AiTokenLedger.Create(null, Valid() with { ModelName = " " }));
        Assert.Throws<ArgumentException>(() => AiTokenLedger.Create(null, Valid() with { Currency = string.Empty }));
        Assert.Throws<ArgumentOutOfRangeException>(() => AiTokenLedger.Create(null, Valid() with { InputTokens = -1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => AiTokenLedger.Create(null, Valid() with { OutputTokens = -1 }));
    }

    [Fact]
    public void Ledger_AssignTenantAndEnsureIdentity()
    {
        var row = AiTokenLedger.Create(null, Valid());
        var id = row.Id;
        var tenant = Guid.CreateVersion7();

        row.AssignTenant(tenant);
        row.EnsureIdentity();
        Assert.Equal(id, row.Id);
        Assert.Equal(tenant, row.TenantId);

        typeof(AiTokenLedger).GetProperty(nameof(AiTokenLedger.Id))!.SetValue(row, Guid.Empty);
        row.EnsureIdentity();
        Assert.NotEqual(Guid.Empty, row.Id);
    }

    [Fact]
    public void Policy_DefaultsAreSafeAndRegionsFallBackToChAndEu()
    {
        var policy = new TenantAiPolicy();
        var tenant = Guid.CreateVersion7();

        policy.AssignTenant(tenant);

        Assert.True(policy.IsAiEnabled);
        Assert.Equal(RedactionModes.Strict, policy.DefaultRedactionMode);
        Assert.Equal(TenantAiPolicy.DefaultVaultTtlSeconds, policy.VaultTtlSeconds);
        Assert.True(policy.RequireHitlForAccounting && policy.RequireHitlForTax && policy.RequireHitlForHr);
        Assert.False(policy.ZeroDataRetentionEnforced);
        Assert.Equal(tenant, policy.TenantId);
        Assert.Equal(["CH", "EU"], policy.AllowedRegionList());
        policy.AllowedRegions = [" ", string.Empty];
        Assert.Equal(["CH", "EU"], policy.AllowedRegionList());
        policy.AllowedRegions = ["GLOBAL", "CH"];
        Assert.Equal(["GLOBAL", "CH"], policy.AllowedRegionList());
        Assert.Equal(["CH", "EU", "GLOBAL"], TenantAiPolicy.Regions);
    }

    [Fact]
    public void Vocabularies_ListTheirValues()
    {
        Assert.Equal(8, AuditStatuses.All.Count);
        Assert.Equal(4, HitlStatuses.All.Count);
        Assert.Equal(4, DataSensitivityClasses.All.Count);
        Assert.Equal(4, ActionCategories.All.Count);
        Assert.Equal(3, RedactionModes.All.Count);
        Assert.Equal(13, PiiEntityTypes.All.Count);
        Assert.Equal(5, FeatureCodes.Features.Count);
        Assert.Equal(6, FeatureCodes.BudgetValues.Count);
        Assert.Contains(FeatureCodes.All, FeatureCodes.BudgetValues);
        Assert.DoesNotContain(FeatureCodes.All, FeatureCodes.Features);
    }

    [Theory]
    [InlineData(AuditStatuses.BlockedBudget, true)]
    [InlineData(AuditStatuses.BlockedOptOut, true)]
    [InlineData(AuditStatuses.BlockedSovereigntyPolicy, true)]
    [InlineData(AuditStatuses.HitlRejected, true)]
    [InlineData(AuditStatuses.Error, true)]
    [InlineData(AuditStatuses.Completed, false)]
    [InlineData(AuditStatuses.PendingHitlApproval, false)]
    [InlineData(AuditStatuses.HitlApproved, false)]
    [InlineData(null, false)]
    public void AuditStatuses_KnowWhichResultsMustNotBeUsed(string? status, bool expected) =>
        Assert.Equal(expected, AuditStatuses.IsBlockedOrFailed(status));

    private static AiTokenLedgerEntry Valid() => new()
    {
        FeatureCode = FeatureCodes.Copilot,
        Provider = "ollama",
        ModelName = "llama3",
        RegionCode = "CH",
        InputTokens = 10,
        OutputTokens = 10,
        Currency = "CHF",
        At = At,
    };
}
