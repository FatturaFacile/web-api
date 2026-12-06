// <copyright file="GetLandedCostQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetLandedCostQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheLandedCostWithItsAllocations()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line);

        var dto = await _harness.Send(new GetLandedCostQuery(cost.Id));

        Assert.Equal(cost.Id, dto.Id);
        _ = Assert.Single(dto.Allocations!);
    }

    [Fact]
    public Task Handle_ReportsAMissingLandedCostAsNotFound() => Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetLandedCostQuery(Guid.NewGuid())));
}
