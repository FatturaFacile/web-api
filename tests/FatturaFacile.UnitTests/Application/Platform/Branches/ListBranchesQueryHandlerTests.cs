// <copyright file="ListBranchesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Branches;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Branches;

public sealed class ListBranchesQueryHandlerTests
{
    private readonly Branch _lugano = new("LUG", "Lugano", BranchType.RetailStore);
    private readonly Branch _headquarters = new("HQ", "Head office", BranchType.Headquarters);
    private readonly Branch _zurich = new("ZRH", "Zurich", BranchType.WarehouseHub);
    private readonly Mock<ICompanyBranchProvider> _scope = new();

    public ListBranchesQueryHandlerTests()
    {
        _lugano.SetAddress(street: null, "Lugano", postalCode: null, "ch", "ti");
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_UnrestrictedScope_ListsAllBranchesOrderedByCode()
    {
        _scope.SetupGet(s => s.Branches).Returns(BranchScope.Unrestricted);

        var result = await CreateHandler().Handle(new ListBranchesQuery(GridRequest.Default), CancellationToken.None);

        Assert.NotNull(result.Page);
        Assert.Equal(["HQ", "LUG", "ZRH"], result.Page.Items.Select(b => b.BranchCode));
        var lugano = result.Page.Items[1];
        Assert.Equal(_lugano.Id, lugano.Id);
        Assert.Equal(BranchTypeCodes.RetailStore, lugano.BranchType);
        Assert.Equal("TI", lugano.CantonCode);
        Assert.Equal("Lugano", lugano.AddressCity);
        Assert.Equal("CH", lugano.AddressCountry);
        Assert.Equal("it", lugano.DefaultLanguage);
        Assert.True(lugano.IsActive);
        Assert.False(lugano.IsHeadquarters);
        Assert.True(result.Page.Items[0].IsHeadquarters);
        Assert.Equal(BranchTypeCodes.Headquarters, result.Page.Items[0].BranchType);
    }

    [Fact]
    public async Task Handle_RestrictedScope_ListsOnlyAccessibleBranches()
    {
        _scope.SetupGet(s => s.Branches).Returns(new BranchScope(null, [_zurich.Id, _lugano.Id], null));

        var result = await CreateHandler().Handle(new ListBranchesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["LUG", "ZRH"], result.Page!.Items.Select(b => b.BranchCode));
    }

    [Fact]
    public async Task Handle_GridRequest_AppliesColumnMapFiltersAndSort()
    {
        _scope.SetupGet(s => s.Branches).Returns(BranchScope.Unrestricted);
        var request = new GridRequest
        {
            SortBy = "name",
            SortDirection = GridSortDirection.Descending,
            Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                ["branch_type"] = ["RetailStore", "WarehouseHub"],
                ["is_active"] = ["1"],
            },
        };

        var result = await CreateHandler().Handle(new ListBranchesQuery(request), CancellationToken.None);

        Assert.Equal(["Zurich", "Lugano"], result.Page!.Items.Select(b => b.Name));
    }

    [Fact]
    public async Task Handle_ValuesRequest_ReturnsDistinctColumnValues()
    {
        _scope.SetupGet(s => s.Branches).Returns(BranchScope.Unrestricted);

        var result = await CreateHandler().Handle(new ListBranchesQuery(new GridRequest { ValuesColumn = "canton_code" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["TI", null], result.Values!.Values.Select(v => v.Value));
    }

    private ListBranchesQueryHandler CreateHandler() =>
        new(new InMemoryRepository<Branch>(_lugano, _zurich, _headquarters), _scope.Object, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
