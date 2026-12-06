// <copyright file="FiscalYearQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalYearQueryHandlersTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task List_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => ListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Get_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => GetHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_ShowsTheYearsNewestCodeFirstWithTheirPeriodsInOrder()
    {
        _ = _harness.AddCalendarYear(2025);
        _ = _harness.AddCalendarYear(2027);
        var middle = _harness.AddCalendarYear(2026);

        var result = await ListHandler().Handle(new ListFiscalYearsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["FY2027", "FY2026", "FY2025"], result.Page!.Items.Select(y => y.YearCode));
        Assert.Equal(3, result.Page.Total);
        var dto = result.Page.Items.Single(y => y.Id == middle.Id);
        Assert.Equal(Enumerable.Range(1, 12), dto.Periods!.Select(p => p.PeriodNumber));
        Assert.All(dto.Periods!, p => Assert.Equal(middle.Id, p.FiscalYearId));
    }

    [Fact]
    public async Task List_ShowsAYearWithoutPeriodsAsAnEmptyList()
    {
        _harness.FiscalYears.Items.Add(new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)));

        var result = await ListHandler().Handle(new ListFiscalYearsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Empty(result.Page!.Items.Single().Periods!);
    }

    [Fact]
    public async Task List_OfNoYearsIsEmpty()
    {
        var result = await ListHandler().Handle(new ListFiscalYearsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Empty(result.Page!.Items);
        Assert.Equal(0, result.Page.Total);
    }

    [Fact]
    public async Task List_PagesSortsAndFiltersWithTheGrid()
    {
        _ = _harness.AddCalendarYear(2025);
        _ = _harness.AddCalendarYear(2026);
        _harness.AddCalendarYear(2027).Close(_harness.Now, _harness.UserId);
        var grid = new GridRequest(page: 1, perPage: 2) { SortBy = "year_code", SortDirection = GridSortDirection.Ascending };
        var closed = new GridRequest { Filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["status"] = ["closed"] } };

        var paged = await ListHandler().Handle(new ListFiscalYearsQuery(grid), CancellationToken.None);
        var filtered = await ListHandler().Handle(new ListFiscalYearsQuery(closed), CancellationToken.None);

        Assert.Equal(["FY2025", "FY2026"], paged.Page!.Items.Select(y => y.YearCode));
        Assert.Equal((2, 3), (paged.Page.PerPage, paged.Page.Total));
        Assert.Equal(["FY2027"], filtered.Page!.Items.Select(y => y.YearCode));
    }

    [Fact]
    public async Task List_ReturnsTheDistinctValuesOfAColumn()
    {
        _ = _harness.AddCalendarYear(2025);
        _harness.AddCalendarYear(2026).Close(_harness.Now, _harness.UserId);

        var result = await ListHandler().Handle(new ListFiscalYearsQuery(new GridRequest { ValuesColumn = "status" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["closed", "open"], result.Values!.Values.Select(v => v.Value).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Get_ShowsTheYearWithItsPeriods()
    {
        var year = _harness.AddCalendarYear();
        _ = _harness.AddCalendarYear(2027);

        var dto = await GetHandler().Handle(new GetFiscalYearQuery(year.Id), CancellationToken.None);

        Assert.Equal((year.Id, "FY2026"), (dto.Id, dto.YearCode));
        Assert.Equal(12, dto.Periods!.Count);
        Assert.All(dto.Periods, p => Assert.Equal(year.Id, p.FiscalYearId));
    }

    [Fact]
    public async Task Get_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => GetHandler().Handle(new GetFiscalYearQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    private ListFiscalYearsQueryHandler ListHandler() => new(_harness.FiscalYears, _harness.FiscalPeriods, new GridQuery(_harness.Executor));

    private GetFiscalYearQueryHandler GetHandler() => new(_harness.FiscalYears, _harness.FiscalPeriods);
}
