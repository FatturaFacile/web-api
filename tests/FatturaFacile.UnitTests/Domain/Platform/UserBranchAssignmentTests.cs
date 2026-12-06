// <copyright file="UserBranchAssignmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class UserBranchAssignmentTests
{
    [Fact]
    public void Constructor_SetsValues()
    {
        var user = Guid.NewGuid();
        var branch = Guid.NewGuid();

        var assignment = new UserBranchAssignment(user, branch, isDefaultBranch: true, canViewAllBranches: true);

        Assert.Equal(user, assignment.UserId);
        Assert.Equal(branch, assignment.BranchId);
        Assert.True(assignment.IsDefaultBranch);
        Assert.True(assignment.CanViewAllBranches);
        Assert.Null(assignment.TenantId);
    }

    [Fact]
    public void Constructor_Defaults_AreFalse()
    {
        var assignment = new UserBranchAssignment(Guid.NewGuid(), branchId: null);

        Assert.Null(assignment.BranchId);
        Assert.False(assignment.IsDefaultBranch);
        Assert.False(assignment.CanViewAllBranches);
    }

    [Fact]
    public void Constructor_EmptyUser_Throws() =>
        Assert.Equal("userId", Assert.Throws<ArgumentException>(() => new UserBranchAssignment(Guid.Empty, Guid.NewGuid())).ParamName);

    [Fact]
    public void Setters_UpdateFlagsAndTenant()
    {
        var assignment = new UserBranchAssignment(Guid.NewGuid(), Guid.NewGuid());
        var tenant = Guid.NewGuid();

        assignment.SetDefault(isDefault: true);
        assignment.SetViewAllBranches(canViewAll: true);
        assignment.AssignTenant(tenant);

        Assert.True(assignment.IsDefaultBranch);
        Assert.True(assignment.CanViewAllBranches);
        Assert.Equal(tenant, assignment.TenantId);
    }
}
