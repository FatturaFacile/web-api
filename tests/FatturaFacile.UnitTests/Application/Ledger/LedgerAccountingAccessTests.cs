// <copyright file="LedgerAccountingAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerAccountingAccessTests
{
    private readonly LedgerHarness _harness = new();

    [Theory]
    [InlineData(TenantRoles.Owner)]
    [InlineData(TenantRoles.Admin)]
    [InlineData(TenantRoles.Accountant)]
    public async Task EnsureAsync_AcceptsTheAccountingRoles(string role)
    {
        _ = _harness.AddMembership(role);

        Assert.Null(await Record.ExceptionAsync(() => _harness.Access.EnsureAsync(CancellationToken.None)));
    }

    [Theory]
    [InlineData("*")]
    [InlineData("gl.*")]
    [InlineData("gl.journals.post")]
    public async Task EnsureAsync_AcceptsAMemberWithAnAccountingGrant(string grant)
    {
        _ = _harness.AddMembership(TenantRoles.Member, "other", grant);

        Assert.Null(await Record.ExceptionAsync(() => _harness.Access.EnsureAsync(CancellationToken.None)));
    }

    [Theory]
    [InlineData(TenantRoles.Member)]
    [InlineData(TenantRoles.AccountantReadonly)]
    public async Task EnsureAsync_RefusesAnyOtherRole(string role)
    {
        _ = _harness.AddMembership(role, "something.else");

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Access.EnsureAsync(CancellationToken.None));

        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, error.Code);
    }

    [Fact]
    public Task EnsureAsync_RefusesAUserWithoutAMembership() =>
        Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Access.EnsureAsync(CancellationToken.None));

    [Fact]
    public Task EnsureAsync_RefusesAnAnonymousCaller()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Access.EnsureAsync(CancellationToken.None));
    }

    [Fact]
    public Task EnsureAsync_RefusesACallerWithoutATenant()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Access.EnsureAsync(CancellationToken.None));
    }
}
