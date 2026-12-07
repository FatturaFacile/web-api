// <copyright file="ConsolidationTenantDirectoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationTenantDirectoryTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void ActiveTenantId_IsTheActiveTenant() =>
        Assert.Equal(_harness.Parent.Id, _harness.Directory.ActiveTenantId);

    [Fact]
    public async Task IsAccessibleAsync_AcceptsTheActiveTenantAndOneTheUserBelongsTo()
    {
        Assert.True(await _harness.Directory.IsAccessibleAsync(_harness.Parent.Id, CancellationToken.None));
        Assert.True(await _harness.Directory.IsAccessibleAsync(_harness.Subsidiary.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IsAccessibleAsync_RefusesAnUnknownTenantAndOneWithoutMembership()
    {
        Assert.False(await _harness.Directory.IsAccessibleAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.False(await _harness.Directory.IsAccessibleAsync(_harness.Outsider.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IsAccessibleAsync_RefusesASuspendedMembership()
    {
        _harness.Memberships.Items.Single().Suspend(DateTime.UtcNow);

        Assert.False(await _harness.Directory.IsAccessibleAsync(_harness.Subsidiary.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IsAccessibleAsync_RefusesAnotherTenantWhenNobodyIsSignedIn()
    {
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.False(await _harness.Directory.IsAccessibleAsync(_harness.Subsidiary.Id, CancellationToken.None));
        Assert.True(await _harness.Directory.IsAccessibleAsync(_harness.Parent.Id, CancellationToken.None));
    }

    [Fact]
    public async Task NamesAsync_ReadsTheNamesOfTheTenantsThatExist()
    {
        var names = await _harness.Directory.NamesAsync([_harness.Parent.Id, _harness.Subsidiary.Id, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal(2, names.Count);
        Assert.Equal("Acme", names[_harness.Parent.Id]);
        Assert.Equal("Subsidiary", names[_harness.Subsidiary.Id]);
    }

    [Fact]
    public async Task NamesAsync_ReturnsNothingForNoTenants() =>
        Assert.Empty(await _harness.Directory.NamesAsync([], CancellationToken.None));

    [Fact]
    public async Task NamesAsync_RejectsANullList() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Directory.NamesAsync(null!, CancellationToken.None));
}
