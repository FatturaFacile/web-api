// <copyright file="CorporateAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class CorporateAccessTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Company _company = new("ACME", "Acme SA");
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<CompanyMember> _members = new();
    private readonly InMemoryRepository<Company> _companies = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<ICompanyBranchProvider> _scope = new();

    public CorporateAccessTests()
    {
        _companies.Items.Add(_company);
        _ = _currentUser.SetupGet(u => u.UserId).Returns(_userId);
        _ = _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
    }

    [Theory]
    [InlineData(TenantRoles.Owner, true)]
    [InlineData(TenantRoles.Admin, true)]
    [InlineData(TenantRoles.Member, false)]
    public async Task Resolve_OnlyOwnersAndAdminsAreAdministrators(string role, bool administrator)
    {
        Join(role);

        var actor = await Access().ResolveAsync(CancellationToken.None);

        Assert.Equal(administrator, actor.IsAdministrator);
    }

    [Fact]
    public async Task Resolve_NoUser_IsForbidden()
    {
        _ = _currentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().ResolveAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_UnknownActiveCompany_IsNotFound()
    {
        Join(TenantRoles.Owner);
        _ = _scope.SetupGet(s => s.ActiveCompanyId).Returns(Guid.NewGuid());

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => Access().ResolveAsync(CancellationToken.None));

        Assert.Equal("company_not_found", exception.Code);
    }

    [Fact]
    public async Task Resolve_UnreachableActiveCompany_IsForbidden()
    {
        Join(TenantRoles.Member);
        _ = _scope.SetupGet(s => s.ActiveCompanyId).Returns(_company.Id);

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().ResolveAsync(CancellationToken.None));

        Assert.Equal("company_access_revoked", exception.Code);
    }

    [Fact]
    public async Task RequireAdministrator_PlainMember_IsForbidden()
    {
        Join(TenantRoles.Member);
        _members.Items.Add(new CompanyMember { CompanyId = _company.Id, UserId = _userId, Role = CompanyRoles.CompanyAdmin });

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => Access().RequireAdministeredCompanyAsync(_company.Id, CancellationToken.None));
        var company = await Access().RequireCompanyAsync(_company.Id, CompanyPermissions.CompaniesManage, CancellationToken.None);

        Assert.Equal("company_admin_required", exception.Code);
        Assert.Same(_company, company);
    }

    [Fact]
    public async Task CreateCompany_ReservedToAdministrators()
    {
        Join(TenantRoles.Member);
        var command = new CreateCompanyCommand { Code = "NEW", LegalName = "New", AdministratorsOnly = true };
        var unitOfWork = Mock.Of<IUnitOfWork>();

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => new CreateCompanyCommandHandler(_companies, unitOfWork, TestMapper.Create(), Access()).Handle(command, CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new CreateCompanyCommandHandler(_companies, unitOfWork, TestMapper.Create()).Handle(command, CancellationToken.None));
        Assert.Empty(_companies.Added);
    }

    private void Join(string role) => _memberships.Items.Add(new TenantMembership(_tenantId, _userId, role));

    private CorporateAccess Access() => new(_memberships, _members, _companies, _currentUser.Object, _tenants.Object, _scope.Object);
}
