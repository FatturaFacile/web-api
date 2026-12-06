// <copyright file="DropshipmentLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentLoaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task PresentWithMovementsAsync_ListsOnlyTheMovementsOfTheDropshipmentOldestFirst()
    {
        var (dropship, _, line) = _harness.AddDropshipment();
        var (other, _, otherLine) = _harness.AddDropshipment();
        var later = new PurchaseOrderVirtualStockMovement(dropship.Id, line.Id, "out", new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc));
        var earlier = new PurchaseOrderVirtualStockMovement(dropship.Id, line.Id, "in", new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc));
        var foreign = new PurchaseOrderVirtualStockMovement(other.Id, otherLine.Id, "in", new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc));
        _harness.Repository<PurchaseOrderVirtualStockMovement>().Items.Add(later);
        _harness.Repository<PurchaseOrderVirtualStockMovement>().Items.Add(earlier);
        _harness.Repository<PurchaseOrderVirtualStockMovement>().Items.Add(foreign);

        var dto = await _harness.Service<DropshipmentLoader>().PresentWithMovementsAsync(dropship, CancellationToken.None);

        Assert.Equal(["in", "out"], dto.VirtualStockMovements!.Select(m => m.Direction));
    }

    [Fact]
    public async Task PresentWithMovementsAsync_RefusesAMissingDropshipment() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DropshipmentLoader>().PresentWithMovementsAsync(null!, CancellationToken.None));
}
