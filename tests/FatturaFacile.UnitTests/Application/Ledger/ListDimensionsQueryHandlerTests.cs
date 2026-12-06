// <copyright file="ListDimensionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Dimensions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListDimensionsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    public ListDimensionsQueryHandlerTests()
    {
        var retired = new CostCenter("CC-3", "Retired");
        retired.Apply(code: null, name: null, isActive: false);
        _harness.CostCenters.Items.Add(new CostCenter("CC-2", "Sales"));
        _harness.CostCenters.Items.Add(new CostCenter("CC-1", "Marketing"));
        _harness.CostCenters.Items.Add(retired);
        var closed = new ProfitCenter("PC-2", "Closed");
        closed.Apply(code: null, name: null, isActive: false);
        _harness.ProfitCenters.Items.Add(closed);
        _harness.ProfitCenters.Items.Add(new ProfitCenter("PC-1", "Retail"));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheCostCentersByCode()
    {
        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.CostCenter, GridRequest.Default), CancellationToken.None);

        Assert.Equal(["CC-1", "CC-2", "CC-3"], result.Page!.Items.Select(c => c.Code));
        Assert.Equal(3, result.Page.Total);
    }

    [Fact]
    public async Task Handle_ListsTheProfitCentersByCode()
    {
        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.ProfitCenter, GridRequest.Default), CancellationToken.None);

        Assert.Equal(["PC-1", "PC-2"], result.Page!.Items.Select(c => c.Code));
    }

    [Theory]
    [InlineData(true, new[] { "CC-1", "CC-2" })]
    [InlineData(false, new[] { "CC-3" })]
    public async Task Handle_FiltersTheCostCentersByTheActiveFlag(bool active, string[] expected)
    {
        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.CostCenter, GridRequest.Default, active), CancellationToken.None);

        Assert.Equal(expected, result.Page!.Items.Select(c => c.Code));
    }

    [Theory]
    [InlineData(true, new[] { "PC-1" })]
    [InlineData(false, new[] { "PC-2" })]
    public async Task Handle_FiltersTheProfitCentersByTheActiveFlag(bool active, string[] expected)
    {
        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.ProfitCenter, GridRequest.Default, active), CancellationToken.None);

        Assert.Equal(expected, result.Page!.Items.Select(c => c.Code));
    }

    [Fact]
    public async Task Handle_PagesAndSortsWithTheGrid()
    {
        var grid = new GridRequest(page: 2, perPage: 2) { SortBy = "name", SortDirection = GridSortDirection.Descending };

        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.CostCenter, grid), CancellationToken.None);

        Assert.Equal(["Marketing"], result.Page!.Items.Select(c => c.Name));
        Assert.Equal((2, 2, 3), (result.Page.CurrentPage, result.Page.PerPage, result.Page.Total));
    }

    [Fact]
    public async Task Handle_FiltersByTheActivityState()
    {
        var grid = new GridRequest
        {
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["activity_state"] = ["inactive"] },
        };

        var costs = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.CostCenter, grid), CancellationToken.None);
        var profits = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.ProfitCenter, grid), CancellationToken.None);

        Assert.Equal(["CC-3"], costs.Page!.Items.Select(c => c.Code));
        Assert.Equal(["PC-2"], profits.Page!.Items.Select(c => c.Code));
    }

    [Fact]
    public async Task Handle_ReturnsTheDistinctValuesOfAColumn()
    {
        var result = await CreateHandler().Handle(new ListDimensionsQuery(DimensionKind.CostCenter, new GridRequest { ValuesColumn = "activity_state" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["active", "inactive"], result.Values!.Values.Select(v => v.Value).Order(StringComparer.Ordinal));
    }

    private ListDimensionsQueryHandler CreateHandler() => new(_harness.CostCenters, _harness.ProfitCenters, new GridQuery(_harness.Executor));
}
