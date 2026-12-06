// <copyright file="ListGrIrClosingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListGrIrClosingsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public ListGrIrClosingsQueryHandlerTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheNewestPeriodFirstWithoutLines()
    {
        _ = _data.AddRun("2026-09", 0m, new DateOnly(2026, 9, 30));
        _ = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));
        _ = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));

        var result = await _harness.Send(new ListGrIrClosingsQuery(GridRequest.Default));

        var page = result.Page!;
        Assert.Equal(["2026-11", "2026-10", "2026-09"], page.Items.Select(r => r.PeriodKey));
        Assert.All(page.Items, r => Assert.Null(r.Lines));
        Assert.Equal(3, page.Total);
    }

    [Fact]
    public async Task Handle_Paginates()
    {
        _ = _data.AddRun("2026-09", 0m, new DateOnly(2026, 9, 30));
        _ = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));
        _ = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));

        var result = await _harness.Send(new ListGrIrClosingsQuery(new GridRequest(page: 2, perPage: 1)));

        Assert.Equal("2026-10", Assert.Single(result.Page!.Items).PeriodKey);
        Assert.Equal(3, result.Page.LastPage);
    }

    [Fact]
    public async Task Handle_ReturnsTheDistinctValuesOfAColumn()
    {
        _ = _data.AddRun("2026-10", 0m, new DateOnly(2026, 10, 31));
        _ = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));

        var result = await _harness.Send(new ListGrIrClosingsQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
    }
}
