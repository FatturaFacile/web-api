// <copyright file="CancelLandedCostCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CancelLandedCostCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CancelsADraftWithoutLoadingItsAllocations()
    {
        var cost = _harness.AddLandedCost();

        var dto = await _harness.Send(new CancelLandedCostCommand(cost.Id));

        Assert.Equal(LandedCostStatuses.Cancelled, dto.Status);
        Assert.Null(dto.Allocations);
        Assert.Equal(LandedCostStatuses.Cancelled, cost.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(LandedCostStatuses.Posted)]
    [InlineData(LandedCostStatuses.Cancelled)]
    public async Task Handle_RefusesALandedCostThatIsNotADraft(string status)
    {
        var cost = _harness.AddLandedCost(status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CancelLandedCostCommand(cost.Id)));

        Assert.Equal("Only a draft landed cost can be cancelled.", Assert.Single(error.Errors["status"]));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_ReportsAMissingLandedCostAsNotFound() => Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelLandedCostCommand(Guid.NewGuid())));
}
