// <copyright file="AddSupplierContractLineCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AddSupplierContractLineCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AddsALineWithTheDefaults()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var dto = await _harness.Send(new AddSupplierContractLineCommand(contract.Id, Input()));

        var stored = Assert.Single(_harness.Repository<SupplierContractLine>().Items);
        Assert.Equal((_harness.Tenant, contract.Id), (stored.TenantId, stored.SupplierContractId));
        Assert.Equal(("Bolts", "PCE", "1.5000", "22.00", "0.0000"), (dto.Description, dto.Uom, dto.UnitPrice, dto.TaxRate, dto.ReleasedQuantity));
        Assert.Null(dto.CommittedQuantity);
        Assert.Null(dto.SupplierCatalogId);
    }

    [Fact]
    public async Task Handle_StoresTheOptionalFieldsAndTheCatalogOfTheSupplier()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);
        var catalog = _harness.AddCatalog(supplier.Id);
        var input = Input("2026-02-01", "2026-06-30", catalog.Id) with
        {
            Uom = Opt.S("BOX"),
            TaxRate = ProcurementOpt.M(7.7m),
            CommittedQuantity = ProcurementOpt.M(100m),
        };

        var dto = await _harness.Send(new AddSupplierContractLineCommand(contract.Id, input));

        Assert.Equal((catalog.Id, "BOX", "7.70", "100.0000", "100.0000", TestDays.Of("2026-06-30")), (dto.SupplierCatalogId, dto.Uom, dto.TaxRate, dto.CommittedQuantity, dto.RemainingQuantity, dto.PriceValidTo));
    }

    [Fact]
    public async Task Handle_RefusesACatalogEntryOfAnotherSupplier()
    {
        var supplier = _harness.AddSupplier("S-1", "One");
        var other = _harness.AddSupplier("S-2", "Two");
        var contract = _harness.AddContract(supplier.Id);
        var foreign = _harness.AddCatalog(other.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AddSupplierContractLineCommand(contract.Id, Input(catalog: foreign.Id))));

        Assert.Equal(["The catalogue entry belongs to another supplier."], error.Errors["supplier_catalog_id"]);
    }

    [Theory]
    [InlineData("2025-12-31", null)]
    [InlineData("2026-02-01", "2027-01-01")]
    public async Task Handle_RefusesAValidityOutsideTheAgreementPeriod(string from, string? to)
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AddSupplierContractLineCommand(contract.Id, Input(from, to))));

        Assert.Equal(["The price validity must stay within the agreement period."], error.Errors["price_valid_from"]);
    }

    [Fact]
    public async Task Handle_AllowsTheBoundsOfTheAgreementPeriod()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var dto = await _harness.Send(new AddSupplierContractLineCommand(contract.Id, Input("2026-01-01", "2026-12-31")));

        Assert.Equal(TestDays.Of("2026-12-31"), dto.PriceValidTo);
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new AddSupplierContractLineCommand(Guid.NewGuid(), Input())));

    private static SupplierContractLineInput Input(string from = "2026-02-01", string? to = null, Guid? catalog = null) => new()
    {
        SupplierCatalogId = ProcurementOpt.G(catalog),
        Description = Opt.S(" Bolts "),
        UnitPrice = ProcurementOpt.M(1.5m),
        PriceValidFrom = ProcurementOpt.Day(from),
        PriceValidTo = ProcurementOpt.Day(to),
    };
}
