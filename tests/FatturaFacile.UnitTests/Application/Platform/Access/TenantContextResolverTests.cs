// <copyright file="TenantContextResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class TenantContextResolverTests
{
    private readonly Mock<ITenantResolver> _tenantResolver = new(MockBehavior.Strict);
    private readonly Mock<ICompanyScopeGuard> _companyGuard = new(MockBehavior.Strict);
    private readonly Mock<IBranchScopeResolver> _branchResolver = new(MockBehavior.Strict);
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICompanyBranchProvider> _companyBranchProvider = new();

    [Fact]
    public Task ResolveAsync_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateResolver().ResolveAsync(null!));

    [Fact]
    public async Task ResolveAsync_ActivatesTenantCompanyAndBranchScopesInOrder()
    {
        var userId = Guid.NewGuid();
        var tenant = new Tenant("Acme", "Acme SA");
        var membership = new TenantMembership(tenant.Id, userId, TenantRoles.Accountant);
        var companyId = Guid.NewGuid();
        IReadOnlyList<Guid> allowedCompanies = [companyId];
        var branches = new BranchScope([Guid.NewGuid()], AccessibleBranchIds: null, DefaultBranchId: null);
        var request = new TenantContextRequest
        {
            UserId = userId,
            Method = "GET",
            RequestedCompanyId = companyId.ToString(),
            RequestedBranchId = "branch",
        };
        var sequence = new MockSequence();
        _tenantResolver.InSequence(sequence).Setup(r => r.ResolveAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync((tenant, membership));
        _tenantProvider.InSequence(sequence).Setup(p => p.SetTenant(tenant.Id));
        _companyGuard.InSequence(sequence)
            .Setup(g => g.EvaluateAsync(userId, tenant.Id, request.RequestedCompanyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((companyId, allowedCompanies));
        _companyBranchProvider.InSequence(sequence).Setup(p => p.SetCompanyScope(companyId, allowedCompanies));
        _branchResolver.InSequence(sequence)
            .Setup(b => b.ResolveAsync(userId, TenantRoles.Accountant, "branch", It.IsAny<CancellationToken>()))
            .ReturnsAsync(branches);
        _companyBranchProvider.InSequence(sequence).Setup(p => p.SetBranchScope(branches));

        var context = await CreateResolver().ResolveAsync(request);

        Assert.Same(tenant, context.Tenant);
        Assert.Same(membership, context.Membership);
        Assert.Equal(companyId, context.ActiveCompanyId);
        Assert.Same(branches, context.Branches);
        _tenantProvider.Verify(p => p.SetTenant(tenant.Id), Times.Once);
        _companyBranchProvider.Verify(p => p.SetCompanyScope(companyId, allowedCompanies), Times.Once);
        _companyBranchProvider.Verify(p => p.SetBranchScope(branches), Times.Once);
    }

    private TenantContextResolver CreateResolver() =>
        new(_tenantResolver.Object, _companyGuard.Object, _branchResolver.Object, _tenantProvider.Object, _companyBranchProvider.Object);
}
