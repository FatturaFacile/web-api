// <copyright file="BranchScopeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class BranchScopeTests
{
    [Fact]
    public void Unrestricted_AllowsEveryBranch()
    {
        var scope = BranchScope.Unrestricted;

        Assert.Null(scope.BranchIds);
        Assert.Null(scope.AccessibleBranchIds);
        Assert.Null(scope.DefaultBranchId);
        Assert.True(scope.CanAccess(Guid.NewGuid()));
    }

    [Fact]
    public void CanAccess_RestrictedScope_ChecksMembership()
    {
        var allowed = Guid.NewGuid();
        var scope = new BranchScope([allowed], [allowed], allowed);

        Assert.True(scope.CanAccess(allowed));
        Assert.False(scope.CanAccess(Guid.NewGuid()));
    }

    [Fact]
    public void CanAccess_EmptyScope_DeniesEverything() =>
        Assert.False(new BranchScope([], [], DefaultBranchId: null).CanAccess(Guid.NewGuid()));
}
