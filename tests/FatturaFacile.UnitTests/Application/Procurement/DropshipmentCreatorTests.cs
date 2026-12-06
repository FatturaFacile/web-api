// <copyright file="DropshipmentCreatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentCreatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task CreateAsync_PlacesTheOrderAndTheDropshipmentOfTheRecipient()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");

        var dropship = await Create(_harness.DropshipInput(sales, supplier));

        var order = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal((order.Id, sales.Id, DropshipStatuses.Pending), (dropship.PurchaseOrderId, dropship.SalesOrderId, dropship.Status));
        Assert.Equal(("Final Customer", "Via Roma", "Lugano", "CH", _harness.Tenant), (dropship.RecipientName, dropship.RecipientStreet, dropship.RecipientCity, dropship.RecipientCountryCode, dropship.TenantId));
        Assert.Equal(("1", "TI", "+41 91", "a@b.ch", "Back door"), (dropship.RecipientHouseNumber, dropship.RecipientRegion, dropship.RecipientPhone, dropship.RecipientEmail, dropship.DeliveryNotes));
        Assert.Contains(dropship, _harness.Repository<PurchaseOrderDropship>().Items);
    }

    [Fact]
    public async Task CreateAsync_StoresTheVatTreatmentAsAutomatic()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");

        var dropship = await Create(_harness.DropshipInput(sales, supplier));

        Assert.NotNull(dropship.VatScheme);
        Assert.Equal(DropshipVatSchemes.SourceAuto, dropship.VatSchemeSource);
    }

    [Fact]
    public async Task CreateAsync_JournalsTheCreationOnTheOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");

        var dropship = await Create(_harness.DropshipInput(sales, supplier));

        var (_, id, _, payload) = Assert.Single(_harness.Events, e => string.Equals(e.Name, "dropship_created", StringComparison.Ordinal));
        Assert.Equal((dropship.PurchaseOrderId, sales.Id, "Final Customer"), (id, payload!["sales_order_id"], payload["recipient"]));
    }

    [Fact]
    public async Task CreateAsync_ASecondRequestReturnsTheExistingDropshipment()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");
        var input = _harness.DropshipInput(sales, supplier);

        var first = await Create(input);
        var second = await Create(input);

        Assert.Same(first, second);
        _ = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        _ = Assert.Single(_harness.Repository<PurchaseOrderDropship>().Items);
    }

    [Fact]
    public async Task CreateAsync_RefusesAnUnknownSalesOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");
        var input = _harness.DropshipInput(sales, supplier) with { SalesOrderId = Guid.NewGuid() };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input));

        Assert.Equal(["sales_order_id"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
    }

    [Fact]
    public async Task CreateAsync_RefusesASalesOrderThatIsNotADropshipOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", dropship: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(_harness.DropshipInput(sales, supplier)));

        Assert.Equal(["sales_order_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DropshipmentCreator>().CreateAsync(null!, CancellationToken.None));

    private Task<PurchaseOrderDropship> Create(DropshipmentInput input) =>
        _harness.Service<DropshipmentCreator>().CreateAsync(input, CancellationToken.None);
}
