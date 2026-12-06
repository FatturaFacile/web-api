// <copyright file="RunGrIrClosingCommandHandlerRaceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RunGrIrClosingCommandHandlerRaceTests : IDisposable
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public RunGrIrClosingCommandHandlerRaceTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ALostRaceAnswersWithTheClosingOfTheWinner()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        GrIrClosingRun? winner = null;
        _harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(() =>
        {
            DropTheLoser();
            winner = _data.AddRun("2026-11", 40m, End);
            throw new UniqueConstraintViolationException();
        });

        var result = await _harness.Send(new RunGrIrClosingCommand("2026-11"));

        Assert.False(result.Created);
        Assert.Equal(winner!.Id, result.Run.Id);
        Assert.Equal("40.00", result.Run.TotalAmount);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ALostRaceWithoutAVisibleClosingIsRefused()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        _harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(() =>
        {
            DropTheLoser();
            throw new UniqueConstraintViolationException();
        });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new RunGrIrClosingCommand("2026-11")));

        Assert.Equal(["period"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_OtherSaveFailuresPropagate()
    {
        var (order, line) = _data.AddLine(unitPrice: 10m);
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 4m);
        _harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("disk full"));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _harness.Send(new RunGrIrClosingCommand("2026-11")));
    }

    [Fact]
    public async Task ExistingAsync_ReturnsTheStoredClosingAsNotCreated()
    {
        var run = _data.AddRun("2026-11", 40m, End);

        var result = await _harness.Service<GrIrPeriodCloser>().ExistingAsync("2026-11", CancellationToken.None);

        Assert.False(result.Created);
        Assert.Equal(run.Id, result.Run.Id);
    }

    [Fact]
    public async Task ExistingAsync_ADifferentPeriodIsNotFoundAsAClosing()
    {
        _ = _data.AddRun("2026-10", 40m, new DateOnly(2026, 10, 31));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service<GrIrPeriodCloser>().ExistingAsync("2026-11", CancellationToken.None));

        Assert.Equal(["period"], error.Errors.Keys);
    }

    [Fact]
    public async Task ExistingAsync_RefusesAnInvalidPeriod()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service<GrIrPeriodCloser>().ExistingAsync("11/2026", CancellationToken.None));

        Assert.Equal(["period"], error.Errors.Keys);
    }

    private void DropTheLoser()
    {
        _harness.Repository<GrIrClosingRun>().Items.Clear();
        _harness.Repository<GrIrClosingLine>().Items.Clear();
    }
}
