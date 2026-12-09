// <copyright file="RunGrIrClosingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RunGrIrClosingCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public RunGrIrClosingCommandHandlerTests()
    {
        _data = new GrIrTestData(_harness);
        _harness.Today = new DateOnly(2026, 11, 15);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ClosesThePeriodAndSavesOnce()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);

        var result = await _harness.Send(new RunGrIrClosingCommand("2026-11"));

        Assert.True(result.Created);
        Assert.Equal(("posted", "40.00"), (result.Run.Status, result.Run.TotalAmount));
        Assert.Equal(_harness.ActingUser, Assert.Single(_harness.Repository<FatturaFacile.Domain.Procurement.GrIrClosingRun>().Items).RunBy);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ADueReversalIsSavedAfterTheClosing()
    {
        _harness.Today = new DateOnly(2026, 12, 1);
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);

        var result = await _harness.Send(new RunGrIrClosingCommand("2026-11"));

        Assert.Equal("reversed", result.Run.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_AnAlreadyClosedPeriodIsReturnedWithoutSaving()
    {
        var existing = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));

        var result = await _harness.Send(new RunGrIrClosingCommand("2026-11"));

        Assert.False(result.Created);
        Assert.Equal(existing.Id, result.Run.Id);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RunGrIrClosingCommand, RunGrIrClosingResult>().Handle(null!, CancellationToken.None));
}
