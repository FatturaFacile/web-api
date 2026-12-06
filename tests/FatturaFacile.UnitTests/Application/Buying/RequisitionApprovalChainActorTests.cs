// <copyright file="RequisitionApprovalChainActorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionApprovalChainActorTests
{
    [Fact]
    public void AllowsActor_AUserTierNamesOneMember()
    {
        var member = Guid.NewGuid();
        var tier = new ApprovalTier(1, ApproverTypes.User, member.ToString(), "Member", ThresholdMin: null);

        Assert.True(RequisitionApprovalChain.AllowsActor(member, TenantRoles.Member, tier));
        Assert.False(RequisitionApprovalChain.AllowsActor(Guid.NewGuid(), TenantRoles.Owner, tier));
        Assert.False(RequisitionApprovalChain.AllowsActor(actorId: null, TenantRoles.Owner, tier));
    }

    [Fact]
    public void AllowsActor_AUserTierWithAnUnreadableIdentifierAllowsNobody()
    {
        var tier = new ApprovalTier(1, ApproverTypes.User, "not-a-guid", "Member", ThresholdMin: null);

        Assert.False(RequisitionApprovalChain.AllowsActor(Guid.NewGuid(), TenantRoles.Owner, tier));
    }

    [Theory]
    [InlineData(TenantRoles.Owner, true)]
    [InlineData(TenantRoles.Admin, false)]
    [InlineData("ceo", true)]
    [InlineData(null, false)]
    public void AllowsActor_ARoleTierFollowsTheRoleRules(string? role, bool expected)
    {
        var tier = new ApprovalTier(3, ApproverTypes.Role, "cfo", "CFO", ThresholdMin: null);

        Assert.Equal(expected, RequisitionApprovalChain.AllowsActor(Guid.NewGuid(), role, tier));
    }

    [Fact]
    public void AllowsActor_NullTier_Throws() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionApprovalChain.AllowsActor(Guid.NewGuid(), TenantRoles.Owner, null!));

    [Theory]
    [InlineData("division_director", TenantRoles.Admin, true)]
    [InlineData("division_director", "purchasing", false)]
    [InlineData("department_manager", "procurement_manager", true)]
    [InlineData("accountant", TenantRoles.Owner, true)]
    [InlineData("accountant", TenantRoles.Admin, false)]
    [InlineData("accountant", "ACCOUNTANT", true)]
    public void Allows_EscalatesEachTierToTheRolesAboveIt(string approver, string role, bool expected)
    {
        var tier = new ApprovalTier(1, ApproverTypes.Role, approver, "Tier", ThresholdMin: null);

        Assert.Equal(expected, RequisitionApprovalChain.Allows(role, tier));
    }

    [Fact]
    public void Serialize_RoundTripsTheTiersOfAMatrix()
    {
        IReadOnlyList<ApprovalTier> tiers = [new(2, ApproverTypes.Role, "admin", "Admin", ThresholdMin: null), new(1, ApproverTypes.User, "u", "U", 5m)];

        var read = RequisitionApprovalChain.Read(RequisitionApprovalChain.Serialize(tiers));

        Assert.Equal([1, 2], read.Select(t => t.Level));
        Assert.Equal(5m, read[0].ThresholdMin);
        Assert.Null(read[1].ThresholdMin);
    }
}
