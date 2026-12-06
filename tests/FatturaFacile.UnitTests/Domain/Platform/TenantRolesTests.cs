// <copyright file="TenantRolesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantRolesTests
{
    [Fact]
    public void ConsolidatedBranchRoles_ContainsRolesThatSeeEveryBranch() =>
        Assert.Equal(
            [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant, TenantRoles.AccountantReadonly, TenantRoles.ExternalFiduciary],
            TenantRoles.ConsolidatedBranchRoles);

    [Fact]
    public void ConsolidatedBranchRoles_ExcludesMember() =>
        Assert.DoesNotContain(TenantRoles.Member, TenantRoles.ConsolidatedBranchRoles);
}
