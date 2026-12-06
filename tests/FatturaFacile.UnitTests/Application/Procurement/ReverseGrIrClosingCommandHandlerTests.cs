// <copyright file="ReverseGrIrClosingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReverseGrIrClosingCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public ReverseGrIrClosingCommandHandlerTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReversesTheAccrualSavesAndReturnsTheLines()
    {
        var (_, line) = _data.AddLine();
        var run = _data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));
        _ = _data.AddRunLine(run, line, 4m);

        var dto = await _harness.Send(new ReverseGrIrClosingCommand(run.Id, "Invoice arrived", new DateOnly(2026, 12, 5)));

        Assert.Equal(("reversed", "posted", "Invoice arrived", new DateOnly(2026, 12, 5)), (dto.Status, dto.ReversalStatus, dto.ReversalReason, dto.ReversalDate));
        Assert.Single(dto.Lines!);
        Assert.Equal(_harness.ActingUser, run.ReversedBy);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnUnknownClosingIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ReverseGrIrClosingCommand(Guid.NewGuid(), null, null)));

    [Fact]
    public async Task Handle_ARefusedReversalSavesNothing()
    {
        var run = _data.AddRun("2026-11", 0m, new DateOnly(2026, 11, 30));

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ReverseGrIrClosingCommand(run.Id, null, null)));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ReverseGrIrClosingCommand, GrIrClosingRunDto>().Handle(null!, CancellationToken.None));
}
