// <copyright file="PricingSpecialPriceHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Pricing.SpecialPrices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingSpecialPriceHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Customer = Guid.NewGuid();
    private static readonly Guid Product = Guid.NewGuid();
    private readonly InMemoryRepository<CustomerSpecialPrice> _prices = new();
    private readonly InMemoryRepository<PriceListHistory> _history = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly PriceHistoryRecorder _recorder;

    public PricingSpecialPriceHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        _recorder = new PriceHistoryRecorder(_history, Mock.Of<ICurrentUserService>(), Mock.Of<IDateTimeProvider>());
    }

    [Fact]
    public async Task Save_WithoutId_CreatesThePriceAndRecordsIt()
    {
        var command = new SaveSpecialPriceCommand
        {
            CustomerId = Set<Guid?>(Customer),
            ProductId = Set<Guid?>(Product),
            Currency = Set<string?>("chf"),
            FixedPrice = Set<decimal?>(9.5m),
            DiscountCascade = Set<string?>("10,5+5"),
            DiscountMode = Set<string?>("ADDITIVE"),
            ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 6, 30)),
            Reason = Set<string?>("contract"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var price = Assert.Single(_prices.Added);
        Assert.Equal((Tenant, Customer, Product, "CHF"), (price.TenantId, price.CustomerId, price.ProductId, price.Currency));
        Assert.Equal((9.5m, "10.5+5", "ADDITIVE"), (dto.FixedPrice, dto.DiscountCascade, dto.DiscountMode));
        Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), dto.ValidFrom);
        Assert.Equal(new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc), dto.ValidTo);
        var row = Assert.Single(_history.Added);
        Assert.Equal((price.Id, Product, "contract", 9.5m), (row.CustomerSpecialPriceId, row.ProductId, row.Reason, row.NewPrice));
        Assert.Null(row.PriceListId);
    }

    [Fact]
    public async Task Save_WithAnId_ChangesTheSuppliedFieldsAndRecordsOnlyAPriceChange()
    {
        var price = AddPrice();
        var newCustomer = Guid.NewGuid();

        var repriced = await SaveHandler().Handle(new SaveSpecialPriceCommand(price.Id) { FixedPrice = Set<decimal?>(8m), Reason = Set<string?>("renegotiated") }, CancellationToken.None);
        var moved = await SaveHandler().Handle(new SaveSpecialPriceCommand(price.Id) { CustomerId = Set<Guid?>(newCustomer), Currency = Set<string?>("eur"), ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)) }, CancellationToken.None);

        Assert.Equal(8m, repriced.FixedPrice);
        Assert.Equal((newCustomer, "EUR", Product), (moved.CustomerId, moved.Currency, moved.ProductId));
        Assert.Equal(2, _prices.Updated.Count);
        var row = Assert.Single(_history.Added);
        Assert.Equal((9.5m, 8m, "renegotiated"), (row.OldPrice, row.NewPrice, row.Reason));
    }

    [Fact]
    public async Task Save_WithAnId_CanClearTheFixedPriceAndTheDiscount()
    {
        var price = AddPrice();

        var dto = await SaveHandler().Handle(new SaveSpecialPriceCommand(price.Id) { FixedPrice = Set<decimal?>(null), DiscountCascade = Set<string?>(null), DiscountMode = Set<string?>(null) }, CancellationToken.None);

        Assert.Null(dto.FixedPrice);
        Assert.Null(dto.DiscountCascade);
        Assert.Equal("MULTIPLICATIVE", dto.DiscountMode);
        Assert.Single(_history.Added);
    }

    [Fact]
    public async Task Save_WithAnUnknownId_Fails()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SaveSpecialPriceCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(PricingErrors.SpecialPriceNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsThePrice_OrFails()
    {
        var price = AddPrice();
        var handler = new GetSpecialPriceQueryHandler(_prices);

        var dto = await handler.Handle(new GetSpecialPriceQuery(price.Id), CancellationToken.None);

        Assert.Equal((price.Id, price.CustomerId, price.CreatedAt), (dto.Id, dto.CustomerId, dto.CreatedAt));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSpecialPriceQuery(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal(PricingErrors.SpecialPriceNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesThePriceAndRecordsTheDeletion()
    {
        var price = AddPrice();
        var handler = new DeleteSpecialPriceCommandHandler(_prices, _recorder, _unitOfWork.Object);

        _ = await handler.Handle(new DeleteSpecialPriceCommand(price.Id), CancellationToken.None);

        Assert.Empty(_prices.Items);
        var row = Assert.Single(_history.Added);
        Assert.Equal((9.5m, "deleted"), (row.OldPrice, row.Reason));
        Assert.Null(row.NewPrice);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteSpecialPriceCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByCustomerProductAndCurrency()
    {
        var chf = AddPrice();
        var eur = AddPrice(customer: Guid.NewGuid(), currency: "EUR");
        var handler = new ListSpecialPricesQueryHandler(_prices, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListSpecialPricesQuery(new GridRequest(), null, null, null), CancellationToken.None);
        var byCustomer = await handler.Handle(new ListSpecialPricesQuery(new GridRequest(), eur.CustomerId, null, null), CancellationToken.None);
        var byProduct = await handler.Handle(new ListSpecialPricesQuery(new GridRequest(), null, Guid.NewGuid(), null), CancellationToken.None);
        var byCurrency = await handler.Handle(new ListSpecialPricesQuery(new GridRequest(), null, null, "CHF"), CancellationToken.None);
        var values = await handler.Handle(new ListSpecialPricesQuery(new GridRequest { ValuesColumn = "currency" }, null, null, null), CancellationToken.None);

        Assert.Equal(2, all.Page!.Total);
        Assert.Equal(eur.Id, Assert.Single(byCustomer.Page!.Items).Id);
        Assert.Empty(byProduct.Page!.Items);
        Assert.Equal(chf.Id, Assert.Single(byCurrency.Page!.Items).Id);
        Assert.True(values.IsValues);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private CustomerSpecialPrice AddPrice(Guid? customer = null, string currency = "CHF")
    {
        var price = new CustomerSpecialPrice(customer ?? Customer, Product, currency);
        price.AssignTenant(Tenant);
        price.SetFixedPrice(9.5m);
        price.SetDiscount("10+5", null);
        _prices.Items.Add(price);
        return price;
    }

    private SaveSpecialPriceCommandHandler SaveHandler() => new(_prices, _tenants.Object, _recorder, _unitOfWork.Object);
}
