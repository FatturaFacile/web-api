// <copyright file="ApprovalMatrixTierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ApprovalMatrixTierTests
{
    [Fact]
    public void New_TrimsTheApproverAndAppliesTheDefaults()
    {
        var matrix = Guid.NewGuid();

        var tier = new ApprovalMatrixTier(matrix, 2, ApproverTypes.Role, " accountant ");

        Assert.Equal((matrix, 2, "role", "accountant"), (tier.ApprovalMatrixId, tier.TierLevel, tier.ApproverType, tier.ApproverValue));
        Assert.Equal(("and_parallel", true), (tier.ApprovalType, tier.ThresholdMinInclusive));
        Assert.Null(tier.ThresholdMin);
        Assert.Null(tier.ThresholdMax);
        Assert.Null(tier.Currency);
    }

    [Fact]
    public void New_RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentException>(() => new ApprovalMatrixTier(Guid.Empty, 1, "role", "x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApprovalMatrixTier(Guid.NewGuid(), 0, "role", "x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApprovalMatrixTier(Guid.NewGuid(), 21, "role", "x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApprovalMatrixTier(Guid.NewGuid(), 1, "group", "x"));
        Assert.Throws<ArgumentException>(() => new ApprovalMatrixTier(Guid.NewGuid(), 1, "role", " "));
    }

    [Fact]
    public void New_AcceptsTheLevelBounds()
    {
        var low = new ApprovalMatrixTier(Guid.NewGuid(), 1, "user", "u");
        var high = new ApprovalMatrixTier(Guid.NewGuid(), 20, "user", "u");

        Assert.Equal((1, 20), (low.TierLevel, high.TierLevel));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var tier = new ApprovalMatrixTier(Guid.NewGuid(), 1, "role", "x");
        var tenant = Guid.NewGuid();

        tier.AssignTenant(tenant);

        Assert.Equal(tenant, tier.TenantId);
    }

    [Fact]
    public void SetThresholds_RoundsAndNormalizesTheCurrency()
    {
        var tier = new ApprovalMatrixTier(Guid.NewGuid(), 1, "role", "x");

        tier.SetThresholds(1000.12345m, 5000m, " chf ");

        Assert.Equal((1000.1235m, 5000m, "CHF"), (tier.ThresholdMin, tier.ThresholdMax, tier.Currency));
    }

    [Fact]
    public void SetThresholds_AcceptsNullsAndAZeroLowerBound()
    {
        var tier = new ApprovalMatrixTier(Guid.NewGuid(), 1, "role", "x");
        tier.SetThresholds(1m, 2m, "EUR");

        tier.SetThresholds(0m, null, null);

        Assert.Equal((0m, null, null), (tier.ThresholdMin, tier.ThresholdMax, tier.Currency));
        tier.SetThresholds(null, null, " ");
        Assert.Null(tier.Currency);
    }

    [Fact]
    public void SetThresholds_RejectsNegativesAndAWrongCurrency()
    {
        var tier = new ApprovalMatrixTier(Guid.NewGuid(), 1, "role", "x");

        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetThresholds(-1m, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetThresholds(null, -1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetThresholds(null, null, "EU"));
    }
}
