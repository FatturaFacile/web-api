// <copyright file="PpeBatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class PpeBatchTests
{
    public static CreatePpeBatchCommand Batch(string prefix, int count) => new()
    {
        Prefix = new Optional<string?>(prefix),
        Count = new Optional<int?>(count),
        Category = new Optional<string?>(PpeCategories.Harness),
        Size = new Optional<string?>(PpeSizes.Adult),
        Brand = new Optional<string?>("Petzl"),
        ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2030, 12, 31)),
    };

    public static CreatePpeBatchCommandHandler Handler(AdventureParksHarness harness) =>
        new(harness.Assets, harness.Serials, harness.Clock.Object, harness.UnitOfWork.Object);

    [Fact]
    public async Task Batch_StartsAtOneWhenThePrefixIsNew()
    {
        var harness = new AdventureParksHarness();

        var items = await Handler(harness).Handle(Batch("AD", 3), default);

        Assert.Equal(["AD-000001", "AD-000002", "AD-000003"], items.Select(i => i.SerialCode));
        Assert.All(items, item => Assert.Equal((PpeCategories.Harness, PpeSizes.Adult, "Petzl", PpeStatuses.Available), (item.Category, item.Size, item.Brand, item.Status)));
        Assert.Equal(3, harness.Assets.Added.Count);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Batch_ContinuesAfterTheHighestNumberEverUsedWithThePrefix()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddAsset("AD-000007");
        _ = harness.AddAsset("AD-000003");
        _ = harness.AddAsset("AD-SPARE");
        _ = harness.AddAsset("ADX-000050");
        _ = harness.AddAsset("AD-99999999999999999999");
        harness.Serials.Retired.Add("AD-000010");

        var items = await Handler(harness).Handle(Batch("AD", 2), default);

        Assert.Equal(["AD-000011", "AD-000012"], items.Select(i => i.SerialCode));
    }

    [Fact]
    public async Task Batch_BlocksTheItemsWhoseLifeAlreadyRanOut()
    {
        var harness = new AdventureParksHarness();
        var command = Batch("OLD", 1) with { ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2020, 1, 1)) };

        var items = await Handler(harness).Handle(command, default);

        Assert.Equal(PpeStatuses.ExpiredBlocked, Assert.Single(items).Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler(harness).Handle(null!, default));
    }
}
