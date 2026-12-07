// <copyright file="PostLandedCostCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PostLandedCostCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AddsTheSharesToTheReceiptLinesAndReceiptsAndPostsTheDocument()
    {
        var (receipt, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line, 10m, 60m);
        _ = _harness.AddAllocation(cost, line, 10m, 40m);

        var dto = await _harness.Send(new PostLandedCostCommand(cost.Id));

        Assert.Equal(LandedCostStatuses.Posted, dto.Status);
        Assert.Equal(_harness.Now, dto.PostedAt);
        Assert.Equal(2, dto.Allocations!.Count);
        Assert.Equal(100m, line.LandedCostAmount);
        Assert.Equal(100m, receipt.LandedCostAmount);
        Assert.Null(dto.JournalEntryId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(LandedCostStatuses.Posted)]
    [InlineData(LandedCostStatuses.Cancelled)]
    public async Task Handle_RefusesALandedCostThatIsNotADraft(string status)
    {
        var cost = _harness.AddLandedCost(status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PostLandedCostCommand(cost.Id)));

        Assert.Equal($"A landed cost in status {status} cannot be posted.", Assert.Single(error.Errors["status"]));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ReportsAMissingLandedCostAsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new PostLandedCostCommand(Guid.NewGuid())));

        Assert.Equal(LandedCostErrors.NotFound, error.Code);
    }

    [Fact]
    public async Task Handle_ReportsAReceiptLineThatNoLongerExists()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line);
        _ = _harness.Repository<PurchaseReceiptLine>().Items.Remove(line);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new PostLandedCostCommand(cost.Id)));

        Assert.Equal(LandedCostErrors.ReceiptNotFound, error.Code);
        Assert.Equal(LandedCostStatuses.Draft, cost.Status);
    }

    [Fact]
    public async Task Handle_ReportsAReceiptThatNoLongerExists()
    {
        var (receipt, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line);
        _ = _harness.Repository<PurchaseReceipt>().Items.Remove(receipt);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new PostLandedCostCommand(cost.Id)));

        Assert.Equal(LandedCostErrors.ReceiptNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_BooksTheCostInTheLedgerAndKeepsTheEntry()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line, 10m, 60m);
        var entry = Guid.NewGuid();
        _harness.LandedCostJournal.Setup(j => j.PostAsync(cost, It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        var dto = await _harness.Send(new PostLandedCostCommand(cost.Id));

        Assert.Equal(entry, dto.JournalEntryId);
        Assert.Equal(entry, cost.JournalEntryId);
    }

    [Fact]
    public async Task Handle_ARefusedPostingSavesNothing()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost();
        _ = _harness.AddAllocation(cost, line, 10m, 60m);
        _harness.LandedCostJournal.Setup(j => j.PostAsync(cost, It.IsAny<CancellationToken>())).ThrowsAsync(new RequestValidationException("Period closed."));

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PostLandedCostCommand(cost.Id)));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
