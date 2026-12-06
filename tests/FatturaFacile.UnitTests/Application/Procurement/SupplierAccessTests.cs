// <copyright file="SupplierAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequireAsync_ReturnsTheSupplier()
    {
        var supplier = _harness.AddSupplier();

        var found = await Access().RequireAsync(supplier.Id, CancellationToken.None);

        Assert.Same(supplier, found);
    }

    [Fact]
    public async Task RequireAsync_ReturnsALockedSupplierToo()
    {
        var supplier = _harness.AddSupplier(configure: s => s.SetLocked(true));

        Assert.Same(supplier, await Access().RequireAsync(supplier.Id, CancellationToken.None));
    }

    [Fact]
    public async Task RequireAsync_FailsForAnUnknownSupplier()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Access().RequireAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal("supplier_not_found", error.Code);
    }

    [Fact]
    public async Task RequireEditableAsync_ReturnsAnUnlockedSupplier()
    {
        var supplier = _harness.AddSupplier();

        Assert.Same(supplier, await Access().RequireEditableAsync(supplier.Id, CancellationToken.None));
    }

    [Fact]
    public async Task RequireEditableAsync_RefusesALockedSupplier()
    {
        var supplier = _harness.AddSupplier(configure: s => s.SetLocked(true));

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Access().RequireEditableAsync(supplier.Id, CancellationToken.None));

        Assert.Equal("supplier_locked", error.Code);
    }

    [Fact]
    public Task RequireEditableAsync_FailsForAnUnknownSupplier() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => Access().RequireEditableAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task CategoryOfAsync_FindsTheCategoryOfTheSupplier()
    {
        var category = _harness.AddCategory();
        var supplier = _harness.AddSupplier(configure: s => s.SetCategory(category.Id));

        var found = await Access().CategoryOfAsync(supplier, CancellationToken.None);

        Assert.Same(category, found);
    }

    [Fact]
    public async Task CategoryOfAsync_IsNullForASupplierWithoutCategory()
    {
        var supplier = _harness.AddSupplier();

        Assert.Null(await Access().CategoryOfAsync(supplier, CancellationToken.None));
    }

    [Fact]
    public Task CategoryOfAsync_RejectsAMissingSupplier() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Access().CategoryOfAsync(null!, CancellationToken.None));

    [Fact]
    public async Task PresentAsync_MapsTheSupplierWithItsCategory()
    {
        var category = _harness.AddCategory("RAW", "Raw materials");
        var supplier = _harness.AddSupplier(configure: s => s.SetCategory(category.Id));

        var dto = await Access().PresentAsync(supplier, CancellationToken.None);

        Assert.Equal(supplier.Id, dto.Id);
        Assert.Equal("RAW", dto.Category!.Code);
    }

    [Fact]
    public async Task PresentAsync_MapsASupplierWithoutCategory()
    {
        var supplier = _harness.AddSupplier();

        var dto = await Access().PresentAsync(supplier, CancellationToken.None);

        Assert.Null(dto.Category);
    }

    private SupplierAccess Access() => _harness.Service<SupplierAccess>();
}
