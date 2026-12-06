// <copyright file="LandedCostAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequireAsync_ReturnsTheLandedCost()
    {
        var cost = _harness.AddLandedCost();

        var found = await _harness.Service<LandedCostAccess>().RequireAsync(cost.Id, CancellationToken.None);

        Assert.Same(cost, found);
    }

    [Fact]
    public async Task RequireAsync_ReportsAMissingLandedCostAsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<LandedCostAccess>().RequireAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(LandedCostErrors.NotFound, error.Code);
    }

    [Fact]
    public async Task PresentAsync_ListsTheAllocationsOfTheLandedCostOnly()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        var other = _harness.AddLandedCost(number: "LC-2");
        _ = _harness.AddAllocation(cost, line);
        _ = _harness.AddAllocation(other, line);

        var dto = await _harness.Service<LandedCostAccess>().PresentAsync(cost, CancellationToken.None);

        _ = Assert.Single(dto.Allocations!);
    }

    [Fact]
    public Task PresentAsync_RefusesAMissingLandedCost() => Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<LandedCostAccess>().PresentAsync(null!, CancellationToken.None));
}
