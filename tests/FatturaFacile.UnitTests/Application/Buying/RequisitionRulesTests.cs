// <copyright file="RequisitionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionRulesTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(999.99, 1)]
    [InlineData(1000, 2)]
    [InlineData(10000, 2)]
    [InlineData(10000.01, 3)]
    public void Resolve_PicksEveryTierReached(double amount, int expectedTiers) =>
        Assert.Equal(expectedTiers, RequisitionApprovalChain.Resolve(Math.Round((decimal)amount, 8, MidpointRounding.ToEven)).Count);

    [Fact]
    public void SerializedChain_RoundTripsInLevelOrder()
    {
        var tiers = RequisitionApprovalChain.Resolve(20000m);

        var read = RequisitionApprovalChain.Read(RequisitionApprovalChain.Serialize(tiers));

        Assert.Equal([1, 2, 3], read.Select(t => t.Level));
        Assert.Empty(RequisitionApprovalChain.Read(null));
    }

    [Theory]
    [InlineData(TenantRoles.Owner, 3, true)]
    [InlineData(TenantRoles.Admin, 2, true)]
    [InlineData(TenantRoles.Admin, 3, false)]
    [InlineData("purchasing", 1, true)]
    [InlineData("purchasing", 2, false)]
    [InlineData("ceo", 3, true)]
    [InlineData(null, 1, false)]
    public void Allows_MapsTenantRolesToTiers(string? role, int level, bool expected)
    {
        var tier = RequisitionApprovalChain.Resolve(20000m).Single(t => t.Level == level);

        Assert.Equal(expected, RequisitionApprovalChain.Allows(role, tier));
    }

    [Fact]
    public void Allows_NullTier_Throws() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionApprovalChain.Allows("owner", null!));

    [Theory]
    [InlineData("draft", false, true)]
    [InlineData("approved", false, false)]
    public void IsEditable_FollowsTheStatus(string status, bool legacy, bool expected) =>
        Assert.Equal(expected, RequisitionStatuses.IsEditable(status, legacy));

    [Fact]
    public void Convertible_AndQuotable_FollowTheStatus()
    {
        Assert.True(RequisitionStatuses.IsConvertible(RequisitionStatuses.Approved));
        Assert.True(RequisitionStatuses.IsConvertible(RequisitionStatuses.PartiallyConverted));
        Assert.False(RequisitionStatuses.IsConvertible(RequisitionStatuses.Draft));
        Assert.True(RequisitionStatuses.IsQuotable(RequisitionStatuses.Sourcing));
        Assert.False(RequisitionStatuses.IsQuotable(RequisitionStatuses.Cancelled));
    }

    [Fact]
    public void StatusMatch_IsOrdinalAndNullSafe()
    {
        Assert.True(StatusMatch.Is("draft", "draft"));
        Assert.False(StatusMatch.Is("Draft", "draft"));
        Assert.True(StatusMatch.In("b", "a", "b"));
        Assert.False(StatusMatch.In(null, "a"));
    }
}
