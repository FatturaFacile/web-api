// <copyright file="SavePriceListCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class SavePriceListCommandHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly DateTime From = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime To = new(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);
    private readonly InMemoryRepository<PriceList> _lists = new();
    private readonly InMemoryRepository<PriceListItem> _items = new();
    private readonly InMemoryRepository<PriceListHistory> _history = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SavePriceListCommandHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheListWithEveryFieldAndItsItems()
    {
        var parent = new PriceList("Parent", "EUR");
        var product = Guid.NewGuid();
        var command = new SavePriceListCommand
        {
            Name = Set<string?>("Retail"),
            Currency = Set<string?>("CHF"),
            IsDefault = Set<bool?>(true),
            IsActive = Set<bool?>(false),
            ValidFrom = Set<DateTime?>(From),
            ValidTo = Set<DateTime?>(To),
            ParentPriceListId = Set<Guid?>(parent.Id),
            PriceAdjustmentPercent = Set<decimal?>(5m),
            Code = Set<string?>("RT"),
            Channel = Set<string?>("RETAIL"),
            RoundingMode = Set<string?>("SWISS_005"),
            Priority = Set<int?>(3),
            Items = Set<IReadOnlyList<PriceListItemInput>?>(
            [
                new PriceListItemInput(product, 9.9m, 5m, 20m, "10+5", "ADDITIVE", From, To),
            ]),
        };

        var dto = await CreateHandler(parent).Handle(command, CancellationToken.None);

        var stored = Assert.Single(_lists.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("Retail", dto.Name);
        Assert.Equal("CHF", dto.Currency);
        Assert.True(dto.IsDefault);
        Assert.False(dto.IsActive);
        Assert.Equal(From, dto.ValidFrom);
        Assert.Equal(To, dto.ValidTo);
        Assert.Equal(parent.Id, dto.ParentPriceListId);
        Assert.Equal(5m, dto.PriceAdjustmentPercent);
        Assert.Equal("RT", dto.Code);
        Assert.Equal("RETAIL", dto.Channel);
        Assert.Equal("SWISS_005", dto.RoundingMode);
        Assert.Equal(3, dto.Priority);
        var item = Assert.Single(dto.Items!);
        Assert.Equal(product, item.ProductId);
        Assert.Equal(9.9m, item.Price);
        Assert.Equal(5m, item.MinQuantity);
        Assert.Equal(20m, item.MaxQuantity);
        Assert.Equal("10+5", item.DiscountCascade);
        Assert.Equal("ADDITIVE", item.DiscountMode);
        Assert.Equal(From, item.ValidFrom);
        Assert.Equal(To, item.ValidTo);
        var created = Assert.Single(_items.Added);
        Assert.Equal(Tenant, created.TenantId);
        Assert.Equal(stored.Id, created.PriceListId);
        var recorded = Assert.Single(_history.Added);
        Assert.Equal(item.Id, recorded.PriceListItemId);
        Assert.Equal(9.9m, recorded.NewPrice);
        Assert.Null(recorded.OldPrice);
        Assert.Equal("10+5", recorded.NewDiscountCascade);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutId_AndOnlyNameAndCurrency_CreatesTheDefaults()
    {
        var dto = await CreateHandler().Handle(new SavePriceListCommand { Name = Set<string?>("Retail"), Currency = Set<string?>("EUR") }, CancellationToken.None);

        Assert.True(dto.IsActive);
        Assert.False(dto.IsDefault);
        Assert.Equal("DEFAULT", dto.Channel);
        Assert.Equal("NONE", dto.RoundingMode);
        Assert.Equal(0, dto.Priority);
        Assert.Empty(dto.Items!);
    }

    [Fact]
    public async Task Handle_Items_WithMinimalInputUseTheDefaults()
    {
        var command = new SavePriceListCommand
        {
            Name = Set<string?>("Retail"),
            Currency = Set<string?>("EUR"),
            Items = Set<IReadOnlyList<PriceListItemInput>?>([new PriceListItemInput(Guid.NewGuid(), 1m, null, null, null, null, null, null)]),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var item = Assert.Single(dto.Items!);
        Assert.Equal(1m, item.MinQuantity);
        Assert.Null(item.MaxQuantity);
        Assert.Null(item.DiscountCascade);
        Assert.Equal("MULTIPLICATIVE", item.DiscountMode);
        Assert.Null(item.ValidFrom);
        Assert.Null(item.ValidTo);
    }

    [Fact]
    public async Task Handle_WithId_UpdatesTheSuppliedFieldsAndKeepsTheItems()
    {
        var list = new PriceList("Old", "EUR");
        var kept = new PriceListItem(list.Id, null, Guid.NewGuid(), 1m);
        var handler = CreateHandler(list, kept);

        var dto = await handler.Handle(
            new SavePriceListCommand(list.Id)
            {
                Name = Set<string?>("New"),
                Currency = Set<string?>("USD"),
                IsDefault = Set<bool?>(null),
                IsActive = Set<bool?>(null),
                Code = Set<string?>(null),
                Channel = Set<string?>(null),
                RoundingMode = Set<string?>(null),
                Priority = Set<int?>(null),
            },
            CancellationToken.None);

        Assert.Equal("New", dto.Name);
        Assert.Equal("USD", dto.Currency);
        Assert.False(dto.IsDefault);
        Assert.True(dto.IsActive);
        Assert.Single(dto.Items!);
        Assert.Contains(kept, _items.Items);
        Assert.Empty(_lists.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoFields_ChangesNothing()
    {
        var list = new PriceList("Old", "EUR");

        var dto = await CreateHandler(list).Handle(new SavePriceListCommand(list.Id), CancellationToken.None);

        Assert.Equal("Old", dto.Name);
        Assert.Empty(dto.Items!);
    }

    [Fact]
    public async Task Handle_PartialValidity_MergesWithTheStoredWindow()
    {
        var list = new PriceList("Old", "EUR");
        list.SetValidity(DateOnly.FromDateTime(From), DateOnly.FromDateTime(To));
        var handler = CreateHandler(list);

        var onlyTo = await handler.Handle(new SavePriceListCommand(list.Id) { ValidTo = Set<DateTime?>(To.AddDays(-1)) }, CancellationToken.None);
        var onlyFrom = await handler.Handle(new SavePriceListCommand(list.Id) { ValidFrom = Set<DateTime?>(null) }, CancellationToken.None);

        Assert.Equal(From, onlyTo.ValidFrom);
        Assert.Equal(To.AddDays(-1), onlyTo.ValidTo);
        Assert.Null(onlyFrom.ValidFrom);
        Assert.Equal(To.AddDays(-1), onlyFrom.ValidTo);
    }

    [Fact]
    public async Task Handle_PartialParent_MergesWithTheStoredParent()
    {
        var parent = new PriceList("Parent", "EUR");
        var list = new PriceList("Old", "EUR");
        list.SetParent(parent.Id, 5m);
        var handler = CreateHandler(list, parent);

        var onlyAdjustment = await handler.Handle(new SavePriceListCommand(list.Id) { PriceAdjustmentPercent = Set<decimal?>(8m) }, CancellationToken.None);
        var cleared = await handler.Handle(new SavePriceListCommand(list.Id) { ParentPriceListId = Set<Guid?>(null) }, CancellationToken.None);

        Assert.Equal(parent.Id, onlyAdjustment.ParentPriceListId);
        Assert.Equal(8m, onlyAdjustment.PriceAdjustmentPercent);
        Assert.Null(cleared.ParentPriceListId);
        Assert.Equal(8m, cleared.PriceAdjustmentPercent);
    }

    [Fact]
    public async Task Handle_SuppliedItems_ReplaceTheStoredOnesAndUseTheListTenant()
    {
        var listTenant = Guid.NewGuid();
        var list = new PriceList("Old", "EUR");
        list.AssignTenant(listTenant);
        var stale = new PriceListItem(list.Id, listTenant, Guid.NewGuid(), 1m);
        var handler = CreateHandler(list, stale);

        var dto = await handler.Handle(
            new SavePriceListCommand(list.Id) { Items = Set<IReadOnlyList<PriceListItemInput>?>([new PriceListItemInput(Guid.NewGuid(), 2m, null, null, null, null, null, null)]) },
            CancellationToken.None);

        Assert.DoesNotContain(stale, _items.Items);
        Assert.Equal(listTenant, Assert.Single(_items.Added).TenantId);
        Assert.Equal(2m, Assert.Single(dto.Items!).Price);
    }

    [Fact]
    public async Task Handle_NullItems_RemoveEveryItem()
    {
        var list = new PriceList("Old", "EUR");
        var stale = new PriceListItem(list.Id, null, Guid.NewGuid(), 1m);
        var handler = CreateHandler(list, stale);

        var dto = await handler.Handle(new SavePriceListCommand(list.Id) { Items = Set<IReadOnlyList<PriceListItemInput>?>(null) }, CancellationToken.None);

        Assert.Empty(dto.Items!);
        Assert.Empty(_items.Items);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SavePriceListCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SavePriceListCommandHandler CreateHandler(PriceList? list = null, params object[] related)
    {
        if (list is not null)
        {
            _lists.Items.Add(list);
        }

        foreach (var entity in related)
        {
            switch (entity)
            {
                case PriceList other:
                    _lists.Items.Add(other);
                    break;
                case PriceListItem item:
                    _items.Items.Add(item);
                    break;
                default:
                    throw new InvalidOperationException("Unsupported test entity.");
            }
        }

        return new SavePriceListCommandHandler(_lists, _items, _tenants.Object, new PriceHistoryRecorder(_history, Mock.Of<ICurrentUserService>(), Mock.Of<IDateTimeProvider>()), _unitOfWork.Object, TestMapper.Create());
    }
}
