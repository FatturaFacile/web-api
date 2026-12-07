// <copyright file="MemberTenantScopeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class MemberTenantScopeTests
{
    private readonly Guid _own = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<ICompanyBranchProvider> _companies = new();

    public MemberTenantScopeTests()
    {
        _ = _tenants.SetupGet(t => t.TenantId).Returns(_own);
        _ = _companies.SetupGet(c => c.ActiveCompanyId).Returns(_company);
        _ = _companies.SetupGet(c => c.AllowedCompanyIds).Returns([_company]);
    }

    [Fact]
    public async Task RunAsAsync_ReadsAsTheMemberWithoutCompanyScopeAndRestoresTheCaller()
    {
        var member = Guid.NewGuid();

        var result = await new MemberTenantScope(_tenants.Object, _companies.Object).RunAsAsync(member, () =>
        {
            _tenants.Verify(t => t.SetTenant(member), Times.Once);
            _companies.Verify(c => c.SetCompanyScope(null, null), Times.Once);
            return Task.FromResult(42);
        });

        Assert.Equal(42, result);
        _tenants.Verify(t => t.SetTenant(_own), Times.Once);
        _companies.Verify(c => c.SetCompanyScope(_company, It.Is<IReadOnlyList<Guid>?>(ids => ids != null && ids.Single() == _company)), Times.Once);
    }

    [Fact]
    public async Task RunAsAsync_RestoresTheCallerWhenTheReadFails()
    {
        var scope = new MemberTenantScope(_tenants.Object, _companies.Object);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => scope.RunAsAsync<int>(Guid.NewGuid(), () => throw new InvalidOperationException("boom")));

        _tenants.Verify(t => t.SetTenant(_own), Times.Once);
        _companies.Verify(c => c.SetCompanyScope(_company, It.IsAny<IReadOnlyList<Guid>?>()), Times.Once);
    }

    [Fact]
    public async Task RunAsAsync_RejectsANullRead() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new MemberTenantScope(_tenants.Object, _companies.Object).RunAsAsync<int>(Guid.NewGuid(), null!));
}
