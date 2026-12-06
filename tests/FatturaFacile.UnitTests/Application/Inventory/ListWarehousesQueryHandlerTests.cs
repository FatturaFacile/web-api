// <copyright file="ListWarehousesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ListWarehousesQueryHandlerTests
{
    private readonly Warehouse _zurich = new("ZRH", "Zurich", isPrimary: true);
    private readonly Warehouse _basel = new("BSL", "Basel");

    public ListWarehousesQueryHandlerTests()
    {
        _zurich.SetLocation("Zurich", "8000", "CH", address: null);
        _basel.SetLocation("Basel", "4000", "CH", address: null);
    }

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<InventoryMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheWarehousesByName()
    {
        var result = await CreateHandler().Handle(new ListWarehousesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["Basel", "Zurich"], result.Page!.Items.Select(w => w.Name));
        var zurich = result.Page.Items[1];
        Assert.Equal((_zurich.Id, "ZRH", true, true, "Zurich", "CH"), (zurich.Id, zurich.Code, zurich.IsPrimary, zurich.IsActive, zurich.City, zurich.Country));
        Assert.Equal(("standard", "company", false), (zurich.WarehouseType, zurich.LegalOwnerType, zurich.IsVirtual));
    }

    [Fact]
    public async Task Handle_AppliesTheGridFilters()
    {
        var request = new GridRequest { SortBy = "code", SortDirection = GridSortDirection.Descending };

        var result = await CreateHandler().Handle(new ListWarehousesQuery(request), CancellationToken.None);

        Assert.Equal(["ZRH", "BSL"], result.Page!.Items.Select(w => w.Code));
    }

    [Fact]
    public async Task Handle_ListsTheColumnValues()
    {
        var result = await CreateHandler().Handle(new ListWarehousesQuery(new GridRequest { ValuesColumn = "primary_state" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["primary", "secondary"], result.Values!.Values.Select(v => v.Value).Order(StringComparer.Ordinal));
    }

    private ListWarehousesQueryHandler CreateHandler() =>
        new(new InMemoryRepository<Warehouse>(_zurich, _basel), new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
