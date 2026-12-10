// <copyright file="PricingItemsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingItemsHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid User = Guid.NewGuid();
    private static readonly Guid Product = Guid.NewGuid();
    private readonly InMemoryRepository<PriceList> _lists = new();
    private readonly InMemoryRepository<PriceListItem> _items = new();
    private readonly InMemoryRepository<PriceListHistory> _history = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly PriceHistoryRecorder _recorder;
    private readonly PriceList _list = new("Retail", "CHF");

    public PricingItemsHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(u => u.UserId).Returns(User);
        _recorder = new PriceHistoryRecorder(_history, user.Object, Mock.Of<IDateTimeProvider>());
        _list.AssignTenant(Tenant);
        _lists.Items.Add(_list);
    }

    [Fact]
    public async Task Save_WithoutId_AddsTheItemAndRecordsItInTheHistory()
    {
        var command = new SavePriceListItemCommand(_list.Id)
        {
            Fields = new PriceListItemFields
            {
                ProductId = Set<Guid?>(Product),
                Price = Set<decimal?>(10m),
                MinQuantity = Set<decimal?>(5m),
                MaxQuantity = Set<decimal?>(20m),
                DiscountCascade = Set<string?>("10,5+5"),
                DiscountMode = Set<string?>("ADDITIVE"),
                ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
                ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)),
            },
            Reason = Set<string?>("launch"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var item = Assert.Single(_items.Added);
        Assert.Equal((Tenant, _list.Id, Product), (item.TenantId, item.PriceListId, item.ProductId));
        Assert.Equal((10m, 5m, 20m, "10.5+5", "ADDITIVE"), (dto.Price, dto.MinQuantity, dto.MaxQuantity, dto.DiscountCascade, dto.DiscountMode));
        var row = Assert.Single(_history.Added);
        Assert.Equal((item.Id, _list.Id, Product, "launch", User), (row.PriceListItemId, row.PriceListId, row.ProductId, row.Reason, row.ChangedByUserId));
        Assert.Equal((10m, "10.5+5"), (row.NewPrice, row.NewDiscountCascade));
        Assert.Null(row.OldPrice);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_WithoutId_FallsBackToTheActiveTenantWhenTheListHasNone()
    {
        var global = new PriceList("Global", "CHF");
        _lists.Items.Add(global);

        _ = await SaveHandler().Handle(NewItem(global.Id), CancellationToken.None);

        Assert.Equal(Tenant, Assert.Single(_items.Added).TenantId);
    }

    [Fact]
    public async Task Save_WithAnId_UpdatesOnlyTheSuppliedFieldsAndRecordsAPriceChange()
    {
        var item = AddItem(10m);
        var command = new SavePriceListItemCommand(_list.Id, item.Id)
        {
            Fields = new PriceListItemFields { Price = Set<decimal?>(12m), ProductId = Set<Guid?>(Product) },
            Reason = Set<string?>("increase"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Same(item, Assert.Single(_items.Updated));
        Assert.Equal(12m, dto.Price);
        Assert.Equal(5m, dto.MinQuantity);
        var row = Assert.Single(_history.Added);
        Assert.Equal((10m, 12m, "increase"), (row.OldPrice, row.NewPrice, row.Reason));
    }

    [Fact]
    public async Task Save_WithAnId_RecordsNothingWhenThePriceAndTheDiscountAreTheSame()
    {
        var item = AddItem(10m);
        var command = new SavePriceListItemCommand(_list.Id, item.Id)
        {
            Fields = new PriceListItemFields
            {
                MinQuantity = Set<decimal?>(null),
                MaxQuantity = Set<decimal?>(null),
                DiscountCascade = Set<string?>(null),
                ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            },
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Empty(_history.Added);
        Assert.Equal(1m, dto.MinQuantity);
        Assert.Null(dto.MaxQuantity);
        Assert.NotNull(dto.ValidFrom);
    }

    [Fact]
    public async Task Save_WithAnUnknownListOrItem_Fails()
    {
        var other = AddItem(1m, new PriceList("Other", "CHF"));

        await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(NewItem(Guid.NewGuid()), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SavePriceListItemCommand(_list.Id, Guid.NewGuid()), CancellationToken.None));
        var elsewhere = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SavePriceListItemCommand(_list.Id, other.Id), CancellationToken.None));
        Assert.Equal(PricingErrors.ItemNotFound, missing.Code);
        Assert.Equal(PricingErrors.ItemNotFound, elsewhere.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheItemAndRecordsTheDeletion()
    {
        var item = AddItem(10m);

        _ = await DeleteHandler().Handle(new DeletePriceListItemCommand(_list.Id, item.Id), CancellationToken.None);

        Assert.Empty(_items.Items);
        var row = Assert.Single(_history.Added);
        Assert.Equal((10m, "deleted"), (row.OldPrice, row.Reason));
        Assert.Null(row.NewPrice);
    }

    [Fact]
    public async Task Delete_WithAnUnknownListOrItem_Fails()
    {
        var other = AddItem(1m, new PriceList("Other", "CHF"));

        await Assert.ThrowsAsync<EntityNotFoundException>(() => DeleteHandler().Handle(new DeletePriceListItemCommand(Guid.NewGuid(), other.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => DeleteHandler().Handle(new DeletePriceListItemCommand(_list.Id, other.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => DeleteHandler().Handle(null!, CancellationToken.None));
        Assert.Single(_items.Items);
    }

    [Fact]
    public async Task Bulk_CreatesTheNewKeysAndUpdatesTheKnownOnesInOrder()
    {
        var known = AddItem(5m);
        var other = Guid.NewGuid();
        var command = new BulkSavePriceListItemsCommand(_list.Id)
        {
            Items = Set<IReadOnlyList<PriceListItemFields>?>(
            [
                Row(Product, 6m, minQuantity: 5m, validFrom: new DateOnly(2026, 1, 1)),
                Row(other, 7m),
                Row(other, 8m),
            ]),
        };

        var result = await BulkHandler().Handle(command, CancellationToken.None);

        Assert.Equal((1, 2), (result.Created, result.Updated));
        Assert.Equal(6m, known.Price);
        var created = Assert.Single(_items.Added);
        Assert.Equal(8m, created.Price);
        Assert.Equal(3, _history.Added.Count);
        Assert.All(_history.Added, row => Assert.Equal("bulk update", row.Reason));
        Assert.Equal(2, _items.Updated.Count);
    }

    [Fact]
    public async Task Bulk_WithAReason_RecordsIt_AndWithoutRowsDoesNothing()
    {
        var withReason = new BulkSavePriceListItemsCommand(_list.Id)
        {
            Items = Set<IReadOnlyList<PriceListItemFields>?>([Row(Product, 1m)]),
            Reason = Set<string?>("import"),
        };
        var empty = new BulkSavePriceListItemsCommand(_list.Id);

        _ = await BulkHandler().Handle(withReason, CancellationToken.None);
        var none = await BulkHandler().Handle(empty, CancellationToken.None);

        Assert.Equal("import", Assert.Single(_history.Added).Reason);
        Assert.Equal((0, 0), (none.Created, none.Updated));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => BulkHandler().Handle(new BulkSavePriceListItemsCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => BulkHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_PagesTheItemsByProductThenQuantity_AndFiltersByProduct()
    {
        var first = new Guid(1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var second = new Guid(2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        _ = AddItem(1m, product: second, minQuantity: 1m);
        _ = AddItem(2m, product: first, minQuantity: 10m);
        _ = AddItem(3m, product: first, minQuantity: 2m);
        _ = AddItem(4m, new PriceList("Other", "CHF"), product: first);
        var handler = ListHandler();

        var all = await handler.Handle(new ListPriceListItemsQuery(_list.Id, new GridRequest(page: 1, perPage: 2), ProductId: null), CancellationToken.None);
        var filtered = await handler.Handle(new ListPriceListItemsQuery(_list.Id, new GridRequest(), second), CancellationToken.None);
        var values = await handler.Handle(new ListPriceListItemsQuery(_list.Id, new GridRequest { ValuesColumn = "product_id" }, ProductId: null), CancellationToken.None);

        Assert.Equal(3, all.Page!.Total);
        Assert.Equal([3m, 2m], [.. all.Page.Items.Select(i => i.Price)]);
        Assert.Equal(second, Assert.Single(filtered.Page!.Items).ProductId);
        Assert.True(values.IsValues);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListPriceListItemsQuery(Guid.NewGuid(), new GridRequest(), ProductId: null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static PriceListItemFields Row(Guid product, decimal price, decimal? minQuantity = null, DateOnly? validFrom = null) => new()
    {
        ProductId = Set<Guid?>(product),
        Price = Set<decimal?>(price),
        MinQuantity = Set(minQuantity),
        ValidFrom = Set(validFrom),
    };

    private static SavePriceListItemCommand NewItem(Guid list) => new(list)
    {
        Fields = new PriceListItemFields { ProductId = Set<Guid?>(Product), Price = Set<decimal?>(1m) },
    };

    private PriceListItem AddItem(decimal price, PriceList? list = null, Guid? product = null, decimal minQuantity = 5m)
    {
        var owner = list ?? _list;
        if (!_lists.Items.Contains(owner))
        {
            owner.AssignTenant(Tenant);
            _lists.Items.Add(owner);
        }

        var item = new PriceListItem(owner.Id, Tenant, product ?? Product, price);
        item.SetQuantityRange(minQuantity, null);
        item.SetValidity(new DateOnly(2026, 1, 1), null);
        _items.Items.Add(item);
        return item;
    }

    private SavePriceListItemCommandHandler SaveHandler() =>
        new(_lists, _items, _tenants.Object, _recorder, _unitOfWork.Object, TestMapper.Create());

    private DeletePriceListItemCommandHandler DeleteHandler() => new(_lists, _items, _recorder, _unitOfWork.Object);

    private BulkSavePriceListItemsCommandHandler BulkHandler() => new(_lists, _items, _tenants.Object, _recorder, _unitOfWork.Object);

    private ListPriceListItemsQueryHandler ListHandler() =>
        new(_lists, _items, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
