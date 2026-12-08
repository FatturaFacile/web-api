// <copyright file="FinalizeSwissVatReturnCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class FinalizeSwissVatReturnCommandHandlerTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_LocksTheReturnAndMovesWhatItDeclares()
    {
        var entry = _world.AddEntry(Day);
        var pending = _world.AddEntry(Day, confirmed: false);
        var adjustment = _world.AddAdjustment(Day);
        var swissReturn = await _world.CalculateAsync();

        var dto = await Handler().Handle(new FinalizeSwissVatReturnCommand(swissReturn.Id), CancellationToken.None);

        Assert.Equal("finalized", dto.Status);
        Assert.NotNull(dto.FinalizedAt);
        Assert.Equal(("declared", "detected", "applied"), (entry.Status, pending.Status, adjustment.Status));
        _world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new FinalizeSwissVatReturnCommand(swissReturn.Id), CancellationToken.None));
        Assert.Equal(SwissVatRefusals.ReturnFinalized, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesAMissingReturn()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new FinalizeSwissVatReturnCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.ReturnNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RefusesADraft()
    {
        var draft = new SwissVatReturn(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        _world.Returns.Items.Add(draft);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new FinalizeSwissVatReturnCommand(draft.Id), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.ReturnNotCalculated, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesAFailedQuadratura()
    {
        var swissReturn = await _world.CalculateAsync(new CalculateSwissVatPeriodCommand { FiscalYear = 2026, PeriodNumber = 1, ReductionsBox235 = 5m });

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new FinalizeSwissVatReturnCommand(swissReturn.Id), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.QuadraturaFailed, error.Code);
    }

    private FinalizeSwissVatReturnCommandHandler Handler() =>
        new(_world.Returns, _world.Entries, _world.Adjustments, _world.User.Object, _world.Clock.Object, _world.UnitOfWork.Object);
}
