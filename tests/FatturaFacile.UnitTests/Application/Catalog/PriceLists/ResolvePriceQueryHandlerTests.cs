// <copyright file="ResolvePriceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class ResolvePriceQueryHandlerTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 6, 15);
    private readonly Guid _product = Guid.NewGuid();
    private readonly InMemoryRepository<PriceList> _lists = new();
    private readonly InMemoryRepository<PriceListItem> _items = new();
    private readonly Mock<IContactPricingLookup> _contacts = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public ResolvePriceQueryHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_NoApplicableList_ReturnsNoPrice()
    {
        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(_product, dto.ProductId);
        Assert.Null(dto.PriceListId);
        Assert.Null(dto.Currency);
        Assert.Null(dto.Price);
        Assert.Null(dto.BasePrice);
        Assert.Null(dto.DiscountCascade);
        Assert.Null(dto.DiscountMode);
        Assert.Equal(1m, dto.Quantity);
        Assert.Equal(Today, dto.Date);
    }

    [Fact]
    public async Task Handle_DefaultList_ReturnsTheItemPrice()
    {
        var list = AddList("Default", isDefault: true);
        AddItem(list, 12.5m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(list.Id, dto.PriceListId);
        Assert.Equal("EUR", dto.Currency);
        Assert.Equal(12.5m, dto.BasePrice);
        Assert.Equal(12.5m, dto.Price);
        Assert.Equal(DiscountModes.Multiplicative, dto.DiscountMode);
        Assert.Null(dto.DiscountCascade);
    }

    [Fact]
    public async Task Handle_AppliesTheDiscountAndTheRoundingOfTheStartingList()
    {
        var list = AddList("Default", isDefault: true, rounding: PriceRoundingModes.HalfUp001);
        var item = AddItem(list, 10m);
        item.SetDiscount("10+5", DiscountModes.Multiplicative);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(10m, dto.BasePrice);
        Assert.Equal("10+5", dto.DiscountCascade);
        Assert.Equal(8.55m, dto.Price);
    }

    [Fact]
    public async Task Handle_StartsFromTheNamedListInsteadOfTheDefault()
    {
        AddItem(AddList("Default", isDefault: true), 10m);
        var named = AddList("Named", isDefault: false);
        AddItem(named, 7m);

        var dto = await CreateHandler().Handle(Query() with { PriceListId = new Optional<Guid?>(named.Id) }, CancellationToken.None);

        Assert.Equal((named.Id, 7m), (dto.PriceListId, dto.Price));
    }

    [Fact]
    public async Task Handle_FallsBackToTheDefaultWhenTheNamedListIsUnknownOrNotInForce()
    {
        var defaults = AddList("Default", isDefault: true);
        AddItem(defaults, 10m);
        var expired = AddList("Expired", isDefault: false);
        expired.SetValidity(null, Today.AddDays(-1));
        AddItem(expired, 1m);

        var unknown = await CreateHandler().Handle(Query() with { PriceListId = new Optional<Guid?>(Guid.NewGuid()) }, CancellationToken.None);
        var late = await CreateHandler().Handle(Query() with { PriceListId = new Optional<Guid?>(expired.Id) }, CancellationToken.None);

        Assert.Equal((defaults.Id, defaults.Id), (unknown.PriceListId, late.PriceListId));
    }

    [Fact]
    public async Task Handle_MostSpecificQuantityTierWins()
    {
        var list = AddList("Default", isDefault: true);
        AddItem(list, 10m);
        AddItem(list, 8m, min: 10m);
        AddItem(list, 6m, min: 100m);

        var one = await CreateHandler().Handle(Query(), CancellationToken.None);
        var fifty = await CreateHandler().Handle(Query(quantity: 50m), CancellationToken.None);
        var many = await CreateHandler().Handle(Query(quantity: 500m), CancellationToken.None);

        Assert.Equal(10m, one.Price);
        Assert.Equal(8m, fifty.Price);
        Assert.Equal(50m, fifty.Quantity);
        Assert.Equal(6m, many.Price);
    }

    [Fact]
    public async Task Handle_IgnoresItemsOfOtherProductsAndOutOfRangeItems()
    {
        var list = AddList("Default", isDefault: true);
        _items.Items.Add(new PriceListItem(list.Id, null, Guid.NewGuid(), 1m));
        var expired = AddItem(list, 2m);
        expired.SetValidity(null, Today.AddDays(-1));

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(list.Id, dto.PriceListId);
        Assert.Null(dto.Price);
    }

    [Fact]
    public async Task Handle_ExplicitDate_IsUsedInsteadOfTheClock()
    {
        var list = AddList("Default", isDefault: true);
        list.SetValidity(new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        AddItem(list, 4m);
        var query = Query() with { Date = new Optional<DateTime?>(new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)) };

        var dto = await CreateHandler().Handle(query, CancellationToken.None);
        var today = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(new DateOnly(2025, 6, 1), dto.Date);
        Assert.Equal(4m, dto.Price);
        Assert.Null(today.PriceListId);
    }

    [Fact]
    public async Task Handle_NullDateAndQuantity_FallBackToTheClockAndOne()
    {
        var list = AddList("Default", isDefault: true);
        AddItem(list, 4m);
        var query = Query() with { Date = new Optional<DateTime?>(null), Quantity = new Optional<decimal?>(null) };

        var dto = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.Equal(Today, dto.Date);
        Assert.Equal(1m, dto.Quantity);
        Assert.Equal(4m, dto.Price);
    }

    [Fact]
    public async Task Handle_PicksTheDefaultListByPriorityThenByName()
    {
        var low = AddList("Alpha", isDefault: true);
        var highB = AddList("Bravo", isDefault: true);
        highB.SetPriority(5);
        var highA = AddList("Aardvark", isDefault: true);
        highA.SetPriority(5);
        AddList("Inactive", isDefault: true, priority: 99).SetActive(false);
        AddList("NotDefault", isDefault: false, priority: 100);
        AddItem(low, 1m);
        AddItem(highA, 2m);
        AddItem(highB, 3m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(highA.Id, dto.PriceListId);
        Assert.Equal(2m, dto.Price);
    }

    [Fact]
    public async Task Handle_SkipsDefaultListsOutsideTheirValidity()
    {
        var expired = AddList("Expired", isDefault: true, priority: 10);
        expired.SetValidity(null, Today.AddDays(-1));
        var current = AddList("Current", isDefault: true);
        AddItem(current, 3m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(current.Id, dto.PriceListId);
    }

    [Fact]
    public async Task Handle_ContactList_WinsOverTheDefaultList()
    {
        var contact = Guid.NewGuid();
        var assigned = AddList("Assigned", isDefault: false);
        AddItem(assigned, 7m);
        var defaults = AddList("Default", isDefault: true);
        AddItem(defaults, 9m);
        _contacts.Setup(c => c.GetPriceListIdAsync(contact, It.IsAny<CancellationToken>())).ReturnsAsync(assigned.Id);

        var dto = await CreateHandler().Handle(Query(contact), CancellationToken.None);

        Assert.Equal(assigned.Id, dto.PriceListId);
        Assert.Equal(7m, dto.Price);
    }

    [Fact]
    public async Task Handle_ContactWithoutList_UsesTheDefaultList()
    {
        var contact = Guid.NewGuid();
        var defaults = AddList("Default", isDefault: true);
        AddItem(defaults, 9m);
        _contacts.Setup(c => c.GetPriceListIdAsync(contact, It.IsAny<CancellationToken>())).ReturnsAsync((Guid?)null);

        var dto = await CreateHandler().Handle(Query(contact), CancellationToken.None);

        Assert.Equal(defaults.Id, dto.PriceListId);
    }

    [Fact]
    public async Task Handle_ContactListMissingOrNotApplicable_UsesTheDefaultList()
    {
        var defaults = AddList("Default", isDefault: true);
        AddItem(defaults, 9m);
        var inactive = AddList("Inactive", isDefault: false);
        inactive.SetActive(false);
        var missingContact = Guid.NewGuid();
        var inactiveContact = Guid.NewGuid();
        _contacts.Setup(c => c.GetPriceListIdAsync(missingContact, It.IsAny<CancellationToken>())).ReturnsAsync(Guid.NewGuid());
        _contacts.Setup(c => c.GetPriceListIdAsync(inactiveContact, It.IsAny<CancellationToken>())).ReturnsAsync(inactive.Id);

        var missing = await CreateHandler().Handle(Query(missingContact), CancellationToken.None);
        var notApplicable = await CreateHandler().Handle(Query(inactiveContact), CancellationToken.None);

        Assert.Equal(defaults.Id, missing.PriceListId);
        Assert.Equal(defaults.Id, notApplicable.PriceListId);
    }

    [Fact]
    public async Task Handle_FallsBackToTheParentListWithTheAdjustmentAndTheStartingRounding()
    {
        var parent = AddList("Parent", isDefault: false);
        AddItem(parent, 100m);
        var child = AddList("Child", isDefault: true, rounding: PriceRoundingModes.Swiss005);
        child.SetParent(parent.Id, 10m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(child.Id, dto.PriceListId);
        Assert.Equal(100m, dto.BasePrice);
        Assert.Equal(110m, dto.Price);
    }

    [Fact]
    public async Task Handle_AccumulatesTheAdjustmentsAlongTheChain()
    {
        var root = AddList("Root", isDefault: false);
        AddItem(root, 100m);
        var middle = AddList("Middle", isDefault: false);
        middle.SetParent(root.Id, 10m);
        var leaf = AddList("Leaf", isDefault: true);
        leaf.SetParent(middle.Id, -50m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(55m, dto.Price);
    }

    [Fact]
    public async Task Handle_ParentWithoutAdjustment_KeepsThePrice()
    {
        var parent = AddList("Parent", isDefault: false);
        AddItem(parent, 100m);
        var child = AddList("Child", isDefault: true);
        child.SetParent(parent.Id, null);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(100m, dto.Price);
    }

    [Fact]
    public async Task Handle_NoItemInTheChain_ReturnsNoPriceForTheStartingList()
    {
        var parent = AddList("Parent", isDefault: false);
        var child = AddList("Child", isDefault: true);
        child.SetParent(parent.Id, 5m);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(child.Id, dto.PriceListId);
        Assert.Equal("EUR", dto.Currency);
        Assert.Null(dto.Price);
    }

    [Fact]
    public async Task Handle_ParentListMissing_ReturnsNoPrice()
    {
        var child = AddList("Child", isDefault: true);
        child.SetParent(Guid.NewGuid(), null);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(child.Id, dto.PriceListId);
        Assert.Null(dto.Price);
    }

    [Fact]
    public async Task Handle_ParentCycle_StopsWithoutAPrice()
    {
        var first = AddList("First", isDefault: true);
        var second = AddList("Second", isDefault: false);
        first.SetParent(second.Id, null);
        second.SetParent(first.Id, null);

        var dto = await CreateHandler().Handle(Query(), CancellationToken.None);

        Assert.Equal(first.Id, dto.PriceListId);
        Assert.Null(dto.Price);
    }

    private ResolvePriceQuery Query(Guid? contact = null, decimal? quantity = null) => new()
    {
        ProductId = new Optional<Guid?>(_product),
        ContactId = contact is null ? default : new Optional<Guid?>(contact),
        Quantity = quantity is null ? default : new Optional<decimal?>(quantity),
    };

    private PriceList AddList(string name, bool isDefault, string? rounding = null, int priority = 0)
    {
        var list = new PriceList(name, "EUR");
        list.SetDefault(isDefault);
        list.SetRoundingMode(rounding);
        list.SetPriority(priority);
        _lists.Items.Add(list);
        return list;
    }

    private PriceListItem AddItem(PriceList list, decimal price, decimal? min = null)
    {
        var item = new PriceListItem(list.Id, null, _product, price);
        item.SetQuantityRange(min, null);
        _items.Items.Add(item);
        return item;
    }

    private ResolvePriceQueryHandler CreateHandler() =>
        new(_lists, _items, new FakeQueryExecutor(), _contacts.Object, _clock.Object);
}
