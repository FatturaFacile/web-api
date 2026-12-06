// <copyright file="RoleAssignmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class RoleAssignmentTests
{
    [Fact]
    public void Constructor_SetsValues()
    {
        var user = Guid.NewGuid();
        var role = Guid.NewGuid();
        var company = Guid.NewGuid();

        var assignment = new RoleAssignment(user, role, company);

        Assert.Equal(user, assignment.UserId);
        Assert.Equal(role, assignment.RoleId);
        Assert.Equal(company, assignment.CompanyId);
        Assert.Null(assignment.TenantId);
    }

    [Fact]
    public void Constructor_WithoutCompany_IsTenantWide() =>
        Assert.Null(new RoleAssignment(Guid.NewGuid(), Guid.NewGuid()).CompanyId);

    [Fact]
    public void Constructor_EmptyUser_Throws()
    {
        var exception = Assert.Throws<ArgumentException>(() => new RoleAssignment(Guid.Empty, Guid.NewGuid()));

        Assert.Equal("userId", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptyRole_Throws()
    {
        var exception = Assert.Throws<ArgumentException>(() => new RoleAssignment(Guid.NewGuid(), Guid.Empty));

        Assert.Equal("roleId", exception.ParamName);
    }

    [Fact]
    public void AssignTenant_SetsTenant()
    {
        var assignment = new RoleAssignment(Guid.NewGuid(), Guid.NewGuid());
        var tenant = Guid.NewGuid();

        assignment.AssignTenant(tenant);

        Assert.Equal(tenant, assignment.TenantId);
    }
}
