// <copyright file="BranchScopeResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class BranchScopeResolverTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly InMemoryRepository<UserBranchAssignment> _assignments = new();
    private readonly InMemoryRepository<Branch> _branches = new();

    [Fact]
    public Task ResolveAsync_NullRole_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateResolver().ResolveAsync(_userId, null!, requestedBranchId: null));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("ALL")]
    public async Task ResolveAsync_NoAssignmentsAtAll_IsUnrestricted(string? requested)
    {
        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requested);

        Assert.Equal(BranchScope.Unrestricted, scope);
    }

    [Fact]
    public async Task ResolveAsync_ViewAllAssignment_IsUnrestrictedWithDefault()
    {
        var branch = AddBranch();
        _assignments.Items.Add(new UserBranchAssignment(_userId, branch.Id, isDefaultBranch: true, canViewAllBranches: true));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requestedBranchId: null);

        Assert.Null(scope.AccessibleBranchIds);
        Assert.Null(scope.BranchIds);
        Assert.Equal(branch.Id, scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_ConsolidatedRole_IsUnrestricted()
    {
        _assignments.Items.Add(new UserBranchAssignment(Guid.NewGuid(), AddBranch().Id));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Accountant, requestedBranchId: null);

        Assert.Null(scope.AccessibleBranchIds);
        Assert.Null(scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_MemberWithSingleBranch_UsesItAsDefault()
    {
        var branch = AddBranch();
        _assignments.Items.Add(new UserBranchAssignment(_userId, branch.Id));
        _assignments.Items.Add(new UserBranchAssignment(_userId, branch.Id));
        _assignments.Items.Add(new UserBranchAssignment(_userId, branchId: null));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requestedBranchId: null);

        Assert.Equal([branch.Id], scope.AccessibleBranchIds);
        Assert.Equal([branch.Id], scope.BranchIds);
        Assert.Equal(branch.Id, scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_MemberWithSeveralBranches_UsesFlaggedDefault()
    {
        var first = AddBranch();
        var second = AddBranch();
        _assignments.Items.Add(new UserBranchAssignment(_userId, first.Id));
        _assignments.Items.Add(new UserBranchAssignment(_userId, second.Id, isDefaultBranch: true));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requestedBranchId: null);

        Assert.Equal([first.Id, second.Id], scope.AccessibleBranchIds);
        Assert.Equal(second.Id, scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_MemberWithSeveralBranchesAndNoDefault_HasNoDefault()
    {
        _assignments.Items.Add(new UserBranchAssignment(_userId, AddBranch().Id));
        _assignments.Items.Add(new UserBranchAssignment(_userId, AddBranch().Id));
        _assignments.Items.Add(new UserBranchAssignment(_userId, branchId: null, isDefaultBranch: true));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requestedBranchId: null);

        Assert.Equal(2, scope.AccessibleBranchIds!.Count);
        Assert.Null(scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_MemberWithoutOwnAssignments_SeesNoBranch()
    {
        _assignments.Items.Add(new UserBranchAssignment(Guid.NewGuid(), AddBranch().Id));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, requestedBranchId: null);

        Assert.NotNull(scope.AccessibleBranchIds);
        Assert.Empty(scope.AccessibleBranchIds);
        Assert.Null(scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_RequestedAccessibleBranch_NarrowsScope()
    {
        var first = AddBranch();
        var second = AddBranch();
        _assignments.Items.Add(new UserBranchAssignment(_userId, first.Id, isDefaultBranch: true));
        _assignments.Items.Add(new UserBranchAssignment(_userId, second.Id));

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Member, $" {second.Id} ");

        Assert.Equal([second.Id], scope.BranchIds);
        Assert.Equal([first.Id, second.Id], scope.AccessibleBranchIds);
        Assert.Equal(second.Id, scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_RequestedBranchWithUnrestrictedScope_NarrowsScope()
    {
        var branch = AddBranch();

        var scope = await CreateResolver().ResolveAsync(_userId, TenantRoles.Owner, branch.Id.ToString());

        Assert.Equal([branch.Id], scope.BranchIds);
        Assert.Null(scope.AccessibleBranchIds);
        Assert.Equal(branch.Id, scope.DefaultBranchId);
    }

    [Fact]
    public async Task ResolveAsync_RequestedBranchOutsideScope_IsForbidden()
    {
        var mine = AddBranch();
        var other = AddBranch();
        _assignments.Items.Add(new UserBranchAssignment(_userId, mine.Id));

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateResolver().ResolveAsync(_userId, TenantRoles.Member, other.Id.ToString()));

        Assert.Equal(AccessCodes.ActiveBranchForbidden, exception.Code);
        Assert.Equal(other.Id, exception.Parameters["branch_id"]);
    }

    [Fact]
    public async Task ResolveAsync_RequestedBranchNotAGuid_IsNotFound()
    {
        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => CreateResolver().ResolveAsync(_userId, TenantRoles.Owner, "main"));

        Assert.Equal(AccessCodes.ActiveBranchNotFound, exception.Code);
        Assert.Equal("main", exception.Parameters["branch_id"]);
    }

    [Fact]
    public async Task ResolveAsync_RequestedBranchInactiveOrMissing_IsNotFound()
    {
        var inactive = AddBranch();
        inactive.Deactivate();

        var inactiveError = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => CreateResolver().ResolveAsync(_userId, TenantRoles.Owner, inactive.Id.ToString()));
        var missingError = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => CreateResolver().ResolveAsync(_userId, TenantRoles.Owner, Guid.NewGuid().ToString()));

        Assert.Equal(AccessCodes.ActiveBranchNotFound, inactiveError.Code);
        Assert.Equal(AccessCodes.ActiveBranchNotFound, missingError.Code);
    }

    private Branch AddBranch()
    {
        var branch = new Branch(Guid.NewGuid().ToString("N"), "Branch", BranchType.RetailStore);
        _branches.Items.Add(branch);
        return branch;
    }

    private BranchScopeResolver CreateResolver() => new(_assignments, _branches);
}
