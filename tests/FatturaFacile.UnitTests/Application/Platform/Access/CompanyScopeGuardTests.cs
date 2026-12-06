// <copyright file="CompanyScopeGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class CompanyScopeGuardTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly InMemoryRepository<RoleAssignment> _assignments = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("default")]
    public async Task EvaluateAsync_NoAssignmentsAndNoRequest_IsUnrestricted(string? requested)
    {
        var (active, allowed) = await CreateGuard().EvaluateAsync(_userId, _tenantId, requested);

        Assert.Null(active);
        Assert.Null(allowed);
    }

    [Fact]
    public async Task EvaluateAsync_InvalidCompanyId_IsBadRequest()
    {
        var exception = await Assert.ThrowsAsync<BadRequestException>(() => CreateGuard().EvaluateAsync(_userId, _tenantId, " acme "));

        Assert.Equal(AccessCodes.InvalidCompanyId, exception.Code);
        Assert.Equal("acme", exception.Parameters["company_id"]);
    }

    [Fact]
    public async Task EvaluateAsync_TenantWideAssignment_AllowsAnyCompany()
    {
        var requested = Guid.NewGuid();
        Assign(companyId: null);
        Assign(Guid.NewGuid());

        var (active, allowed) = await CreateGuard().EvaluateAsync(_userId, _tenantId, requested.ToString());

        Assert.Equal(requested, active);
        Assert.Null(allowed);
    }

    [Fact]
    public async Task EvaluateAsync_ScopedAssignments_LimitAllowedCompanies()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        Assign(first);
        Assign(first);
        Assign(second);

        var (active, allowed) = await CreateGuard().EvaluateAsync(_userId, _tenantId, second.ToString());

        Assert.Equal(second, active);
        Assert.Equal([first, second], allowed);
    }

    [Fact]
    public async Task EvaluateAsync_ScopedAssignmentsWithoutRequest_ReturnsAllowedList()
    {
        var company = Guid.NewGuid();
        Assign(company);

        var (active, allowed) = await CreateGuard().EvaluateAsync(_userId, _tenantId, requestedCompanyId: null);

        Assert.Null(active);
        Assert.Equal([company], allowed);
    }

    [Fact]
    public async Task EvaluateAsync_CompanyOutsideScope_IsForbidden()
    {
        Assign(Guid.NewGuid());

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateGuard().EvaluateAsync(_userId, _tenantId, Guid.NewGuid().ToString()));

        Assert.Equal(AccessCodes.CompanyAccessRevoked, exception.Code);
    }

    [Fact]
    public async Task EvaluateAsync_AssignmentsOfOtherUsersOrTenants_AreIgnored()
    {
        var foreignUser = new RoleAssignment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        foreignUser.AssignTenant(_tenantId);
        var foreignTenant = new RoleAssignment(_userId, Guid.NewGuid(), Guid.NewGuid());
        foreignTenant.AssignTenant(Guid.NewGuid());
        _assignments.Items.Add(foreignUser);
        _assignments.Items.Add(foreignTenant);

        var (_, allowed) = await CreateGuard().EvaluateAsync(_userId, _tenantId, Guid.NewGuid().ToString());

        Assert.Null(allowed);
    }

    private void Assign(Guid? companyId)
    {
        var assignment = new RoleAssignment(_userId, Guid.NewGuid(), companyId);
        assignment.AssignTenant(_tenantId);
        _assignments.Items.Add(assignment);
    }

    private CompanyScopeGuard CreateGuard() => new(_assignments);
}
