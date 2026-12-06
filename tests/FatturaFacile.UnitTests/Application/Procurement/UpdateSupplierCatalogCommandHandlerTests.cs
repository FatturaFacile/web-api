// <copyright file="UpdateSupplierCatalogCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateSupplierCatalogCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatWereSent()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "PN-1", "Bolt", c => c.SetInternalSku("SKU"));

        var dto = await _harness.Send(new UpdateSupplierCatalogCommand(catalog.Id, new SupplierCatalogInput { Name = Opt.S("Nut"), IsActive = Opt.B(false), LeadTimeDays = Opt.I(21) }));

        Assert.Equal(("PN-1", "Nut", "SKU", false, 21), (dto.SupplierPartNumber, dto.Name, dto.InternalSku, dto.IsActive, dto.LeadTimeDays));
        Assert.Equal(supplier.Id, dto.SupplierId);
    }

    [Fact]
    public async Task Handle_AnExplicitNullUnlinksTheSku()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, configure: c => c.SetInternalSku("SKU"));

        var dto = await _harness.Send(new UpdateSupplierCatalogCommand(catalog.Id, new SupplierCatalogInput { InternalSku = Opt.S(null) }));

        Assert.Null(dto.InternalSku);
    }

    [Fact]
    public async Task Handle_FailsForAMissingEntry() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateSupplierCatalogCommand(Guid.NewGuid(), new SupplierCatalogInput())));
}
