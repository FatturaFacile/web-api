// <copyright file="CreateDropshipmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateDropshipmentCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_OrdersEveryItemOfTheSalesOrderFromTheSupplier()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m), ("Gadget", 2m));

        var dto = await Create(_harness.DropshipInput(sales, supplier));

        var order = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal((order.Id, sales.Id, "pending"), (dto.PurchaseOrderId, dto.SalesOrderId, dto.Status));
        Assert.Equal((true, sales.Id, "dropship", "sales_order", supplier.Id, "CHF"), (order.IsDropship, order.SalesOrderId, order.OrderType, order.SourceType, order.SupplierId, order.Currency));
        Assert.Equal(sales.Id.ToString(), order.SourceId);
        var lines = _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber).ToList();
        var items = _harness.Repository<SalesOrderItem>().Items.OrderBy(i => i.Position).ToList();
        Assert.Equal(items.Select(i => (Guid?)i.Id), lines.Select(l => l.SalesOrderLineId));
        Assert.Equal(items.Select(i => (Guid?)i.Id), lines.Select(l => l.SourceLineId));
        Assert.Equal([5m, 2m], lines.Select(l => l.QuantityOrdered));
        Assert.Equal(["Widget", "Gadget"], lines.Select(l => l.Description));
        Assert.All(lines, l => Assert.Equal(new DateOnly(2026, 12, 8), l.ExpectedDeliveryDate));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_StoresTheRecipientAndTheVatTreatment()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");

        var dto = await Create(_harness.DropshipInput(sales, supplier));

        Assert.Equal(("Final Customer", "Via Roma", "1", "6900", "Lugano", "TI", "CH", "+41 91", "a@b.ch", "Back door"), (dto.RecipientName, dto.RecipientStreet, dto.RecipientHouseNumber, dto.RecipientPostalCode, dto.RecipientCity, dto.RecipientRegion, dto.RecipientCountryCode, dto.RecipientPhone, dto.RecipientEmail, dto.DeliveryNotes));
        Assert.Equal((DropshipVatSchemes.OutOfScope, "auto", "IT", "CH", "IT"), (dto.VatScheme, dto.VatSchemeSource, dto.VatBuyerCountry, dto.VatSupplierCountry, dto.VatCustomerCountry));
        Assert.Null(dto.VirtualStockMovements);
        var order = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        using var address = JsonDocument.Parse(order.ShippingAddress);
        Assert.Equal(("Final Customer", "CH", "Lugano"), (address.RootElement.GetProperty("name").GetString(), address.RootElement.GetProperty("country_code").GetString(), address.RootElement.GetProperty("city").GetString()));
    }

    [Fact]
    public async Task Handle_ADeliveryToTheCountryOfTheBuyerFromAForeignSupplierIsAnImport()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT");

        var dto = await Create(_harness.DropshipInput(sales, supplier, "it"));

        Assert.Equal((DropshipVatSchemes.Import, true, false), (dto.VatScheme, dto.VatImport, dto.VatRequiresForeignRegistration));
    }

    [Fact]
    public async Task Handle_JournalsTheOrderAndTheDropshipment()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();

        _ = await Create(_harness.DropshipInput(sales, supplier));

        Assert.Equal(["created", "dropship_created"], _harness.Events.Select(e => e.Name));
        Assert.Equal("Final Customer", _harness.Events[1].Payload!["recipient"]);
    }

    [Fact]
    public async Task Handle_TheRecipientNameDefaultsToTheCustomerOfTheSalesOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);

        var dto = await Create(input with { DeliveryAddress = input.DeliveryAddress! with { Name = null } });

        Assert.Equal("Customer SA", dto.RecipientName);
    }

    [Fact]
    public async Task Handle_ARepeatedRequestReturnsTheExistingDropshipment()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);

        var first = await Create(input);
        var second = await Create(input);

        Assert.Equal(first.Id, second.Id);
        _ = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        _ = Assert.Single(_harness.Repository<PurchaseOrderDropship>().Items);
    }

    [Fact]
    public async Task Handle_ACancelledOrderIsOrderedAgain()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);
        var first = await Create(input);
        ProcurementHarness.ForceStatus(_harness.Repository<PurchaseOrder>().Items.Single(), PurchaseOrderStatus.Cancelled);

        var second = await Create(input);

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, _harness.Repository<PurchaseOrder>().Items.Count);
    }

    [Fact]
    public async Task Handle_AnExistingOrderWithoutItsDropshipmentIsNotFound()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);
        _ = await Create(input);
        _harness.Repository<PurchaseOrderDropship>().Items.Clear();

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Create(input));

        Assert.Equal(DropshipmentErrors.DropshipmentNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_TheLastLineOfAnItemWins()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var item = _harness.Repository<SalesOrderItem>().Items.Single();
        var input = _harness.DropshipInput(sales, supplier) with
        {
            Lines = [new DropshipLineInput { SalesOrderItemId = item.Id, UnitPrice = 10m }, new DropshipLineInput { SalesOrderItemId = item.Id, UnitPrice = 12m, Uom = "BOX", BaseUom = "PCE", UomConversionFactor = 2m }],
            ExpectedDeliveryDate = new DateOnly(2026, 12, 31),
        };

        _ = await Create(input);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal((12m, "BOX", new DateOnly(2026, 12, 31)), (line.UnitPrice, line.Uom, line.ExpectedDeliveryDate));
    }

    [Fact]
    public async Task Handle_OnlyTheRequestedItemsAreOrdered()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m), ("Gadget", 2m));
        var gadget = _harness.Repository<SalesOrderItem>().Items.Single(i => i.Position == 1);
        var input = _harness.DropshipInput(sales, supplier) with { Lines = [new DropshipLineInput { SalesOrderItemId = gadget.Id, UnitPrice = 3m }] };

        _ = await Create(input);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(("Gadget", gadget.Id), (line.Description, line.SalesOrderLineId));
    }

    [Fact]
    public async Task Handle_ASalesOrderThatIsNotADropshipOrderIsRefused()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder(dropship: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(_harness.DropshipInput(sales, supplier)));

        Assert.Equal(["sales_order_id"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AnUnknownSalesOrderIsRefused()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier) with { SalesOrderId = Guid.NewGuid() };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input));

        Assert.Equal(["sales_order_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AnItemOfAnotherSalesOrderIsRefused()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier) with { Lines = [new DropshipLineInput { SalesOrderItemId = Guid.NewGuid(), UnitPrice = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_ASalesOrderWithoutItemsHasNothingToOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        _harness.Repository<SalesOrderItem>().Items.Clear();
        var input = _harness.DropshipInput(sales, supplier) with { Lines = null };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_ALineWithoutAPriceIsRefused()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier) with { Lines = null };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input));

        Assert.Equal(["lines.0.unit_price"], error.Errors.Keys);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("street")]
    [InlineData("postal_code")]
    [InlineData("city")]
    [InlineData("country_code")]
    public async Task Handle_AnIncompleteAddressIsRefused(string missing)
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);
        var address = missing switch
        {
            "street" => input.DeliveryAddress! with { Street = " " },
            "postal_code" => input.DeliveryAddress! with { PostalCode = null },
            "city" => input.DeliveryAddress! with { City = string.Empty },
            _ => input.DeliveryAddress! with { CountryCode = null },
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Create(input with { DeliveryAddress = address }));

        Assert.Equal(["delivery_address." + missing], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AnUnknownSupplierIsNotFound()
    {
        var sales = _harness.AddDropshipSalesOrder();
        var supplier = _harness.AddSupplier();
        var input = _harness.DropshipInput(sales, supplier) with { SupplierId = Guid.NewGuid() };

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Create(input));
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<CreateDropshipmentCommand, DropshipmentDto>().Handle(null!, CancellationToken.None));

    private Task<DropshipmentDto> Create(DropshipmentInput input) => _harness.Send(new CreateDropshipmentCommand(input));
}
