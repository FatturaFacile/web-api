// <copyright file="ListLandedCostsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListLandedCostsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsNewestCostDateFirstWithoutAllocations()
    {
        _ = _harness.AddLandedCost(number: "LC-OLD", day: "2026-11-01");
        _ = _harness.AddLandedCost(number: "LC-NEW", day: "2026-12-01");

        var result = await _harness.Send(new ListLandedCostsQuery(GridRequest.Default));

        Assert.Equal(["LC-NEW", "LC-OLD"], result.Page!.Items.Select(c => c.LandedCostNumber));
        Assert.All(result.Page.Items, c => Assert.Null(c.Allocations));
    }

    [Fact]
    public async Task Handle_FiltersByStatus()
    {
        _ = _harness.AddLandedCost(number: "LC-1");
        _ = _harness.AddLandedCost(LandedCostStatuses.Posted, "LC-2");

        var posted = await _harness.Send(new ListLandedCostsQuery(GridRequest.Default, " posted "));
        var blank = await _harness.Send(new ListLandedCostsQuery(GridRequest.Default, " "));

        Assert.Equal(["LC-2"], posted.Page!.Items.Select(c => c.LandedCostNumber));
        Assert.Equal(2, blank.Page!.Items.Count);
    }
}
