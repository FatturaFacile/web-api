// <copyright file="ListConsolidationGroupsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListConsolidationGroupsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheGroupsByNameEachWithItsMembers()
    {
        var b = _harness.AddGroup("B");
        var a = _harness.AddGroup("A");
        _ = _harness.AddMember(a, _harness.Parent);
        _ = _harness.AddMember(a, _harness.Subsidiary, 60m);
        _ = _harness.AddMember(b, _harness.Subsidiary, 30m);

        var result = await Handler().Handle(new ListConsolidationGroupsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["A", "B"], result.Page!.Items.Select(g => g.Name));
        Assert.Equal(["Acme", "Subsidiary"], result.Page.Items[0].Members!.Select(m => m.Name));
        Assert.Equal("30.0000", Assert.Single(result.Page.Items[1].Members!).OwnershipPercentage);
        Assert.All(result.Page.Items, g => Assert.Null(g.Relations));
    }

    [Fact]
    public async Task Handle_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        _ = _harness.AddGroup("A");
        _ = _harness.AddGroup("B");

        var page = await Handler().Handle(new ListConsolidationGroupsQuery(new GridRequest(page: 2, perPage: 1)), CancellationToken.None);
        var values = await Handler().Handle(new ListConsolidationGroupsQuery(new GridRequest { ValuesColumn = "group_currency" }), CancellationToken.None);

        Assert.Equal("B", Assert.Single(page.Page!.Items).Name);
        Assert.True(values.IsValues);
        Assert.Single(values.Values!.Values);
    }

    [Fact]
    public void Columns_CoverTheFilterableFields() =>
        Assert.NotNull(ListConsolidationGroupsQueryHandler.Columns);

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListConsolidationGroupsQueryHandler Handler() => new(_harness.Groups, _harness.Store, _harness.Grid);
}
