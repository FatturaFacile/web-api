// <copyright file="CorporateActorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class CorporateActorTests
{
    private static readonly Guid A = Guid.NewGuid();
    private static readonly Guid B = Guid.NewGuid();

    [Fact]
    public void Administrator_ReachesEveryCompany()
    {
        var actor = Actor(administrator: true, scope: null);

        Assert.Null(actor.ReachableCompanyIds());
        Assert.True(actor.CanReach(B));
        Assert.True(actor.Allows(CompanyPermissions.MembersManage, B));
        Assert.True(actor.Allows(CompanyPermissions.CompaniesView, companyId: null));
    }

    [Fact]
    public void Administrator_IsNarrowedByTheCompanyScope()
    {
        var actor = Actor(administrator: true, scope: [A]);

        Assert.Equal([A], actor.ReachableCompanyIds());
        Assert.False(actor.CanReach(B));
        Assert.False(actor.Allows(CompanyPermissions.CompaniesView, B));
    }

    [Theory]
    [InlineData(CompanyRoles.CompanyAdmin, CompanyPermissions.CompaniesManage, true)]
    [InlineData(CompanyRoles.Accountant, CompanyPermissions.IntercompanyManage, true)]
    [InlineData(CompanyRoles.Accountant, CompanyPermissions.CompaniesManage, false)]
    [InlineData(CompanyRoles.Viewer, CompanyPermissions.CompaniesView, true)]
    [InlineData(CompanyRoles.Viewer, CompanyPermissions.IntercompanyManage, false)]
    [InlineData("unknown", CompanyPermissions.CompaniesView, false)]
    public void Member_HoldsThePermissionsOfTheRole(string role, string permission, bool allowed)
    {
        var actor = Actor(administrator: false, scope: null, new CompanyMember { CompanyId = A, Role = role });

        Assert.Equal(allowed, actor.Allows(permission, A));
        Assert.Equal(allowed, actor.Allows(permission, companyId: null));
        Assert.False(actor.Allows(permission, B));
        Assert.Equal([A], actor.ReachableCompanyIds());
    }

    [Theory]
    [InlineData("*")]
    [InlineData("companies.*")]
    [InlineData(CompanyPermissions.CompaniesManage)]
    public void Member_HoldsTheExtraPermissions(string permission)
    {
        var actor = Actor(administrator: false, scope: null, new CompanyMember { CompanyId = A, Permissions = [permission] });

        Assert.True(actor.Allows(CompanyPermissions.CompaniesManage, A));
    }

    [Fact]
    public void Require_MissingPermission_Throws()
    {
        var exception = Assert.Throws<ForbiddenAccessException>(() => Actor(administrator: false, scope: null).Require(CompanyPermissions.CompaniesView, A));

        Assert.Equal("company_permission_denied", exception.Code);
    }

    private static CorporateActor Actor(bool administrator, IReadOnlyList<Guid>? scope, params CompanyMember[] grants) =>
        new(Guid.NewGuid(), Guid.NewGuid(), administrator, grants, scope);
}
