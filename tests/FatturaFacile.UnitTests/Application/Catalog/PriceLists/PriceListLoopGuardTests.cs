// <copyright file="PriceListLoopGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class PriceListLoopGuardTests
{
    private readonly PriceList _root = new("Root", "EUR");
    private readonly PriceList _middle = new("Middle", "EUR");
    private readonly PriceList _leaf = new("Leaf", "EUR");
    private readonly InMemoryRepository<PriceList> _lists;

    public PriceListLoopGuardTests()
    {
        _middle.SetParent(_root.Id, null);
        _leaf.SetParent(_middle.Id, null);
        _lists = new InMemoryRepository<PriceList>(_root, _middle, _leaf);
    }

    [Fact]
    public async Task WouldLoop_ParentIsTheListItself_IsTrue() =>
        Assert.True(await CreateGuard().WouldLoopAsync(_root.Id, _root.Id, CancellationToken.None));

    [Fact]
    public async Task WouldLoop_ParentDescendsFromTheList_IsTrue()
    {
        Assert.True(await CreateGuard().WouldLoopAsync(_root.Id, _leaf.Id, CancellationToken.None));
        Assert.True(await CreateGuard().WouldLoopAsync(_middle.Id, _leaf.Id, CancellationToken.None));
    }

    [Fact]
    public async Task WouldLoop_ParentIsAnAncestorOrUnrelated_IsFalse()
    {
        var unrelated = new PriceList("Unrelated", "EUR");
        _lists.Items.Add(unrelated);

        Assert.False(await CreateGuard().WouldLoopAsync(_leaf.Id, _root.Id, CancellationToken.None));
        Assert.False(await CreateGuard().WouldLoopAsync(unrelated.Id, _leaf.Id, CancellationToken.None));
    }

    [Fact]
    public async Task WouldLoop_ParentChainEndsAtAMissingList_IsFalse() =>
        Assert.False(await CreateGuard().WouldLoopAsync(Guid.NewGuid(), Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task WouldLoop_ExistingCycleNotInvolvingTheList_StopsAndIsFalse()
    {
        var first = new PriceList("First", "EUR");
        var second = new PriceList("Second", "EUR");
        first.SetParent(second.Id, null);
        second.SetParent(first.Id, null);
        _lists.Items.Add(first);
        _lists.Items.Add(second);

        Assert.False(await CreateGuard().WouldLoopAsync(Guid.NewGuid(), first.Id, CancellationToken.None));
    }

    private PriceListLoopGuard CreateGuard() => new(_lists);
}
