// <copyright file="AddSupplierPriceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AddSupplierPriceCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AddsAPriceWithTheDefaultCurrencyAndBreak()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);

        var dto = await _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-01-01")));

        var stored = Assert.Single(_harness.Repository<SupplierPriceList>().Items);
        Assert.Equal((_harness.Tenant, catalog.Id), (stored.TenantId, stored.SupplierCatalogId));
        Assert.Equal(("EUR", "1.0000", "4.5000"), (dto.Currency, dto.MinQuantity, dto.UnitPrice));
        Assert.Null(dto.ValidTo);
    }

    [Fact]
    public async Task Handle_NormalizesTheCurrency()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);

        var dto = await _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-01-01", "2026-06-30", 10m, " chf ")));

        Assert.Equal(("CHF", "10.0000", TestDays.Of("2026-06-30")), (dto.Currency, dto.MinQuantity, dto.ValidTo));
    }

    [Fact]
    public async Task Handle_RefusesAnOverlapOfTheSameBreakAndCurrency()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 5m, "2026-01-01", "2026-06-30");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-06-30"))));

        Assert.Contains("valid_from", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AllowsTheSamePeriodForAnotherBreakCurrencyOrAfterTheEnd()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 5m, "2026-01-01", "2026-06-30");

        _ = await _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-01-01", min: 10m)));
        _ = await _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-01-01", currency: "CHF")));
        _ = await _harness.Send(new AddSupplierPriceCommand(catalog.Id, Input("2026-07-01")));

        Assert.Equal(4, _harness.Repository<SupplierPriceList>().Items.Count);
    }

    [Fact]
    public async Task Handle_FailsForAMissingEntry() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new AddSupplierPriceCommand(Guid.NewGuid(), Input("2026-01-01"))));

    private static SupplierPriceInput Input(string from, string? to = null, decimal? min = null, string? currency = null) => new()
    {
        Currency = Opt.S(currency),
        MinQuantity = ProcurementOpt.M(min),
        UnitPrice = ProcurementOpt.M(4.5m),
        ValidFrom = ProcurementOpt.Day(from),
        ValidTo = ProcurementOpt.Day(to),
    };
}
