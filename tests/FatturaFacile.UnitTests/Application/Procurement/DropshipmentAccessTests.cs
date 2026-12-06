// <copyright file="DropshipmentAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequireAsync_FindsTheDropshipment()
    {
        var (dropship, _, _) = _harness.AddDropshipment();

        var found = await Access().RequireAsync(dropship.Id, CancellationToken.None);

        Assert.Same(dropship, found);
    }

    [Fact]
    public async Task RequireAsync_AnUnknownDropshipmentIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Access().RequireAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(DropshipmentErrors.DropshipmentNotFound, error.Code);
    }

    [Fact]
    public async Task OrderOfAsync_FindsTheSupplierOrder()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        var found = await Access().OrderOfAsync(dropship, CancellationToken.None);

        Assert.Same(order, found);
    }

    [Fact]
    public async Task OrderOfAsync_ADropshipmentWithoutItsOrderIsNotFound()
    {
        var orphan = new FatturaFacile.Domain.Procurement.PurchaseOrderDropship(Guid.NewGuid(), null, "A", "B", "C", "D", "CH");

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Access().OrderOfAsync(orphan, CancellationToken.None));
    }

    [Fact]
    public async Task OrderOfAsync_RefusesAMissingDropshipment() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Access().OrderOfAsync(null!, CancellationToken.None));

    [Theory]
    [InlineData("owner")]
    [InlineData("admin")]
    [InlineData("accountant")]
    [InlineData("cfo")]
    [InlineData("procurement_manager")]
    public async Task RequireVatDecisionAsync_AllowsTheRolesThatDecideOnTaxes(string role)
    {
        _harness.GrantVatRole(role);

        await Access().RequireVatDecisionAsync(CancellationToken.None);

        Assert.Contains(DropshipmentAccess.VatDecisionRoles, r => string.Equals(r, role, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("member")]
    [InlineData("accountant_readonly")]
    [InlineData("external_fiduciary")]
    public async Task RequireVatDecisionAsync_RefusesAnyOtherRole(string role)
    {
        _harness.GrantVatRole(role);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireVatDecisionAsync(CancellationToken.None));

        Assert.Equal(DropshipmentErrors.VatOverrideForbidden, error.Code);
    }

    [Fact]
    public async Task RequireVatDecisionAsync_RefusesAUserWithoutMembership() =>
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireVatDecisionAsync(CancellationToken.None));

    [Fact]
    public async Task RequireVatDecisionAsync_IgnoresTheRoleOfAnotherTenant()
    {
        _harness.Repository<TenantMembership>().Items.Add(new TenantMembership(Guid.NewGuid(), _harness.ActingUser, TenantRoles.Owner));

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireVatDecisionAsync(CancellationToken.None));
    }

    [Fact]
    public async Task RequireVatDecisionAsync_RefusesAnAnonymousCaller()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireVatDecisionAsync(CancellationToken.None));
    }

    [Fact]
    public async Task RequireVatDecisionAsync_RefusesARequestWithoutATenant()
    {
        _harness.GrantVatRole(TenantRoles.Owner);
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireVatDecisionAsync(CancellationToken.None));
    }

    private DropshipmentAccess Access() => _harness.Service<DropshipmentAccess>();
}
