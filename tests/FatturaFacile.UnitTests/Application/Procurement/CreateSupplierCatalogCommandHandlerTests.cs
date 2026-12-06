// <copyright file="CreateSupplierCatalogCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateSupplierCatalogCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesTheEntryInTheTenantWithoutPrices()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierCatalogInput
        {
            SupplierId = ProcurementOpt.G(supplier.Id),
            SupplierPartNumber = Opt.S(" PN-1 "),
            InternalSku = Opt.S("SKU-1"),
            Name = Opt.S("Bolt"),
            Description = Opt.S("Hex"),
            Uom = Opt.S("BOX"),
            LeadTimeDays = Opt.I(14),
            MinimumOrderQuantity = ProcurementOpt.M(5m),
            IsActive = Opt.B(false),
        };

        var dto = await _harness.Send(new CreateSupplierCatalogCommand(input));

        var stored = Assert.Single(_harness.Repository<SupplierCatalog>().Items);
        Assert.Equal((_harness.Tenant, supplier.Id), (stored.TenantId, stored.SupplierId));
        Assert.Equal((stored.Id, "PN-1", "SKU-1", "Bolt", "Hex", "BOX", 14, "5.0000", false), (dto.Id, dto.SupplierPartNumber, dto.InternalSku, dto.Name, dto.Description, dto.Uom, dto.LeadTimeDays, dto.MinimumOrderQuantity, dto.IsActive));
        Assert.Empty(dto.Prices);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AppliesTheDefaultsWhenOptionalFieldsAreAbsent()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierCatalogInput { SupplierId = ProcurementOpt.G(supplier.Id), SupplierPartNumber = Opt.S("PN-2"), Name = Opt.S("Nut") };

        var dto = await _harness.Send(new CreateSupplierCatalogCommand(input));

        Assert.Equal(("PCE", 7, "1.0000", true), (dto.Uom, dto.LeadTimeDays, dto.MinimumOrderQuantity, dto.IsActive));
        Assert.Null(dto.InternalSku);
    }
}
