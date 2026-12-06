// <copyright file="ListCustomsTaricCodesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.CustomsTaric;

public sealed class ListCustomsTaricCodesQueryHandlerTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);
    private readonly Mock<ITaricCodeSearch> _search = new();
    private readonly InMemoryRepository<CustomsTaricCode> _codes;

    public ListCustomsTaricCodesQueryHandlerTests()
    {
        var horses = new CustomsTaricCode("010121");
        var cheese = new CustomsTaricCode("04069000");
        cheese.SetActive(false);
        var tea = new CustomsTaricCode("0902100000");
        tea.SetValidity(Day.AddDays(1), Day.AddDays(10));
        var wine = new CustomsTaricCode("220421");
        wine.SetValidity(null, Day.AddDays(-1));
        _codes = new InMemoryRepository<CustomsTaricCode>(wine, tea, cheese, horses);
        _search
            .Setup(s => s.Search(It.IsAny<IQueryable<CustomsTaricCode>>(), It.IsAny<string>()))
            .Returns((IQueryable<CustomsTaricCode> source, string text) => source.Where(c => c.Code.StartsWith(text, StringComparison.Ordinal)));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_NoFilters_ListsEveryCodeOrderedByCode()
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["010121", "04069000", "0902100000", "220421"], result.Page!.Items.Select(c => c.Code));
        Assert.Equal(4, result.Page.Total);
        _search.Verify(s => s.Search(It.IsAny<IQueryable<CustomsTaricCode>>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Search_UsesTheTrimmedSearchText()
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, Search: " 04 "), CancellationToken.None);

        Assert.Equal(["04069000"], result.Page!.Items.Select(c => c.Code));
        _search.Verify(s => s.Search(It.IsAny<IQueryable<CustomsTaricCode>>(), "04"), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_BlankSearch_IsIgnored(string? search)
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, Search: search), CancellationToken.None);

        Assert.Equal(4, result.Page!.Total);
        _search.Verify(s => s.Search(It.IsAny<IQueryable<CustomsTaricCode>>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_LevelFilter_KeepsTheLevel()
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, Level: "CN8"), CancellationToken.None);

        Assert.Equal(["04069000"], result.Page!.Items.Select(c => c.Code));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task Handle_BlankLevel_IsIgnored(string? level)
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, Level: level), CancellationToken.None);

        Assert.Equal(4, result.Page!.Total);
    }

    [Fact]
    public async Task Handle_ActiveFilter_KeepsTheMatchingState()
    {
        var active = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, IsActive: true), CancellationToken.None);
        var inactive = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, IsActive: false), CancellationToken.None);

        Assert.Equal(3, active.Page!.Total);
        Assert.Equal(["04069000"], inactive.Page!.Items.Select(c => c.Code));
    }

    [Fact]
    public async Task Handle_ValidOnFilter_KeepsTheCodesValidOnTheDate()
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(GridRequest.Default, ValidOn: Day), CancellationToken.None);

        Assert.Equal(["010121", "04069000"], result.Page!.Items.Select(c => c.Code));
    }

    [Fact]
    public async Task Handle_ValuesRequest_ReturnsColumnValues()
    {
        var result = await CreateHandler().Handle(new ListCustomsTaricCodesQuery(new GridRequest { ValuesColumn = "level" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["CN8", "HS6", "TARIC10"], result.Values!.Values.Select(v => v.Value));
    }

    [Fact]
    public void Columns_MapTheFilterableColumns()
    {
        Assert.Equal(14, ListCustomsTaricCodesQueryHandler.Columns.Columns.Count);
        Assert.True(ListCustomsTaricCodesQueryHandler.Columns.TryGet("code", out _));
        Assert.True(ListCustomsTaricCodesQueryHandler.Columns.TryGet("imported_at", out _));
        Assert.False(ListCustomsTaricCodesQueryHandler.Columns.TryGet("description", out _));
    }

    private ListCustomsTaricCodesQueryHandler CreateHandler() =>
        new(_codes, _search.Object, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
